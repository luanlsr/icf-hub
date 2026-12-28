using System.Text.Json;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using IcfHub.Application;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api;

public sealed record BlueprintTask(string Title, string? Priority);
public sealed record BlueprintDefinition(string Title, BlueprintTask[] Tasks);
public sealed record BlueprintRow(Guid Id, string Name, int Version, string Definition);
public sealed record ScheduleTarget(Guid Id, Guid OrganizationId, Guid ActorId);
public sealed record WorkSchedule(Guid Id, Guid BlueprintId, Guid AccountId, Guid ActorId, string Timezone,
    string LocalTime, DateOnly NextDate, DateOnly? EndDate, string Status);
public sealed record WorkRule(Guid Id, string Name, int Version, string? Priority, string Title, string Status);
public sealed record ActiveWorkRule(Guid Id, string? Priority, string Title);

public sealed class WorkAutomationService(AppDbContext db)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    public static bool Valid(BlueprintDefinition? definition) => definition?.Title is { Length: > 0 and <= 160 } &&
        !string.IsNullOrWhiteSpace(definition.Title) && definition.Tasks is { Length: > 0 and <= 100 } &&
        definition.Tasks.All(t => t is not null && !string.IsNullOrWhiteSpace(t.Title) && t.Title.Length <= 160 &&
            t.Priority is null or "low" or "normal" or "high");
    public static DateTimeOffset Due(DateOnly date, TimeOnly time, TimeZoneInfo zone)
    {
        var local = date.ToDateTime(time, DateTimeKind.Unspecified);
        while (zone.IsInvalidTime(local)) local = local.AddMinutes(1);
        var offset = zone.IsAmbiguousTime(local) ? zone.GetAmbiguousTimeOffsets(local).Max() : zone.GetUtcOffset(local);
        return new DateTimeOffset(local, offset).ToUniversalTime();
    }
    public static TimeZoneInfo? Zone(string name)
    {
        try { return TimeZoneInfo.FindSystemTimeZoneById(name); }
        catch (TimeZoneNotFoundException) { return null; }
        catch (InvalidTimeZoneException) { return null; }
        catch (ArgumentException) { return null; }
    }
    public Task<bool> Can(Guid org, string cap, CancellationToken ct) =>
        db.Database.SqlQuery<bool>($"SELECT hub_management.work_can({org},{cap}) AS \"Value\"").SingleAsync(ct);
    public Task<bool> Scope(Guid org, Guid account, CancellationToken ct) =>
        db.Database.SqlQuery<bool>($"SELECT hub_management.work_scope({org},{account}) AS \"Value\"").SingleAsync(ct);
    public Task<int> Lock(Guid org, Guid id, CancellationToken ct)
    {
        var key = $"work-automation:{org}:{id}";
        return db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key},0))", ct);
    }
    public Task<int> Event(Guid org, Guid actor, Guid id, string kind, CancellationToken ct) =>
        db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_management.work_events (id,organization_id,actor_id,resource_id,kind,detail)
          VALUES ({Guid.NewGuid()},{org},{actor},{id},{kind},jsonb_build_object())
          """, ct);
    public async Task<Guid?> Instantiate(Guid org, Guid actor, Guid blueprint, Guid account, CancellationToken ct)
    {
        if (!await Can(org, "work.write", ct) || !await Scope(org, account, ct) ||
            !await db.Set<ClientAccount>().AnyAsync(x => x.OrganizationId == org && x.Id == account && x.Status == "active", ct)) return null;
        var raw = (await db.Database.SqlQuery<string>($"""
          SELECT definition::text AS "Value" FROM hub_management.work_blueprints WHERE organization_id = {org} AND id = {blueprint}
          """).ToListAsync(ct)).SingleOrDefault();
        if (raw is null) return null;
        var definition = JsonSerializer.Deserialize<BlueprintDefinition>(raw, Json);
        if (!Valid(definition)) return null;
        var project = new Project { OrganizationId = org, ClientAccountId = account, Title = definition!.Title,
            OwnerUserId = actor, Status = "planned" };
        db.Add(project);
        foreach (var item in definition.Tasks)
        {
            var task = new WorkTask { OrganizationId = org, ProjectId = project.Id, Title = item.Title,
                Priority = item.Priority, Status = "todo", AssigneeUserId = actor };
            db.Add(task);
            db.Add(new WorkTaskChange { OrganizationId = org, WorkTaskId = task.Id, ActorUserId = actor, ChangeType = "blueprint.created" });
        }
        await db.SaveChangesAsync(ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_management.work_blueprint_instances(organization_id,project_id,blueprint_id,actor_id)
          VALUES ({org},{project.Id},{blueprint},{actor})
          """, ct);
        await Event(org, actor, project.Id, "blueprint.instantiated", ct);
        return project.Id;
    }
    public async Task<bool> ProcessSchedule(Guid org, Guid id, Guid actor, DateTimeOffset now, CancellationToken ct)
    {
        if (!await Can(org, "work.automate", ct) || !await Can(org, "work.write", ct)) return false;
        await Lock(org, id, ct);
        var schedule = (await db.Database.SqlQuery<WorkSchedule>($"""
          SELECT id AS "Id", blueprint_id AS "BlueprintId", account_id AS "AccountId", actor_id AS "ActorId",
            timezone AS "Timezone", to_char(local_time,'HH24:MI') AS "LocalTime", next_date AS "NextDate",
            end_date AS "EndDate", status AS "Status" FROM hub_management.work_schedules WHERE organization_id = {org} AND id = {id}
          """).ToListAsync(ct)).SingleOrDefault();
        if (schedule is null || schedule.Status != "active" || !await Scope(org, schedule.AccountId, ct)) return false;
        var zone = Zone(schedule.Timezone);
        if (zone is null || !TimeOnly.TryParseExact(schedule.LocalTime, "HH:mm", out var time)) return false;
        if (schedule.EndDate.HasValue && schedule.NextDate > schedule.EndDate.Value) return false;
        if (Due(schedule.NextDate, time, zone) > now) return false;
        var project = await Instantiate(org, actor, schedule.BlueprintId, schedule.AccountId, ct);
        if (project is null) return false;
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_management.work_occurrences(id,organization_id,schedule_id,local_date,project_id)
          VALUES ({Guid.NewGuid()},{org},{id},{schedule.NextDate},{project.Value})
          """, ct);
        var next = schedule.NextDate.AddDays(1);
        var status = schedule.EndDate.HasValue && next > schedule.EndDate.Value ? "finished" : "active";
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_management.work_schedules SET next_date = {next}, status = {status}
          WHERE organization_id = {org} AND id = {id}
          """, ct);
        return true;
    }
    public async Task OnCompleted(Guid org, Guid actor, WorkTask task, int revision, CancellationToken ct)
    {
        if (!task.ProjectId.HasValue) return;
        var generated = await db.Database.SqlQuery<bool>($"""
          SELECT EXISTS(SELECT 1 FROM hub_management.work_rule_runs WHERE organization_id = {org} AND output_task_id = {task.Id}) AS "Value"
          """).SingleAsync(ct);
        if (generated) return;
        var rules = await db.Database.SqlQuery<ActiveWorkRule>($"""
          SELECT id AS "Id", condition_priority AS "Priority", action_title AS "Title" FROM hub_management.work_rules
          WHERE organization_id = {org} AND status = 'active' AND trigger_name = 'task.completed'
          """).ToListAsync(ct);
        foreach (var rule in rules.Where(r => r.Priority is null || r.Priority == task.Priority))
        {
            await Lock(org, rule.Id, ct);
            var authorized = await db.Database.SqlQuery<bool>($"""
              SELECT EXISTS(SELECT 1 FROM hub_management.work_rules WHERE organization_id={org} AND id={rule.Id}
                AND status='active' AND hub_management.work_rule_authorized(organization_id,approved_by)) AS "Value"
              """).SingleAsync(ct);
            if (!authorized) continue;
            var exists = await db.Database.SqlQuery<bool>($"""
              SELECT EXISTS(SELECT 1 FROM hub_management.work_rule_runs WHERE rule_id = {rule.Id}
                AND task_id = {task.Id} AND revision = {revision}) AS "Value"
              """).SingleAsync(ct);
            if (exists) continue;
            var tx = db.Database.CurrentTransaction!;
            await tx.CreateSavepointAsync("work_rule", ct);
            try
            {
            var output = new WorkTask { OrganizationId = org, ProjectId = task.ProjectId, Title = rule.Title,
                Status = "todo", Priority = task.Priority, AssigneeUserId = task.AssigneeUserId };
            db.Add(output);
            db.Add(new WorkTaskChange { OrganizationId = org, WorkTaskId = output.Id, ActorUserId = actor, ChangeType = "automation.created" });
            await db.SaveChangesAsync(ct);
            await db.Database.ExecuteSqlInterpolatedAsync($"""
              INSERT INTO hub_management.work_rule_runs(id,organization_id,rule_id,task_id,revision,output_task_id,actor_id,status)
              VALUES ({Guid.NewGuid()},{org},{rule.Id},{task.Id},{revision},{output.Id},{actor},'completed')
              """, ct);
            await Event(org, actor, output.Id, "automation.created", ct);
            await tx.ReleaseSavepointAsync("work_rule", ct);
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                await tx.RollbackToSavepointAsync("work_rule", ct);
                db.ChangeTracker.Clear();
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                  INSERT INTO hub_management.work_rule_runs(id,organization_id,rule_id,task_id,revision,actor_id,status,failure)
                  VALUES ({Guid.NewGuid()},{org},{rule.Id},{task.Id},{revision},{actor},'failed',{"Falha na ação interna: " + e.GetType().Name})
                  """, ct);
                await tx.ReleaseSavepointAsync("work_rule", ct);
            }
        }
    }
}

public sealed class WorkScheduleWorker(IServiceScopeFactory scopes, ILogger<WorkScheduleWorker> logger) : BackgroundService
{
    private async Task<List<ScheduleTarget>> Discover(CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        await db.Database.ExecuteSqlRawAsync("SELECT set_config('app.work_worker','on',true)", ct);
        var rows = await db.Database.SqlQuery<ScheduleTarget>($"""
          SELECT id AS "Id", organization_id AS "OrganizationId", actor_id AS "ActorId"
          FROM hub_management.work_schedules WHERE status = 'active'
          """).ToListAsync(ct);
        await tx.CommitAsync(ct); return rows;
    }
    public async Task<bool> Process(ScheduleTarget target, CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var data = scope.ServiceProvider.GetRequiredService<IRequestDataScope>();
        await using var owned = data;
        await data.BeginAsync(null, target.ActorId, ct);
        var result = await scope.ServiceProvider.GetRequiredService<WorkAutomationService>()
            .ProcessSchedule(target.OrganizationId, target.Id, target.ActorId, DateTimeOffset.UtcNow, ct);
        await data.CommitAsync(ct); return result;
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                foreach (var target in await Discover(stoppingToken))
                    try { await Process(target, stoppingToken); }
                    catch (Exception e) when (e is not OperationCanceledException)
                    { logger.LogWarning("Falha na recorrência {Id}. Tipo {Type}", target.Id, e.GetType().Name); }
            }
            catch (Exception e) when (e is not OperationCanceledException)
            { logger.LogWarning("Falha na descoberta de recorrências. Tipo {Type}", e.GetType().Name); }
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}
