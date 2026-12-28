using System.Text.Json;
using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController, Authorize]
[Route("api/v1/management/organizations/{org:guid}/work-automation")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class WorkAutomationController(AppDbContext db, ICurrentUserContext user, WorkAutomationService service) : ControllerBase
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private async Task<bool> Manage(Guid org, CancellationToken ct) =>
        await service.Can(org, "work.automate", ct) && await service.Can(org, "work.write", ct);
    private Task<int> LockName(Guid org, string name, CancellationToken ct)
    {
        var key = $"work-definition:{org}:{name}";
        return db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key},0))", ct);
    }
    private static bool Text(string? s) => !string.IsNullOrWhiteSpace(s) && s.Length <= 160;

    [HttpGet]
    public async Task<IActionResult> List(Guid org, CancellationToken ct)
    {
        if (!await service.Can(org, "work.read", ct)) return StatusCode(403);
        var blueprints = await db.Database.SqlQuery<BlueprintRow>($"""
          SELECT id AS "Id", name AS "Name", version AS "Version", definition::text AS "Definition"
          FROM hub_management.work_blueprints WHERE organization_id = {org} ORDER BY name,version DESC
          """).ToListAsync(ct);
        var schedules = await db.Database.SqlQuery<WorkSchedule>($"""
          SELECT id AS "Id", blueprint_id AS "BlueprintId", account_id AS "AccountId", actor_id AS "ActorId",
            timezone AS "Timezone", to_char(local_time,'HH24:MI') AS "LocalTime", next_date AS "NextDate",
            end_date AS "EndDate", status AS "Status" FROM hub_management.work_schedules WHERE organization_id = {org}
          """).ToListAsync(ct);
        var rules = await db.Database.SqlQuery<WorkRule>($"""
          SELECT id AS "Id", name AS "Name", version AS "Version", condition_priority AS "Priority",
            action_title AS "Title", status AS "Status" FROM hub_management.work_rules WHERE organization_id = {org}
          """).ToListAsync(ct);
        var runs = await db.Database.SqlQuery<WorkRunView>($"""
          SELECT id AS "Id", rule_id AS "RuleId", task_id AS "TaskId", output_task_id AS "OutputTaskId",
            status AS "Status", failure AS "Failure", created_at AS "CreatedAt"
          FROM hub_management.work_rule_runs WHERE organization_id = {org} ORDER BY created_at DESC LIMIT 200
          """).ToListAsync(ct);
        var occurrences = await db.Database.SqlQuery<WorkOccurrence>($"""
          SELECT schedule_id AS "ScheduleId", local_date AS "Date", project_id AS "ProjectId"
          FROM hub_management.work_occurrences WHERE organization_id = {org} ORDER BY local_date DESC LIMIT 200
          """).ToListAsync(ct);
        return Ok(new { blueprints = blueprints.Select(b => new { b.Id, b.Name, b.Version,
            definition = JsonSerializer.Deserialize<BlueprintDefinition>(b.Definition, Json) }), schedules, rules, runs, occurrences });
    }

    [HttpPost("blueprints")]
    public async Task<IActionResult> Blueprint(Guid org, BlueprintInput input, CancellationToken ct)
    {
        if (!await Manage(org, ct) || !await service.Can(org, "work.all", ct)) return StatusCode(403);
        if (!Text(input.Name) || !WorkAutomationService.Valid(input.Definition)) return BadRequest();
        await LockName(org, input.Name.Trim(), ct);
        var version = await db.Database.SqlQuery<int>($"""
          SELECT coalesce(max(version),0)::int + 1 AS "Value" FROM hub_management.work_blueprints
          WHERE organization_id = {org} AND name = {input.Name.Trim()}
          """).SingleAsync(ct);
        var id = Guid.NewGuid();
        var definition = JsonSerializer.Serialize(input.Definition, Json);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_management.work_blueprints(id,organization_id,name,version,definition,actor_id)
          VALUES ({id},{org},{input.Name.Trim()},{version},CAST({definition} AS jsonb),{user.UserId})
          """, ct);
        await service.Event(org, user.UserId, id, "blueprint.published", ct);
        return Ok(new { id, version });
    }

    [HttpPost("instantiate")]
    public async Task<IActionResult> Instantiate(Guid org, InstantiateInput input, CancellationToken ct)
    {
        if (!await service.Can(org, "work.write", ct)) return StatusCode(403);
        if (!input.Confirmed) return BadRequest();
        var id = await service.Instantiate(org, user.UserId, input.BlueprintId, input.AccountId, ct);
        return id.HasValue ? Ok(new { id }) : NotFound();
    }

    [HttpPost("schedules")]
    public async Task<IActionResult> Schedule(Guid org, ScheduleInput input, CancellationToken ct)
    {
        if (!await Manage(org, ct) || !await service.Scope(org, input.AccountId, ct)) return StatusCode(403);
        if (WorkAutomationService.Zone(input.Timezone) is null || input.StartDate >= DateOnly.MaxValue ||
            input.EndDate < input.StartDate || input.LocalTime.Second != 0) return BadRequest();
        if (!await db.Database.SqlQuery<bool>($"""
          SELECT EXISTS(SELECT 1 FROM hub_management.work_blueprints WHERE organization_id = {org} AND id = {input.BlueprintId}) AS "Value"
          """).SingleAsync(ct) || !await db.Set<ClientAccount>().AnyAsync(x => x.OrganizationId == org && x.Id == input.AccountId && x.Status == "active", ct))
            return NotFound();
        var id = Guid.NewGuid();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_management.work_schedules(id,organization_id,blueprint_id,account_id,actor_id,timezone,local_time,next_date,end_date,status)
          VALUES ({id},{org},{input.BlueprintId},{input.AccountId},{user.UserId},{input.Timezone},
            CAST({input.LocalTime.ToString("HH:mm")} AS time),{input.StartDate},CAST({input.EndDate} AS date),'active')
          """, ct);
        await service.Event(org, user.UserId, id, "schedule.created", ct); return Ok(new { id });
    }

    [HttpPost("schedules/{id:guid}/status")]
    public async Task<IActionResult> ScheduleStatus(Guid org, Guid id, WorkStatus input, CancellationToken ct)
    {
        if (!await Manage(org, ct)) return StatusCode(403);
        if (input.Status is not ("active" or "paused")) return BadRequest();
        await service.Lock(org, id, ct);
        var n = await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_management.work_schedules SET status = {input.Status}
          WHERE organization_id = {org} AND id = {id} AND status <> 'finished'
          """, ct);
        if (n == 0) return Conflict();
        await service.Event(org, user.UserId, id, "schedule.status", ct); return NoContent();
    }

    [HttpPost("rules")]
    public async Task<IActionResult> Rule(Guid org, RuleInput input, CancellationToken ct)
    {
        if (!await Manage(org, ct) || !await service.Can(org, "work.all", ct)) return StatusCode(403);
        if (!Text(input.Name) || !Text(input.Title) || input.Priority is not (null or "low" or "normal" or "high")) return BadRequest();
        await LockName(org, input.Name.Trim(), ct);
        var version = await db.Database.SqlQuery<int>($"""
          SELECT coalesce(max(version),0)::int + 1 AS "Value" FROM hub_management.work_rules
          WHERE organization_id = {org} AND name = {input.Name.Trim()}
          """).SingleAsync(ct);
        var id = Guid.NewGuid();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_management.work_rules(id,organization_id,name,version,trigger_name,condition_priority,action_title,status,actor_id)
          VALUES ({id},{org},{input.Name.Trim()},{version},'task.completed',CAST({input.Priority} AS text),{input.Title.Trim()},'draft',{user.UserId})
          """, ct);
        await service.Event(org, user.UserId, id, "rule.drafted", ct); return Ok(new { id, version });
    }

    [HttpPost("rules/{id:guid}/status")]
    public async Task<IActionResult> RuleStatus(Guid org, Guid id, RuleStatus input, CancellationToken ct)
    {
        if (!await Manage(org, ct) || !await service.Can(org, "work.all", ct)) return StatusCode(403);
        if (!input.Confirmed || input.Status is not ("active" or "disabled")) return BadRequest();
        await service.Lock(org, id, ct);
        var n = await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_management.work_rules SET status = {input.Status}, approved_by = {user.UserId}, approved_at = now()
          WHERE organization_id = {org} AND id = {id}
          """, ct);
        if (n == 0) return NotFound();
        await service.Event(org, user.UserId, id, "rule.status", ct); return NoContent();
    }
}

public sealed record BlueprintInput(string Name, BlueprintDefinition Definition);
public sealed record InstantiateInput(Guid BlueprintId, Guid AccountId, bool Confirmed);
public sealed record ScheduleInput(Guid BlueprintId, Guid AccountId, string Timezone, TimeOnly LocalTime, DateOnly StartDate, DateOnly? EndDate);
public sealed record RuleInput(string Name, string? Priority, string Title);
public sealed record RuleStatus(string Status, bool Confirmed);
public sealed record WorkRunView(Guid Id, Guid RuleId, Guid TaskId, Guid? OutputTaskId, string Status, string? Failure, DateTimeOffset CreatedAt);
public sealed record WorkOccurrence(Guid ScheduleId, DateOnly Date, Guid ProjectId);
