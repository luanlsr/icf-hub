using System.Text.Json;
using System.Security.Cryptography;
using System.Text;
using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController, Authorize]
[Route("api/v1/management/organizations/{org:guid}/crm")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class CommercialCrmController(AppDbContext db, ICurrentUserContext user) : ControllerBase
{
    private async Task<bool> Can(Guid org, string cap, CancellationToken ct) =>
        (await db.Database.SqlQuery<bool>($"SELECT hub_management.crm_can({org},{cap}) AS \"Value\"").ToListAsync(ct)).Single();
    private Task<int> Lock(Guid org, Guid id, CancellationToken ct)
    {
        var key = $"crm:{org}:{id}";
        return db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key},0))", ct);
    }
    private Task<int> Event(Guid org, string kind, Guid id, object detail, CancellationToken ct)
    {
        var json = JsonSerializer.Serialize(detail);
        return db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_management.crm_events (id,organization_id,actor_id,kind,resource_id,detail)
          VALUES ({Guid.NewGuid()},{org},{user.UserId},{kind},{id},CAST({json} AS jsonb))
          """, ct);
    }
    private static bool Text(string? s, int max = 160) => !string.IsNullOrWhiteSpace(s) && s.Length <= max;
    private static bool Money(decimal? amount, string? currency) => amount is >= 0 and < 10000000000000000m
        && decimal.Round(amount.Value, 8) == amount && currency is { Length: 3 }
        && currency.All(c => c is >= 'A' and <= 'Z');
    private Task<bool> Retired(Guid org, Guid stage, CancellationToken ct) =>
        db.Database.SqlQuery<bool>($"""
          SELECT EXISTS (SELECT 1 FROM hub_management.crm_retired_stages WHERE organization_id = {org} AND stage_id = {stage}) AS "Value"
          """).SingleAsync(ct);

    private async Task<bool> CanGovern(Guid org, CancellationToken ct) =>
        await db.ManagementOrganizations.AnyAsync(x => x.Id == org && x.Slug == "ilimit", ct) &&
        (await db.Database.SqlQueryRaw<bool>("SELECT hub_management.catalog_admin() AS \"Value\"").ToListAsync(ct)).Single();

    [HttpGet("capabilities")]
    public async Task<IActionResult> Capabilities(Guid org, CancellationToken ct)
    {
        if (!await CanGovern(org, ct)) return StatusCode(403);
        var roles = await db.StaffRoles.AsNoTracking().Where(x => x.OrganizationId == org).ToListAsync(ct);
        var caps = await db.Set<StaffCapability>().AsNoTracking().Where(x => x.Code.StartsWith("crm.") || x.Code.StartsWith("work.")).ToListAsync(ct);
        var grants = await db.Set<StaffRoleCapability>().AsNoTracking().Where(x => x.OrganizationId == org).ToListAsync(ct);
        return Ok(new { roles, caps, grants });
    }

    [HttpPost("capabilities")]
    public async Task<IActionResult> SetCapability(Guid org, CapabilityInput input, CancellationToken ct)
    {
        if (!await CanGovern(org, ct)) return StatusCode(403);
        await Lock(org, input.RoleId, ct);
        if (!await db.StaffRoles.AnyAsync(x => x.OrganizationId == org && x.Id == input.RoleId, ct)) return NotFound();
        var cap = await db.Set<StaffCapability>().AsNoTracking().SingleOrDefaultAsync(x => x.Id == input.CapabilityId && (x.Code.StartsWith("crm.") || x.Code.StartsWith("work.")), ct);
        if (cap is null) return NotFound();
        var exists = await db.Set<StaffRoleCapability>().AnyAsync(x => x.OrganizationId == org && x.StaffRoleId == input.RoleId && x.StaffCapabilityId == cap.Id, ct);
        if (exists == input.Enabled) return NoContent();
        if (input.Enabled) db.Add(new StaffRoleCapability { OrganizationId = org, StaffRoleId = input.RoleId, StaffCapabilityId = cap.Id });
        else await db.Database.ExecuteSqlInterpolatedAsync($"""
          DELETE FROM hub_management.staff_role_capabilities WHERE "OrganizationId" = {org}
            AND "StaffRoleId" = {input.RoleId} AND "StaffCapabilityId" = {cap.Id}
          """, ct);
        await db.SaveChangesAsync(ct);
        await Event(org, input.Enabled ? "capability.granted" : "capability.revoked", input.RoleId, new { cap.Code }, ct);
        return NoContent();
    }

    [HttpGet("leads")]
    public async Task<IActionResult> Leads(Guid org, string? search, string? source, int page = 1, CancellationToken ct = default)
    {
        if (!await Can(org, "crm.read", ct)) return StatusCode(403);
        if (page is < 1 or > 100000 || search?.Length > 160 || source?.Length > 160) return BadRequest();
        var query = from l in db.Set<Lead>().AsNoTracking()
                    join p in db.Set<ProspectCompany>() on new { l.OrganizationId, Id = l.ProspectCompanyId } equals new { p.OrganizationId, p.Id }
                    where l.OrganizationId == org && (source == null || l.Source == source)
                      && (search == null || EF.Functions.ILike(p.Name, "%" + search + "%"))
                    select new { l.Id, l.ProspectCompanyId, Company = p.Name, l.ContactId, l.Source, l.OwnerUserId, l.Status, l.CreatedAt };
        return Ok(await query.OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id).Skip((page - 1) * 25).Take(25).ToListAsync(ct));
    }

    [HttpPost("leads")]
    public async Task<IActionResult> CreateLead(Guid org, LeadInput input, CancellationToken ct)
    {
        if (!await Can(org, "crm.write", ct)) return StatusCode(403);
        if (!Text(input.Company) || !Text(input.Source) || (input.ContactName != null && !Text(input.ContactName)) ||
            (input.Email != null && (input.ContactName == null || input.Email.Length > 320))) return BadRequest();
        await Lock(org, org, ct);
        var name = input.Company.Trim();
        var normalized = name.ToUpperInvariant();
        var duplicates = await db.Set<ProspectCompany>().Where(x => x.OrganizationId == org && x.Name.ToUpper() == normalized)
            .Select(x => x.Id).ToListAsync(ct);
        if (input.ProspectId.HasValue && !await db.Set<ProspectCompany>().AnyAsync(x => x.OrganizationId == org && x.Id == input.ProspectId, ct))
            return NotFound();
        var prospectId = input.ProspectId ?? Guid.NewGuid();
        if (!input.ProspectId.HasValue)
            db.Add(new ProspectCompany { OrganizationId = org, Id = prospectId, Name = name, Source = input.Source.Trim(), OwnerUserId = user.UserId });
        Contact? contact = null;
        if (input.ContactName != null)
        {
            contact = new Contact { OrganizationId = org, ProspectCompanyId = prospectId, Name = input.ContactName.Trim(), Email = input.Email?.Trim() };
            db.Add(contact);
        }
        var lead = new Lead { OrganizationId = org, ProspectCompanyId = prospectId, ContactId = contact?.Id,
            Source = input.Source.Trim(), OwnerUserId = user.UserId, Status = "open" };
        db.Add(lead);
        await db.SaveChangesAsync(ct);
        await Event(org, "lead.created", lead.Id, new { prospectId, contactId = contact?.Id }, ct);
        return Ok(new { lead.Id, prospectId, possibleDuplicates = duplicates });
    }

    [HttpGet("workspace")]
    public async Task<IActionResult> Workspace(Guid org, CancellationToken ct)
    {
        if (!await Can(org, "crm.read", ct)) return StatusCode(403);
        var pipelines = await db.Set<Pipeline>().AsNoTracking().Where(x => x.OrganizationId == org).ToListAsync(ct);
        var stages = await db.Set<PipelineStage>().AsNoTracking().Where(x => x.OrganizationId == org).OrderBy(x => x.Position).ToListAsync(ct);
        var opportunities = await db.Set<Opportunity>().AsNoTracking().Where(x => x.OrganizationId == org).OrderByDescending(x => x.CreatedAt).Take(200).ToListAsync(ct);
        var proposals = await db.Set<Proposal>().AsNoTracking().Where(x => x.OrganizationId == org).ToListAsync(ct);
        var versions = await db.Set<ProposalVersion>().AsNoTracking().Where(x => x.OrganizationId == org).OrderByDescending(x => x.Version).ToListAsync(ct);
        var activities = await db.Set<CommercialActivity>().AsNoTracking().Where(x => x.OrganizationId == org).OrderBy(x => x.DueAt).Take(200).ToListAsync(ct);
        var retired = await db.Database.SqlQuery<Guid>($"""
          SELECT stage_id AS "Value" FROM hub_management.crm_retired_stages WHERE organization_id = {org}
          """).ToListAsync(ct);
        return Ok(new { pipelines, stages, retired, opportunities, proposals, versions, activities });
    }

    [HttpPost("pipelines")]
    public async Task<IActionResult> Pipeline(Guid org, PipelineInput input, CancellationToken ct)
    {
        if (!await Can(org, "crm.manage", ct)) return StatusCode(403);
        if (!Text(input.Name) || input.Stages is null || input.Stages.Length is < 1 or > 50 ||
            input.Stages.Any(s => !Text(s.Name) || s.ClosingState is not ("open" or "won" or "lost"))) return BadRequest();
        var pipeline = new Pipeline { OrganizationId = org, Name = input.Name.Trim() };
        db.Add(pipeline);
        for (var i = 0; i < input.Stages.Length; i++)
            db.Add(new PipelineStage { OrganizationId = org, PipelineId = pipeline.Id, Name = input.Stages[i].Name.Trim(),
                ClosingState = input.Stages[i].ClosingState, Position = i });
        await db.SaveChangesAsync(ct);
        await Event(org, "pipeline.created", pipeline.Id, new { count = input.Stages.Length }, ct);
        return Ok(new { pipeline.Id });
    }

    [HttpPost("pipelines/{id:guid}/order")]
    public async Task<IActionResult> Order(Guid org, Guid id, StageOrder input, CancellationToken ct)
    {
        if (!await Can(org, "crm.manage", ct)) return StatusCode(403);
        await Lock(org, id, ct);
        var allStages = await db.Set<PipelineStage>().AsNoTracking().Where(x => x.OrganizationId == org && x.PipelineId == id).ToListAsync(ct);
        var stages = new List<PipelineStage>();
        foreach (var stage in allStages) if (!await Retired(org, stage.Id, ct)) stages.Add(stage);
        if (input.StageIds is null || stages.Count == 0 || input.StageIds.Length != stages.Count ||
            !stages.Select(x => x.Id).ToHashSet().SetEquals(input.StageIds)) return BadRequest();
        for (var i = 0; i < input.StageIds.Length; i++)
        {
            var stage = input.StageIds[i];
            await db.Database.ExecuteSqlInterpolatedAsync($"""
              UPDATE hub_management.pipeline_stages SET "Position" = {i}
              WHERE "OrganizationId" = {org} AND "PipelineId" = {id} AND "Id" = {stage}
              """, ct);
        }
        await Event(org, "pipeline.reordered", id, new { previous = stages.OrderBy(x => x.Position).Select(x => x.Id), input.StageIds }, ct);
        return NoContent();
    }

    [HttpPost("pipelines/{id:guid}/stages/{stageId:guid}/retire")]
    public async Task<IActionResult> Retire(Guid org, Guid id, Guid stageId, RetireStage input, CancellationToken ct)
    {
        if (!await Can(org, "crm.manage", ct)) return StatusCode(403);
        await Lock(org, id, ct);
        var stage = await db.Set<PipelineStage>().AsNoTracking().SingleOrDefaultAsync(x => x.OrganizationId == org && x.PipelineId == id && x.Id == stageId, ct);
        if (stage is null) return NotFound();
        if (await Retired(org, stageId, ct)) return Conflict();
        var open = await db.Set<Opportunity>().AsNoTracking().Where(x => x.OrganizationId == org && x.PipelineId == id
            && x.PipelineStageId == stageId && x.ClosedAt == null).ToListAsync(ct);
        if (open.Count > 0)
        {
            if (!await Can(org, "crm.write", ct)) return StatusCode(403);
            if (!input.Confirmed || !input.ReplacementId.HasValue || !Text(input.Reason, 1000) ||
                input.ReplacementId == stageId || !await db.Set<PipelineStage>().AnyAsync(x => x.OrganizationId == org &&
                    x.PipelineId == id && x.Id == input.ReplacementId && x.ClosingState == "open", ct) ||
                await Retired(org, input.ReplacementId.Value, ct)) return BadRequest();
            foreach (var op in open.OrderBy(x => x.Id))
            {
                await Lock(org, op.Id, ct);
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                  UPDATE hub_management.opportunities SET "PipelineStageId" = {input.ReplacementId.Value}
                  WHERE "OrganizationId" = {org} AND "Id" = {op.Id}
                  """, ct);
                db.Add(new OpportunityStageChange { OrganizationId = org, OpportunityId = op.Id, FromStageId = stageId,
                    ToStageId = input.ReplacementId.Value, ActorUserId = user.UserId, Reason = input.Reason });
            }
        }
        else if (input.ReplacementId.HasValue) return BadRequest();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_management.crm_retired_stages (organization_id,stage_id,replacement_id,actor_id)
          VALUES ({org},{stageId},{input.ReplacementId},{user.UserId})
          """, ct);
        await db.SaveChangesAsync(ct);
        await Event(org, "stage.retired", stageId, new { input.ReplacementId, moved = open.Count }, ct);
        return NoContent();
    }

    [HttpPost("opportunities")]
    public async Task<IActionResult> Opportunity(Guid org, OpportunityInput input, CancellationToken ct)
    {
        if (!await Can(org, "crm.write", ct)) return StatusCode(403);
        if (!Text(input.Title) || !Money(input.Amount, input.Currency) || !input.ExpectedCloseOn.HasValue) return BadRequest();
        await Lock(org, input.PipelineId, ct);
        if (await Retired(org, input.StageId, ct)) return Conflict();
        var lead = await db.Set<Lead>().AsNoTracking().SingleOrDefaultAsync(x => x.OrganizationId == org && x.Id == input.LeadId, ct);
        var stage = await db.Set<PipelineStage>().AsNoTracking().SingleOrDefaultAsync(x => x.OrganizationId == org && x.Id == input.StageId
            && x.PipelineId == input.PipelineId && x.ClosingState == "open", ct);
        if (lead is null || stage is null) return NotFound();
        var opportunity = new Opportunity { OrganizationId = org, LeadId = lead.Id, ProspectCompanyId = lead.ProspectCompanyId,
            PipelineId = input.PipelineId, PipelineStageId = stage.Id, OwnerUserId = user.UserId, Title = input.Title.Trim(),
            Amount = input.Amount, Currency = input.Currency, ExpectedCloseOn = input.ExpectedCloseOn };
        db.Add(opportunity);
        db.Add(new OpportunityStageChange { OrganizationId = org, OpportunityId = opportunity.Id, ToStageId = stage.Id, ActorUserId = user.UserId });
        if (lead.ContactId.HasValue) db.Add(new OpportunityContact { OrganizationId = org, OpportunityId = opportunity.Id, ContactId = lead.ContactId.Value });
        await db.SaveChangesAsync(ct);
        await Event(org, "opportunity.created", opportunity.Id, new { stageId = stage.Id }, ct);
        return Ok(new { opportunity.Id });
    }

    [HttpPost("opportunities/{id:guid}/stage")]
    public async Task<IActionResult> Move(Guid org, Guid id, StageMove input, CancellationToken ct)
    {
        if (!await Can(org, "crm.write", ct)) return StatusCode(403);
        var pipeline = await db.Set<Opportunity>().AsNoTracking().Where(x => x.OrganizationId == org && x.Id == id)
            .Select(x => (Guid?)x.PipelineId).SingleOrDefaultAsync(ct);
        if (!pipeline.HasValue) return NotFound();
        await Lock(org, pipeline.Value, ct);
        await Lock(org, id, ct);
        if (await Retired(org, input.StageId, ct)) return Conflict();
        if (input.Reason?.Length > 1000) return BadRequest();
        var op = await db.Set<Opportunity>().AsNoTracking().SingleOrDefaultAsync(x => x.OrganizationId == org && x.Id == id, ct);
        if (op is null) return NotFound();
        if (op.ClosedAt.HasValue || op.PipelineStageId != input.ExpectedStageId) return Conflict();
        var stage = await db.Set<PipelineStage>().AsNoTracking().SingleOrDefaultAsync(x => x.OrganizationId == org && x.Id == input.StageId && x.PipelineId == op.PipelineId, ct);
        if (stage is null || stage.Id == op.PipelineStageId) return BadRequest();
        if (stage.ClosingState == "lost" && !Text(input.Reason, 1000)) return BadRequest();
        var closed = stage.ClosingState is "won" or "lost" ? DateTimeOffset.UtcNow : (DateTimeOffset?)null;
        var loss = stage.ClosingState == "lost" ? input.Reason : null;
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_management.opportunities SET "PipelineStageId" = {stage.Id}, "ClosedAt" = {closed}, "LossReason" = {loss}
          WHERE "OrganizationId" = {org} AND "Id" = {id}
          """, ct);
        db.Add(new OpportunityStageChange { OrganizationId = org, OpportunityId = id, FromStageId = op.PipelineStageId,
            ToStageId = stage.Id, ActorUserId = user.UserId, Reason = input.Reason });
        await db.SaveChangesAsync(ct);
        await Event(org, "opportunity.stage_changed", id, new { from = op.PipelineStageId, to = stage.Id }, ct);
        return NoContent();
    }

    [HttpPost("opportunities/{id:guid}/details")]
    public async Task<IActionResult> Details(Guid org, Guid id, OpportunityDetails input, CancellationToken ct)
    {
        if (!await Can(org, "crm.write", ct)) return StatusCode(403);
        if (!Money(input.Amount, input.Currency) || !input.ExpectedCloseOn.HasValue) return BadRequest();
        await Lock(org, id, ct);
        var op = await db.Set<Opportunity>().AsNoTracking().SingleOrDefaultAsync(x => x.OrganizationId == org && x.Id == id, ct);
        if (op is null) return NotFound();
        if (op.ClosedAt.HasValue || op.PipelineStageId != input.ExpectedStageId) return Conflict();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_management.opportunities SET "Amount" = {input.Amount}, "Currency" = {input.Currency},
            "ExpectedCloseOn" = {input.ExpectedCloseOn} WHERE "OrganizationId" = {org} AND "Id" = {id}
          """, ct);
        await Event(org, "opportunity.details_updated", id, new { input.Amount, input.Currency, input.ExpectedCloseOn }, ct);
        return NoContent();
    }

    [HttpPost("opportunities/{id:guid}/proposals")]
    public async Task<IActionResult> Proposal(Guid org, Guid id, ProposalInput input, CancellationToken ct)
    {
        if (!await Can(org, "crm.write", ct)) return StatusCode(403);
        if (!Text(input.Title) || !Money(input.Amount, input.Currency) || input.Terms?.Length > 4000) return BadRequest();
        if (!await db.Set<Opportunity>().AnyAsync(x => x.OrganizationId == org && x.Id == id, ct)) return NotFound();
        if (input.DocumentId.HasValue && !(await db.Database.SqlQuery<bool>($"""
          SELECT EXISTS (SELECT 1 FROM hub_management.crm_files WHERE organization_id = {org} AND file_id = {input.DocumentId}) AS "Value"
          """).SingleAsync(ct))) return NotFound();
        await Lock(org, input.ProposalId ?? id, ct);
        Proposal proposal;
        if (input.ProposalId.HasValue)
        {
            proposal = (await db.Set<Proposal>().AsNoTracking().SingleOrDefaultAsync(x => x.OrganizationId == org
                && x.Id == input.ProposalId && x.OpportunityId == id, ct))!;
            if (proposal is null) return NotFound();
        }
        else { proposal = new Proposal { OrganizationId = org, OpportunityId = id, Title = input.Title.Trim(), Status = "draft" }; db.Add(proposal); }
        var version = (await db.Set<ProposalVersion>().Where(x => x.OrganizationId == org && x.ProposalId == proposal.Id)
            .Select(x => (int?)x.Version).MaxAsync(ct) ?? 0) + 1;
        db.Add(new ProposalVersion { OrganizationId = org, ProposalId = proposal.Id, Version = version, Amount = input.Amount!.Value,
            Currency = input.Currency!, Terms = input.Terms, AuthorUserId = user.UserId, DocumentId = input.DocumentId });
        await db.SaveChangesAsync(ct);
        await Event(org, "proposal.version_created", proposal.Id, new { version }, ct);
        return Ok(new { proposal.Id, version });
    }

    [HttpPost("files")]
    [RequestSizeLimit(3000000)]
    public async Task<IActionResult> Upload(Guid org, CrmFileInput input, CancellationToken ct)
    {
        if (!await Can(org, "crm.write", ct)) return StatusCode(403);
        if (!Text(input.FileName) || input.FileName.Contains('/') || input.FileName.Contains('\\') || Path.GetFileName(input.FileName) != input.FileName ||
            !input.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) ||
            input.Content is null || input.Content.Length > 2796204) return BadRequest();
        byte[] bytes;
        try { bytes = System.Convert.FromBase64String(input.Content); } catch (FormatException) { return BadRequest(); }
        if (bytes.Length is < 8 or > 2097152 || !bytes.AsSpan(0,5).SequenceEqual("%PDF-"u8) ||
            bytes.AsSpan(Math.Max(0, bytes.Length - 1024)).IndexOf("%%EOF"u8) < 0) return BadRequest();
        var file = new InternalFile { OrganizationId = org, StorageKey = "crm:" + Guid.NewGuid(), FileName = input.FileName,
            ContentType = "application/pdf", SizeBytes = bytes.Length, UploadedByUserId = user.UserId };
        db.Add(file);
        await db.SaveChangesAsync(ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_management.crm_files (organization_id,file_id,content) VALUES ({org},{file.Id},{bytes})
          """, ct);
        await Event(org, "file.uploaded", file.Id, new { size = bytes.Length }, ct);
        return Ok(new { file.Id });
    }

    [HttpGet("files/{id:guid}")]
    public async Task<IActionResult> Download(Guid org, Guid id, CancellationToken ct)
    {
        if (!await Can(org, "crm.read", ct)) return StatusCode(403);
        var file = await db.Set<InternalFile>().AsNoTracking().SingleOrDefaultAsync(x => x.OrganizationId == org && x.Id == id, ct);
        if (file is null) return NotFound();
        var content = (await db.Database.SqlQuery<byte[]>($"""
          SELECT content AS "Value" FROM hub_management.crm_files WHERE organization_id = {org} AND file_id = {id}
          """).ToListAsync(ct)).SingleOrDefault();
        if (content is null) return NotFound();
        await Event(org, "file.downloaded", id, new { }, ct);
        return File(content, "application/pdf", file.FileName);
    }

    [HttpPost("activities")]
    public async Task<IActionResult> Activity(Guid org, ActivityInput input, CancellationToken ct)
    {
        if (!await Can(org, "crm.write", ct)) return StatusCode(403);
        if (!Text(input.Subject) || !Text(input.Kind) || input.Notes?.Length > 4000 || !input.DueAt.HasValue ||
            (input.LeadId.HasValue == input.OpportunityId.HasValue)) return BadRequest();
        if (input.LeadId.HasValue && !await db.Set<Lead>().AnyAsync(x => x.OrganizationId == org && x.Id == input.LeadId, ct)) return NotFound();
        if (input.OpportunityId.HasValue && !await db.Set<Opportunity>().AnyAsync(x => x.OrganizationId == org && x.Id == input.OpportunityId, ct)) return NotFound();
        var activity = new CommercialActivity { OrganizationId = org, LeadId = input.LeadId, OpportunityId = input.OpportunityId,
            ResponsibleUserId = user.UserId, Kind = input.Kind.Trim(), Subject = input.Subject.Trim(), Notes = input.Notes, DueAt = input.DueAt };
        db.Add(activity);
        await db.SaveChangesAsync(ct);
        await Event(org, "activity.created", activity.Id, new { }, ct);
        return Ok(new { activity.Id });
    }

    [HttpPost("activities/{id:guid}/complete")]
    public async Task<IActionResult> Complete(Guid org, Guid id, CancellationToken ct)
    {
        if (!await Can(org, "crm.write", ct)) return StatusCode(403);
        var changed = await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_management.commercial_activities SET "CompletedAt" = now()
          WHERE "OrganizationId" = {org} AND "Id" = {id} AND "CompletedAt" IS NULL
          """, ct);
        if (changed == 0) return Conflict();
        await Event(org, "activity.completed", id, new { }, ct);
        return NoContent();
    }

    [HttpGet("opportunities/{id:guid}/history")]
    public async Task<IActionResult> History(Guid org, Guid id, CancellationToken ct)
    {
        if (!await Can(org, "crm.read", ct)) return StatusCode(403);
        return Ok(await db.Set<OpportunityStageChange>().AsNoTracking().Where(x => x.OrganizationId == org && x.OpportunityId == id)
            .OrderBy(x => x.CreatedAt).ToListAsync(ct));
    }

    [HttpGet("opportunities/{id:guid}/conversion-preview")]
    public async Task<IActionResult> Preview(Guid org, Guid id, CancellationToken ct)
    {
        if (!await Can(org, "crm.convert", ct)) return StatusCode(403);
        var op = await db.Set<Opportunity>().AsNoTracking().SingleOrDefaultAsync(x => x.OrganizationId == org && x.Id == id, ct);
        if (op is null) return NotFound();
        var stage = await db.Set<PipelineStage>().AsNoTracking().SingleAsync(x => x.OrganizationId == org && x.Id == op.PipelineStageId, ct);
        var existing = await db.Set<OpportunityConversion>().AsNoTracking().SingleOrDefaultAsync(x => x.OrganizationId == org && x.OpportunityId == id, ct);
        var candidates = await db.Set<ClientAccount>().AsNoTracking().Where(x => x.OrganizationId == org && x.TenantId == null)
            .Select(x => new { x.Id, x.Name }).ToListAsync(ct);
        var accountIds = candidates.Select(x => x.Id).ToArray();
        var contracts = await db.Set<Contract>().AsNoTracking().Where(x => x.OrganizationId == org && accountIds.Contains(x.ClientAccountId))
            .Select(x => new { x.Id, x.ClientAccountId, x.Number }).ToListAsync(ct);
        var onboardings = await db.Set<ClientOnboarding>().AsNoTracking().Where(x => x.OrganizationId == org && accountIds.Contains(x.ClientAccountId))
            .Select(x => new { x.Id, x.ClientAccountId, x.ContractId }).ToListAsync(ct);
        return Ok(new { eligible = stage.ClosingState == "won" && op.ClosedAt.HasValue, existing, candidates,
            contracts, onboardings,
            create = new[] { "client-account", "contract", "onboarding" },
            tenant = "Não criado automaticamente" });
    }

    [HttpPost("opportunities/{id:guid}/link-invitation")]
    public async Task<IActionResult> LinkInvitation(Guid org, Guid id, LinkInvitationInput input, CancellationToken ct)
    {
        if (!await Can(org, "crm.convert", ct)) return StatusCode(403);
        var now = DateTimeOffset.UtcNow;
        if (input.TenantId == Guid.Empty || input.ExpiresAt <= now || input.ExpiresAt > now.AddDays(7)) return BadRequest();
        var conversion = await db.Set<OpportunityConversion>().AsNoTracking().SingleOrDefaultAsync(x => x.OrganizationId == org && x.OpportunityId == id, ct);
        if (conversion is null) return NotFound();
        var key = $"crm-account:{org}:{conversion.ClientAccountId}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key},0))", ct);
        if (!await db.Set<ClientAccount>().AnyAsync(x => x.OrganizationId == org && x.Id == conversion.ClientAccountId && x.TenantId == null, ct))
            return Conflict();
        var token = System.Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
        var hash = System.Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token))).ToLowerInvariant();
        var intent = Guid.NewGuid();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_management.crm_link_intents (id,organization_id,account_id,token_hash,issued_by,expires_at,intended_tenant_id)
          VALUES ({intent},{org},{conversion.ClientAccountId},{hash},{user.UserId},{input.ExpiresAt},{input.TenantId})
          """, ct);
        await Event(org, "tenant_link.invited", id, new { intent, input.ExpiresAt }, ct);
        return Ok(new { id = intent, token, input.ExpiresAt });
    }

    [HttpPost("opportunities/{id:guid}/convert")]
    public async Task<IActionResult> Convert(Guid org, Guid id, ConversionInput input, CancellationToken ct)
    {
        if (!await Can(org, "crm.convert", ct)) return StatusCode(403);
        if ((!input.ContractId.HasValue && !Text(input.ContractNumber)) || !input.Confirmed) return BadRequest();
        await Lock(org, id, ct);
        var existing = await db.Set<OpportunityConversion>().AsNoTracking().SingleOrDefaultAsync(x => x.OrganizationId == org && x.OpportunityId == id, ct);
        if (existing is not null) return Ok(existing);
        var op = await db.Set<Opportunity>().AsNoTracking().SingleOrDefaultAsync(x => x.OrganizationId == org && x.Id == id, ct);
        if (op is null || !op.ClosedAt.HasValue || !await db.Set<PipelineStage>().AnyAsync(x => x.OrganizationId == org
            && x.Id == op.PipelineStageId && x.ClosingState == "won", ct)) return Conflict();
        var prospect = await db.Set<ProspectCompany>().AsNoTracking().SingleAsync(x => x.OrganizationId == org && x.Id == op.ProspectCompanyId, ct);
        ClientAccount account;
        if (input.ClientAccountId.HasValue)
        {
            account = (await db.Set<ClientAccount>().AsNoTracking().SingleOrDefaultAsync(x => x.OrganizationId == org
                && x.Id == input.ClientAccountId && x.TenantId == null, ct))!;
            if (account is null) return NotFound();
        }
        else { account = new ClientAccount { OrganizationId = org, Name = prospect.Name, Status = "onboarding" }; db.Add(account); }
        Contract contract;
        if (input.ContractId.HasValue)
        {
            contract = (await db.Set<Contract>().AsNoTracking().SingleOrDefaultAsync(x => x.OrganizationId == org
                && x.Id == input.ContractId && x.ClientAccountId == account.Id, ct))!;
            if (contract is null) return NotFound();
        }
        else { contract = new Contract { OrganizationId = org, ClientAccountId = account.Id, Number = input.ContractNumber!.Trim(), Status = "draft" }; db.Add(contract); }
        ClientOnboarding onboarding;
        if (input.OnboardingId.HasValue)
        {
            onboarding = (await db.Set<ClientOnboarding>().AsNoTracking().SingleOrDefaultAsync(x => x.OrganizationId == org
                && x.Id == input.OnboardingId && x.ClientAccountId == account.Id && x.ContractId == contract.Id, ct))!;
            if (onboarding is null) return NotFound();
        }
        else { onboarding = new ClientOnboarding { OrganizationId = org, ClientAccountId = account.Id, ContractId = contract.Id,
            ResponsibleUserId = user.UserId, Status = "pending" }; db.Add(onboarding); }
        var conversion = new OpportunityConversion { OrganizationId = org, OpportunityId = id, ClientAccountId = account.Id,
            ContractId = contract.Id, OnboardingId = onboarding.Id, ActorUserId = user.UserId, IdempotencyKey = id.ToString() };
        db.Add(conversion);
        await db.SaveChangesAsync(ct);
        await Event(org, "opportunity.converted", id, new { accountId = account.Id, contractId = contract.Id, onboardingId = onboarding.Id }, ct);
        return Ok(conversion);
    }

    [HttpGet("report")]
    public async Task<IActionResult> Report(Guid org, DateTimeOffset start, DateTimeOffset end, Guid? owner, Guid? pipeline, CancellationToken ct)
    {
        if (!await Can(org, "crm.read", ct)) return StatusCode(403);
        if (end <= start) return BadRequest();
        var cohort = db.Set<Lead>().Where(x => x.OrganizationId == org && x.CreatedAt >= start && x.CreatedAt < end
            && (!owner.HasValue || x.OwnerUserId == owner));
        var leads = await cohort.CountAsync(ct);
        var wonStageIds = await db.Set<PipelineStage>().Where(x => x.OrganizationId == org && x.ClosingState == "won")
            .Select(x => x.Id).ToListAsync(ct);
        var convertedLeads = await cohort.CountAsync(l => db.Set<Opportunity>().Any(o => o.OrganizationId == org
            && o.LeadId == l.Id && o.ClosedAt != null && wonStageIds.Contains(o.PipelineStageId)), ct);
        var rows = await db.Set<Opportunity>().AsNoTracking().Where(x => x.OrganizationId == org && x.CreatedAt >= start && x.CreatedAt < end
            && (!owner.HasValue || x.OwnerUserId == owner) && (!pipeline.HasValue || x.PipelineId == pipeline))
            .Select(x => new { x.Currency, x.Amount, x.PipelineId, x.PipelineStageId, x.ClosedAt }).ToListAsync(ct);
        return Ok(new { leads = pipeline.HasValue ? (int?)null : leads, opportunities = rows.Count,
            leadToSale = pipeline.HasValue ? null : new { converted = convertedLeads, total = leads,
                rate = leads == 0 ? (decimal?)null : (decimal)convertedLeads / leads },
            won = rows.Count(x => x.ClosedAt.HasValue && wonStageIds.Contains(x.PipelineStageId)),
            groups = rows.GroupBy(x => new { x.Currency, x.PipelineId, x.PipelineStageId })
              .Select(g => new { g.Key.Currency, g.Key.PipelineId, g.Key.PipelineStageId, count = g.Count(), amount = g.Sum(x => x.Amount) }),
            basis = "Coorte de leads criados em [início, fim); conversão conta leads distintos com ganho registrado até a consulta. O filtro de funil desabilita a taxa de leads. Oportunidades por criação, etapa atual e moeda." });
    }

    [HttpGet("events")]
    public async Task<IActionResult> Events(Guid org, CancellationToken ct)
    {
        if (!await Can(org, "crm.read", ct)) return StatusCode(403);
        return Ok(await db.Database.SqlQuery<CrmEventView>($"""
          SELECT actor_id AS "ActorId", kind AS "Kind", resource_id AS "ResourceId", detail::text AS "Detail", created_at AS "CreatedAt"
          FROM hub_management.crm_events WHERE organization_id = {org} ORDER BY created_at DESC LIMIT 200
          """).ToListAsync(ct));
    }
}

public sealed record LeadInput(string Company, string Source, Guid? ProspectId, string? ContactName, string? Email);
public sealed record CapabilityInput(Guid RoleId, Guid CapabilityId, bool Enabled);
public sealed record StageInput(string Name, string ClosingState);
public sealed record PipelineInput(string Name, StageInput[] Stages);
public sealed record StageOrder(Guid[] StageIds);
public sealed record RetireStage(Guid? ReplacementId, bool Confirmed, string? Reason);
public sealed record OpportunityInput(string Title, Guid LeadId, Guid PipelineId, Guid StageId, decimal? Amount, string? Currency, DateOnly? ExpectedCloseOn);
public sealed record StageMove(Guid StageId, Guid ExpectedStageId, string? Reason);
public sealed record OpportunityDetails(decimal? Amount, string? Currency, DateOnly? ExpectedCloseOn, Guid ExpectedStageId);
public sealed record ProposalInput(Guid? ProposalId, string Title, decimal? Amount, string? Currency, string? Terms, Guid? DocumentId = null);
public sealed record CrmFileInput(string FileName, string Content);
public sealed record ActivityInput(Guid? LeadId, Guid? OpportunityId, string Kind, string Subject, string? Notes, DateTimeOffset? DueAt);
public sealed record ConversionInput(string? ContractNumber, bool Confirmed, Guid? ClientAccountId = null, Guid? ContractId = null, Guid? OnboardingId = null);
public sealed record LinkInvitationInput(DateTimeOffset ExpiresAt, Guid TenantId);
public sealed record CrmEventView(Guid ActorId, string Kind, Guid ResourceId, string Detail, DateTimeOffset CreatedAt);
