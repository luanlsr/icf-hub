using System.Text.Json;
using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController, Authorize]
[Route("api/v1/management/organizations/{org:guid}/work")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class InternalWorkController(AppDbContext db, ICurrentUserContext user, WorkAutomationService automation) : ControllerBase
{
    private Task<bool> Can(Guid org, string capability, CancellationToken ct) =>
        db.Database.SqlQuery<bool>($"SELECT hub_management.work_can({org},{capability}) AS \"Value\"").SingleAsync(ct);
    private Task<bool> Staff(Guid org, Guid? id, CancellationToken ct) => id is null
        ? Task.FromResult(true)
        : db.Database.SqlQuery<bool>($"SELECT hub_management.work_staff({org},{id.Value}) AS \"Value\"").SingleAsync(ct);
    private static bool Text(string? s, int max = 160) => !string.IsNullOrWhiteSpace(s) && s.Length <= max;
    private Task<int> Lock(Guid org, Guid id, CancellationToken ct)
    {
        var key = $"work:{org}:{id}";
        return db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key},0))", ct);
    }
    private Task<int> Event(Guid org, Guid id, string kind, object detail, CancellationToken ct)
    {
        var json = JsonSerializer.Serialize(detail);
        return db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_management.work_events (id,organization_id,actor_id,resource_id,kind,detail)
          VALUES ({Guid.NewGuid()},{org},{user.UserId},{id},{kind},CAST({json} AS jsonb))
          """, ct);
    }
    private Task<bool> Scope(Guid org, Guid? account, CancellationToken ct) =>
        db.Database.SqlQuery<bool>($"SELECT hub_management.work_scope({org},CAST({account} AS uuid)) AS \"Value\"").SingleAsync(ct);
    private async Task<bool> Account(Guid org, Guid id, CancellationToken ct) =>
        await Scope(org, id, ct) && await db.Set<ClientAccount>().AnyAsync(x => x.OrganizationId == org && x.Id == id && x.Status == "active", ct);
    private Task<bool> ContractFor(Guid org, Guid? contract, Guid? account, CancellationToken ct) =>
        contract is null ? Task.FromResult(true) : db.Set<Contract>().AnyAsync(x =>
            x.OrganizationId == org && x.Id == contract && x.ClientAccountId == account, ct);
    private Task<List<T>> Rows<T>(Guid org, CancellationToken ct) where T : OrganizationRecord =>
        db.Set<T>().AsNoTracking().Where(x => x.OrganizationId == org).OrderByDescending(x => x.CreatedAt).Take(500).ToListAsync(ct);

    [HttpGet]
    public async Task<IActionResult> Workspace(Guid org, CancellationToken ct)
    {
        if (!await Can(org, "work.read", ct)) return StatusCode(403);
        var events = await db.Database.SqlQuery<WorkEvent>($"""
          SELECT id AS "Id", actor_id AS "ActorId", resource_id AS "ResourceId", kind AS "Kind", created_at AS "CreatedAt"
          FROM hub_management.work_events WHERE organization_id = {org} ORDER BY created_at DESC LIMIT 200
          """).ToListAsync(ct);
        var accounts = await db.Set<ClientAccount>().FromSqlInterpolated($"""
          SELECT a.* FROM hub_management.client_accounts a WHERE a."OrganizationId" = {org}
            AND hub_management.work_scope(a."OrganizationId",a."Id") ORDER BY a."CreatedAt" DESC LIMIT 500
          """).AsNoTracking().ToListAsync(ct);
        var contracts = await db.Set<Contract>().FromSqlInterpolated($"""
          SELECT c.* FROM hub_management.contracts c WHERE c."OrganizationId" = {org}
            AND hub_management.work_scope(c."OrganizationId",c."ClientAccountId") ORDER BY c."CreatedAt" DESC LIMIT 500
          """).AsNoTracking().ToListAsync(ct);
        var contractIds = contracts.Select(c => c.Id).ToArray();
        var contractServices = await db.Set<ContractService>().AsNoTracking().Where(x => x.OrganizationId == org && contractIds.Contains(x.ContractId)).ToListAsync(ct);
        return Ok(new { accounts, contracts,
            services = await Rows<ServiceOffering>(org, ct), contractServices,
            teams = await Rows<Team>(org, ct), members = await Rows<TeamMember>(org, ct),
            projects = await Rows<Project>(org, ct), milestones = await Rows<Milestone>(org, ct),
            tasks = await Rows<WorkTask>(org, ct), checks = await Rows<WorkChecklistItem>(org, ct),
            comments = await Rows<WorkTaskComment>(org, ct), changes = await Rows<WorkTaskChange>(org, ct),
            attachments = await Rows<WorkTaskAttachment>(org, ct),
            files = await db.Set<InternalFile>().AsNoTracking().Where(x => x.OrganizationId == org && x.StorageKey.StartsWith("work:")).Take(500).ToListAsync(ct),
            shares = await Rows<WorkSharing>(org, ct), events });
    }

    [HttpPost("accounts")]
    public async Task<IActionResult> CreateAccount(Guid org, WorkName input, CancellationToken ct)
    {
        if (!await Can(org, "work.write", ct) || !await Can(org, "work.all", ct)) return StatusCode(403);
        if (!Text(input.Name)) return BadRequest();
        var row = new ClientAccount { OrganizationId = org, Name = input.Name.Trim(), Status = "active" };
        db.Add(row); await db.SaveChangesAsync(ct); await Event(org, row.Id, "account.created", new { }, ct);
        return Ok(new { row.Id });
    }

    [HttpPost("accounts/{id:guid}/edit")]
    public async Task<IActionResult> EditAccount(Guid org, Guid id, WorkAccountEdit input, CancellationToken ct)
    {
        if (!await Can(org, "work.write", ct) || !await Can(org, "work.all", ct)) return StatusCode(403);
        if (!Text(input.Name) || !Text(input.ExpectedName)) return BadRequest();
        await Lock(org, id, ct);
        var n = await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_management.client_accounts SET "Name" = {input.Name}
          WHERE "OrganizationId" = {org} AND "Id" = {id} AND "Name" = {input.ExpectedName} AND "TenantId" IS NULL
          """, ct);
        if (n == 0) return Conflict();
        await Event(org, id, "account.edited", input, ct); return NoContent();
    }

    [HttpPost("services")]
    public async Task<IActionResult> Service(Guid org, WorkServiceInput input, CancellationToken ct)
    {
        if (!await Can(org, "work.write", ct) || !await Can(org, "work.all", ct)) return StatusCode(403);
        if (!Text(input.Name) || !Text(input.Description, 2000)) return BadRequest();
        var row = new ServiceOffering { OrganizationId = org, Name = input.Name.Trim(), Description = input.Description, Status = "active" };
        db.Add(row); await db.SaveChangesAsync(ct); await Event(org, row.Id, "service.created", new { }, ct);
        return Ok(new { row.Id });
    }

    [HttpPost("contracts")]
    public async Task<IActionResult> Contract(Guid org, WorkContractInput input, CancellationToken ct)
    {
        if (!await Can(org, "work.write", ct)) return StatusCode(403);
        if (!Text(input.Number) || input.StartsOn > input.EndsOn) return BadRequest();
        if (!await Account(org, input.AccountId, ct)) return NotFound();
        if (input.ServiceIds is null || input.ServiceIds.Length > 100 || input.ServiceIds.Distinct().Count() != input.ServiceIds.Length ||
            await db.Set<ServiceOffering>().CountAsync(x => x.OrganizationId == org && input.ServiceIds.Contains(x.Id), ct) != input.ServiceIds.Length)
            return BadRequest();
        if (input.DocumentId.HasValue && !await db.Set<InternalFile>().AnyAsync(x => x.OrganizationId == org && x.Id == input.DocumentId && x.StorageKey.StartsWith("work:"), ct)) return NotFound();
        var row = new Contract { OrganizationId = org, ClientAccountId = input.AccountId, Number = input.Number.Trim(),
            Status = "draft", StartsOn = input.StartsOn, EndsOn = input.EndsOn, DocumentId = input.DocumentId };
        db.Add(row);
        foreach (var id in input.ServiceIds) db.Add(new ContractService { OrganizationId = org, ContractId = row.Id, ServiceOfferingId = id });
        await db.SaveChangesAsync(ct); await Event(org, row.Id, "contract.created", new { }, ct);
        return Ok(new { row.Id });
    }

    [HttpPost("contracts/{id:guid}/status")]
    public async Task<IActionResult> ContractStatus(Guid org, Guid id, WorkStatus input, CancellationToken ct)
    {
        if (!await Can(org, "work.write", ct)) return StatusCode(403);
        if (input.Status is not ("draft" or "active" or "closed")) return BadRequest();
        await Lock(org, id, ct);
        var n = await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_management.contracts SET "Status" = {input.Status} WHERE "OrganizationId" = {org} AND "Id" = {id}
          """, ct);
        if (n == 0) return NotFound();
        await Event(org, id, "contract.status", input, ct); return NoContent();
    }

    [HttpPost("contracts/{id:guid}/edit")]
    public async Task<IActionResult> EditContract(Guid org, Guid id, WorkContractEdit input, CancellationToken ct)
    {
        if (!await Can(org, "work.write", ct)) return StatusCode(403);
        if (!Text(input.Number) || input.StartsOn > input.EndsOn) return BadRequest();
        if (input.DocumentId.HasValue && !await db.Set<InternalFile>().AnyAsync(x => x.OrganizationId == org && x.Id == input.DocumentId && x.StorageKey.StartsWith("work:"), ct)) return NotFound();
        await Lock(org, id, ct);
        var n = await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_management.contracts SET "Number" = {input.Number}, "StartsOn" = {input.StartsOn},
            "EndsOn" = {input.EndsOn}, "DocumentId" = {input.DocumentId}, "Revision" = "Revision" + 1
          WHERE "OrganizationId" = {org} AND "Id" = {id} AND "Revision" = {input.Revision}
          """, ct);
        if (n == 0) return Conflict();
        await Event(org, id, "contract.edited", input, ct); return NoContent();
    }

    [HttpPost("teams")]
    public async Task<IActionResult> Team(Guid org, WorkTeamInput input, CancellationToken ct)
    {
        if (!await Can(org, "work.write", ct) || !await Can(org, "work.all", ct)) return StatusCode(403);
        if (!Text(input.Name) || !Text(input.Description, 2000) || input.UserIds is null || input.UserIds.Length > 100 ||
            input.UserIds.Distinct().Count() != input.UserIds.Length) return BadRequest();
        var key = $"work-team:{org}:{input.Name.Trim()}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key},0))", ct);
        if (await db.Set<Team>().AnyAsync(x => x.OrganizationId == org && x.Name == input.Name.Trim(), ct)) return Conflict();
        foreach (var id in input.UserIds) if (!await Staff(org, id, ct)) return BadRequest();
        var row = new Team { OrganizationId = org, Name = input.Name.Trim(), Description = input.Description };
        db.Add(row);
        foreach (var id in input.UserIds) db.Add(new TeamMember { OrganizationId = org, TeamId = row.Id, UserId = id });
        await db.SaveChangesAsync(ct); await Event(org, row.Id, "team.created", new { }, ct); return Ok(new { row.Id });
    }

    [HttpPost("teams/{id:guid}/members")]
    public async Task<IActionResult> TeamMemberChange(Guid org, Guid id, WorkMemberInput input, CancellationToken ct)
    {
        if (!await Can(org, "work.write", ct) || !await Can(org, "work.all", ct)) return StatusCode(403);
        await Lock(org, id, ct);
        if (!await db.Set<Team>().AnyAsync(x => x.OrganizationId == org && x.Id == id, ct)) return NotFound();
        if (input.Add)
        {
            if (!await Staff(org, input.UserId, ct)) return BadRequest();
            if (await db.Set<TeamMember>().AnyAsync(x => x.OrganizationId == org && x.TeamId == id && x.UserId == input.UserId, ct)) return Conflict();
            db.Add(new TeamMember { OrganizationId = org, TeamId = id, UserId = input.UserId });
            await db.SaveChangesAsync(ct);
        }
        else
        {
            var n = await db.Database.ExecuteSqlInterpolatedAsync($"""
              DELETE FROM hub_management.team_members WHERE "OrganizationId" = {org} AND "TeamId" = {id} AND "UserId" = {input.UserId}
              """, ct);
            if (n == 0) return NotFound();
        }
        await Event(org, id, input.Add ? "team.member_added" : "team.member_removed", input, ct);
        return NoContent();
    }

    [HttpPost("projects")]
    public async Task<IActionResult> ProjectCreate(Guid org, WorkProjectInput input, CancellationToken ct)
    {
        if (!await Can(org, "work.write", ct)) return StatusCode(403);
        if (!Text(input.Title) || input.StartsOn > input.DueOn || input.Status is not ("planned" or "active" or "completed") ||
            !await Staff(org, input.OwnerId, ct)) return BadRequest();
        if (!await Scope(org, input.AccountId, ct)) return StatusCode(403);
        if (input.AccountId.HasValue && !await Account(org, input.AccountId.Value, ct) ||
            !await ContractFor(org, input.ContractId, input.AccountId, ct) ||
            input.TeamId.HasValue && !await db.Set<Team>().AnyAsync(x => x.OrganizationId == org && x.Id == input.TeamId, ct)) return NotFound();
        var row = new Project { OrganizationId = org, ClientAccountId = input.AccountId, ContractId = input.ContractId,
            TeamId = input.TeamId, Title = input.Title.Trim(), OwnerUserId = input.OwnerId, Status = input.Status,
            StartsOn = input.StartsOn, DueOn = input.DueOn };
        db.Add(row); await db.SaveChangesAsync(ct); await Event(org, row.Id, "project.created", input, ct); return Ok(new { row.Id });
    }

    [HttpPost("projects/{id:guid}/edit")]
    public async Task<IActionResult> ProjectEdit(Guid org, Guid id, WorkProjectEdit input, CancellationToken ct)
    {
        if (!await Can(org, "work.write", ct)) return StatusCode(403);
        if (!Text(input.Title) || input.Status is not ("planned" or "active" or "completed") || !await Staff(org, input.OwnerId, ct)) return BadRequest();
        await Lock(org, id, ct);
        var n = await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_management.projects SET "Title" = {input.Title}, "Status" = {input.Status}, "OwnerUserId" = {input.OwnerId},
            "DueOn" = {input.DueOn}, "Revision" = "Revision" + 1
          WHERE "OrganizationId" = {org} AND "Id" = {id} AND "Revision" = {input.Revision}
            AND ("StartsOn" IS NULL OR CAST({input.DueOn} AS date) IS NULL OR "StartsOn" <= CAST({input.DueOn} AS date))
          """, ct);
        if (n == 0) return Conflict();
        await Event(org, id, "project.edited", input, ct); return NoContent();
    }

    [HttpPost("milestones")]
    public async Task<IActionResult> MilestoneCreate(Guid org, WorkMilestoneInput input, CancellationToken ct)
    {
        if (!await Can(org, "work.write", ct)) return StatusCode(403);
        if (!Text(input.Title)) return BadRequest();
        if (!await db.Set<Project>().AnyAsync(x => x.OrganizationId == org && x.Id == input.ProjectId, ct)) return NotFound();
        var row = new Milestone { OrganizationId = org, ProjectId = input.ProjectId, Title = input.Title.Trim(), DueOn = input.DueOn };
        db.Add(row); await db.SaveChangesAsync(ct); await Event(org, row.Id, "milestone.created", new { }, ct); return Ok(new { row.Id });
    }

    [HttpPost("milestones/{id:guid}/complete")]
    public async Task<IActionResult> MilestoneComplete(Guid org, Guid id, WorkToggle input, CancellationToken ct)
    {
        if (!await Can(org, "work.write", ct)) return StatusCode(403);
        var n = await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_management.milestones SET "CompletedAt" = CASE WHEN {input.Completed} THEN coalesce("CompletedAt",now()) ELSE NULL END
          WHERE "OrganizationId" = {org} AND "Id" = {id}
          """, ct);
        if (n == 0) return NotFound();
        await Event(org, id, "milestone.updated", input, ct); return NoContent();
    }

    [HttpPost("tasks")]
    public async Task<IActionResult> TaskCreate(Guid org, WorkTaskInput input, CancellationToken ct)
    {
        if (!await Can(org, "work.write", ct)) return StatusCode(403);
        if (!Text(input.Title) || input.Description?.Length > 4000 || !ValidTask(input.Status, input.Priority) ||
            !await Staff(org, input.AssigneeId, ct)) return BadRequest();
        if (!await db.Set<Project>().AnyAsync(x => x.OrganizationId == org && x.Id == input.ProjectId, ct) ||
            input.ParentId.HasValue && !await db.Set<WorkTask>().AnyAsync(x => x.OrganizationId == org && x.Id == input.ParentId && x.ProjectId == input.ProjectId, ct) ||
            input.MilestoneId.HasValue && !await db.Set<Milestone>().AnyAsync(x => x.OrganizationId == org && x.Id == input.MilestoneId && x.ProjectId == input.ProjectId, ct)) return NotFound();
        var row = new WorkTask { OrganizationId = org, ProjectId = input.ProjectId, ParentTaskId = input.ParentId,
            MilestoneId = input.MilestoneId, Title = input.Title.Trim(), Description = input.Description, Status = input.Status,
            Priority = input.Priority, AssigneeUserId = input.AssigneeId, DueAt = input.DueAt,
            CompletedAt = input.Status == "done" ? DateTimeOffset.UtcNow : null };
        db.Add(row); await db.SaveChangesAsync(ct);
        await TaskEvent(org, row.Id, "created", input, ct); return Ok(new { row.Id });
    }
    private static bool ValidTask(string status, string? priority) =>
        status is "todo" or "in-progress" or "done" && priority is null or "low" or "normal" or "high";
    private async Task TaskEvent(Guid org, Guid id, string kind, object detail, CancellationToken ct)
    {
        db.Add(new WorkTaskChange { OrganizationId = org, WorkTaskId = id, ActorUserId = user.UserId,
            ChangeType = kind, Changes = JsonSerializer.Serialize(detail) });
        await db.SaveChangesAsync(ct); await Event(org, id, "task." + kind, detail, ct);
    }

    [HttpPost("tasks/{id:guid}/edit")]
    public async Task<IActionResult> TaskEdit(Guid org, Guid id, WorkTaskEdit input, CancellationToken ct)
    {
        if (!await Can(org, "work.write", ct)) return StatusCode(403);
        if (!Text(input.Title) || input.Description?.Length > 4000 || !ValidTask(input.Status, input.Priority) ||
            !await Staff(org, input.AssigneeId, ct)) return BadRequest();
        await Lock(org, id, ct);
        var previous = await db.Set<WorkTask>().AsNoTracking().SingleOrDefaultAsync(x => x.OrganizationId == org && x.Id == id, ct);
        if (previous is null) return NotFound();
        var n = await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_management.work_tasks SET "Title" = {input.Title}, "Description" = {input.Description},
            "Status" = {input.Status}, "Priority" = {input.Priority}, "AssigneeUserId" = {input.AssigneeId},
            "DueAt" = {input.DueAt}, "Revision" = "Revision" + 1,
            "CompletedAt" = CASE WHEN {input.Status} = 'done' THEN coalesce("CompletedAt",now()) ELSE NULL END
          WHERE "OrganizationId" = {org} AND "Id" = {id} AND "Revision" = {input.Revision}
          """, ct);
        if (n == 0) return Conflict();
        await TaskEvent(org, id, "edited", input, ct);
        if (previous.Status != "done" && input.Status == "done")
            await automation.OnCompleted(org, user.UserId, new WorkTask { Id = previous.Id, OrganizationId = org,
                ProjectId = previous.ProjectId, Title = input.Title, Status = input.Status,
                Priority = input.Priority, AssigneeUserId = input.AssigneeId }, input.Revision + 1, ct);
        return NoContent();
    }

    [HttpPost("tasks/{id:guid}/checks")]
    public async Task<IActionResult> Check(Guid org, Guid id, WorkName input, CancellationToken ct)
    {
        if (!await Can(org, "work.write", ct)) return StatusCode(403);
        if (!Text(input.Name, 500)) return BadRequest();
        await Lock(org, id, ct);
        if (!await db.Set<WorkTask>().AnyAsync(x => x.OrganizationId == org && x.Id == id, ct)) return NotFound();
        var position = await db.Set<WorkChecklistItem>().CountAsync(x => x.OrganizationId == org && x.WorkTaskId == id, ct);
        var row = new WorkChecklistItem { OrganizationId = org, WorkTaskId = id, Text = input.Name.Trim(), Position = position };
        db.Add(row); await db.SaveChangesAsync(ct); await TaskEvent(org, id, "check.created", new { row.Id }, ct); return Ok(new { row.Id });
    }

    [HttpPost("tasks/{id:guid}/checks/{checkId:guid}/toggle")]
    public async Task<IActionResult> Toggle(Guid org, Guid id, Guid checkId, WorkToggle input, CancellationToken ct)
    {
        if (!await Can(org, "work.write", ct)) return StatusCode(403);
        await Lock(org, id, ct);
        var n = await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_management.work_checklist_items SET "CompletedAt" = CASE WHEN {input.Completed} THEN now() ELSE NULL END,
            "CompletedByUserId" = CASE WHEN {input.Completed} THEN CAST({user.UserId} AS uuid) ELSE NULL END
          WHERE "OrganizationId" = {org} AND "WorkTaskId" = {id} AND "Id" = {checkId}
          """, ct);
        if (n == 0) return NotFound();
        await TaskEvent(org, id, "check.updated", new { checkId, input.Completed }, ct); return NoContent();
    }

    [HttpPost("tasks/{id:guid}/comments")]
    public async Task<IActionResult> Comment(Guid org, Guid id, WorkName input, CancellationToken ct)
    {
        if (!await Can(org, "work.write", ct)) return StatusCode(403);
        if (!Text(input.Name, 4000)) return BadRequest();
        if (!await db.Set<WorkTask>().AnyAsync(x => x.OrganizationId == org && x.Id == id, ct)) return NotFound();
        var row = new WorkTaskComment { OrganizationId = org, WorkTaskId = id, AuthorUserId = user.UserId, Body = input.Name };
        db.Add(row); await db.SaveChangesAsync(ct); await TaskEvent(org, id, "commented", new { row.Id }, ct); return Ok(new { row.Id });
    }

    [HttpPost("files")]
    [RequestSizeLimit(3000000)]
    public async Task<IActionResult> Upload(Guid org, CrmFileInput input, CancellationToken ct)
    {
        if (!await Can(org, "work.write", ct)) return StatusCode(403);
        if (!Text(input.FileName) || input.FileName.Contains('/') || input.FileName.Contains('\\') ||
            !input.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) || input.Content is null || input.Content.Length > 2796204) return BadRequest();
        byte[] bytes;
        try { bytes = Convert.FromBase64String(input.Content); } catch (FormatException) { return BadRequest(); }
        if (bytes.Length is < 8 or > 2097152 || !bytes.AsSpan(0,5).SequenceEqual("%PDF-"u8) ||
            bytes.AsSpan(Math.Max(0,bytes.Length-1024)).IndexOf("%%EOF"u8) < 0) return BadRequest();
        var row = new InternalFile { OrganizationId = org, StorageKey = "work:" + Guid.NewGuid(), FileName = input.FileName,
            ContentType = "application/pdf", SizeBytes = bytes.Length, UploadedByUserId = user.UserId };
        db.Add(row); await db.SaveChangesAsync(ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO hub_management.work_files (organization_id,file_id,content) VALUES ({org},{row.Id},{bytes})", ct);
        await Event(org, row.Id, "file.uploaded", new { size = bytes.Length }, ct); return Ok(new { row.Id });
    }

    [HttpGet("files/{id:guid}")]
    public async Task<IActionResult> Download(Guid org, Guid id, CancellationToken ct)
    {
        if (!await Can(org, "work.read", ct)) return StatusCode(403);
        var row = await db.Set<InternalFile>().AsNoTracking().SingleOrDefaultAsync(x => x.OrganizationId == org && x.Id == id && x.StorageKey.StartsWith("work:"), ct);
        if (row is null) return NotFound();
        var bytes = (await db.Database.SqlQuery<byte[]>($"SELECT content AS \"Value\" FROM hub_management.work_files WHERE organization_id = {org} AND file_id = {id}").ToListAsync(ct)).SingleOrDefault();
        return bytes is null ? NotFound() : File(bytes, "application/pdf", row.FileName);
    }

    [HttpPost("tasks/{id:guid}/attachments")]
    public async Task<IActionResult> Attach(Guid org, Guid id, WorkAttachmentInput input, CancellationToken ct)
    {
        if (!await Can(org, "work.write", ct)) return StatusCode(403);
        if (input.Description?.Length > 1000) return BadRequest();
        if (!await db.Set<WorkTask>().AnyAsync(x => x.OrganizationId == org && x.Id == id, ct) ||
            !await db.Set<InternalFile>().AnyAsync(x => x.OrganizationId == org && x.Id == input.FileId && x.StorageKey.StartsWith("work:"), ct)) return NotFound();
        var row = new WorkTaskAttachment { OrganizationId = org, WorkTaskId = id, InternalFileId = input.FileId, Description = input.Description };
        db.Add(row); await db.SaveChangesAsync(ct); await TaskEvent(org, id, "attached", new { row.Id }, ct); return Ok(new { row.Id });
    }

    [HttpPost("tasks/{id:guid}/share")]
    public async Task<IActionResult> Share(Guid org, Guid id, WorkShareInput input, CancellationToken ct)
    {
        if (!await Can(org, "work.share", ct)) return StatusCode(403);
        if (!input.Confirmed || !Text(input.Content, 4000)) return BadRequest();
        var matches = await (from t in db.Set<WorkTask>() join p in db.Set<Project>() on t.ProjectId equals (Guid?)p.Id
            join a in db.Set<ClientAccount>() on p.ClientAccountId equals (Guid?)a.Id
            where t.OrganizationId == org && p.OrganizationId == org && a.OrganizationId == org && t.Id == id &&
              a.TenantId == input.TenantId && a.Status == "active" select t.Id).AnyAsync(ct);
        if (!matches) return NotFound();
        var row = new WorkSharing { OrganizationId = org, WorkTaskId = id, TenantId = input.TenantId,
            SharedByUserId = user.UserId, Content = input.Content };
        db.Add(row); await db.SaveChangesAsync(ct); await Event(org, row.Id, "share.created", new { taskId = id }, ct); return Ok(new { row.Id });
    }

    [HttpPost("shares/{id:guid}/revoke")]
    public async Task<IActionResult> Revoke(Guid org, Guid id, CancellationToken ct)
    {
        if (!await Can(org, "work.share", ct)) return StatusCode(403);
        var n = await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_management.work_shares SET "RevokedAt" = now() WHERE "OrganizationId" = {org} AND "Id" = {id} AND "RevokedAt" IS NULL
          """, ct);
        if (n == 0) return Conflict();
        await Event(org, id, "share.revoked", new { }, ct); return NoContent();
    }
}

public sealed record WorkEvent(Guid Id, Guid ActorId, Guid ResourceId, string Kind, DateTimeOffset CreatedAt);
public sealed record WorkName(string Name);
public sealed record WorkAccountEdit(string Name, string ExpectedName);
public sealed record WorkContractEdit(string Number, DateOnly? StartsOn, DateOnly? EndsOn, Guid? DocumentId, int Revision);
public sealed record WorkStatus(string Status);
public sealed record WorkServiceInput(string Name, string Description);
public sealed record WorkContractInput(Guid AccountId, string Number, DateOnly? StartsOn, DateOnly? EndsOn, Guid? DocumentId, Guid[] ServiceIds);
public sealed record WorkTeamInput(string Name, string Description, Guid[] UserIds);
public sealed record WorkMemberInput(Guid UserId, bool Add);
public sealed record WorkProjectInput(string Title, Guid? AccountId, Guid? ContractId, Guid? TeamId, Guid? OwnerId, string Status, DateOnly? StartsOn, DateOnly? DueOn);
public sealed record WorkProjectEdit(string Title, Guid? OwnerId, string Status, DateOnly? DueOn, int Revision);
public sealed record WorkMilestoneInput(Guid ProjectId, string Title, DateOnly? DueOn);
public sealed record WorkTaskInput(Guid ProjectId, Guid? ParentId, Guid? MilestoneId, string Title, string? Description, string Status, string? Priority, Guid? AssigneeId, DateTimeOffset? DueAt);
public sealed record WorkTaskEdit(string Title, string? Description, string Status, string? Priority, Guid? AssigneeId, DateTimeOffset? DueAt, int Revision);
public sealed record WorkToggle(bool Completed);
public sealed record WorkAttachmentInput(Guid FileId, string? Description);
public sealed record WorkShareInput(Guid TenantId, string Content, bool Confirmed);

[ApiController, Authorize]
[Route("api/v1/tenants/{tenantId:guid}/shared-work")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class SharedWorkController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(Guid tenantId, CancellationToken ct) =>
        Ok(await db.Set<WorkSharing>().AsNoTracking().Where(x => x.TenantId == tenantId && x.RevokedAt == null)
            .OrderByDescending(x => x.CreatedAt).Select(x => new { x.Id, x.Content, x.CreatedAt }).Take(200).ToListAsync(ct));
}
