using System.Text.Json;
using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/tenants/{tenantId:guid}/diagnostics/{diagnosticId:guid}/execution")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class DiagnosticExecutionController(AppDbContext db, AccessService access, ICurrentUserContext user, AuditService audit) : ControllerBase
{
    private async Task<Diagnostic?> Visible(Guid tenantId, Guid id, Membership member, CancellationToken ct)
    {
        var global = member.Role is MembershipRole.Owner or MembershipRole.Administrator or MembershipRole.Manager;
        var units = member.UnitScopes.Select(x => x.UnitId).ToArray();
        return await db.Set<Diagnostic>().AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id &&
            (global || (x.UnitId.HasValue && units.Contains(x.UnitId.Value))), ct);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ExecutedAction>>> List(Guid tenantId, Guid diagnosticId, CancellationToken ct)
    {
        var member = await access.RequireMembershipAsync(tenantId, user.UserId, ct);
        if (await Visible(tenantId, diagnosticId, member, ct) is null) return NotFound();
        var plans = await db.Set<ActionPlan>().Where(x => x.TenantId == tenantId && x.DiagnosticId == diagnosticId)
            .Select(x => x.Id).ToListAsync(ct);
        var items = await db.Set<ActionItem>().AsNoTracking().Where(x => x.TenantId == tenantId && plans.Contains(x.ActionPlanId)).ToListAsync(ct);
        var ids = items.Select(x => x.Id).ToArray();
        var reviews=await db.Database.SqlQuery<XpState>($"""
          SELECT action_id AS "ActionId",kind AS "Kind" FROM hub_client.xp_verifications WHERE tenant_id={tenantId}
          """).ToListAsync(ct);
        var evidence = await db.Set<ActionEvidence>().AsNoTracking().Where(x => x.TenantId == tenantId && ids.Contains(x.ActionItemId))
            .OrderByDescending(x => x.CreatedAt).Select(x => new ExecutionEvidence(x.Id, x.ActionItemId, x.Description, x.SubmittedByUserId, x.CreatedAt)).ToListAsync(ct);
        var now = DateTimeOffset.UtcNow;
        return items.Select(x => Describe(x, member, evidence, now) with {
          XpState=reviews.Where(r=>r.ActionId==x.Id).OrderByDescending(r=>r.Kind=="reversed").Select(r=>r.Kind).FirstOrDefault()
        }).ToList();
    }

    private ExecutedAction Describe(ActionItem item, Membership member, IReadOnlyList<ExecutionEvidence> evidence, DateTimeOffset? now = null) =>
        new(item.Id, item.ActionPlanId, item.Title, item.Status, item.CompletedAt,
            item.Status != "draft" && (AccessPolicy.CanManageTenant(member) || item.AssigneeUserId == user.UserId),
            evidence.Where(x => x.ActionItemId == item.Id).ToList(), item.AssigneeUserId, item.DueAt,
            ActionScheduleRules.Evaluate(item.Status, item.DueAt, now ?? DateTimeOffset.UtcNow), ActionScheduleRules.Version);

    [HttpPost("{itemId:guid}")]
    public async Task<ActionResult<ExecutedAction>> Update(Guid tenantId, Guid diagnosticId, Guid itemId, UpdateExecution request, CancellationToken ct)
    {
        var member = await access.RequireMembershipAsync(tenantId, user.UserId, ct);
        if (await Visible(tenantId, diagnosticId, member, ct) is null) return NotFound();
        if (request.Status is not ("active" or "in_progress" or "completed") || (request.Evidence?.Length ?? 0) > 2000)
            return ValidationProblem("Informe um estado válido e evidência de até 2.000 caracteres.");
        var key = $"action-execution:{tenantId}:{itemId}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key}, 0))", ct);
        var item = await db.Set<ActionItem>().AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == tenantId && x.Id == itemId &&
            db.Set<ActionPlan>().Any(p => p.TenantId == tenantId && p.Id == x.ActionPlanId && p.DiagnosticId == diagnosticId && p.Status == "active"), ct);
        if (item is null) return NotFound();
        if (!AccessPolicy.CanManageTenant(member) && item.AssigneeUserId != user.UserId) return StatusCode(403);
        if (item.Status != request.ExpectedStatus || item.Status == "draft" ||
            (item.Status == "completed" && request.Status != "completed") ||
            (item.Status == "in_progress" && request.Status == "active"))
            return Conflict(new { message = "O estado da ação mudou ou a transição não está disponível." });
        var description = string.IsNullOrWhiteSpace(request.Evidence) ? null : request.Evidence.Trim();
        if (request.Status == "completed" && description is null &&
            !await db.Set<ActionEvidence>().AnyAsync(x => x.TenantId == tenantId && x.ActionItemId == itemId, ct))
            return ValidationProblem("Registre uma evidência para concluir a ação.");
        if (request.Status == item.Status && description is null) return ValidationProblem("Informe uma alteração ou evidência.");
        var completedAt = item.CompletedAt ?? (request.Status == "completed" ? DateTimeOffset.UtcNow : (DateTimeOffset?)null);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE hub_client.action_items SET "Status" = {request.Status}, "CompletedAt" = {completedAt}
            WHERE "TenantId" = {tenantId} AND "Id" = {itemId}
            """, ct);
        if (description is not null)
            db.Add(new ActionEvidence { TenantId = tenantId, ActionItemId = itemId, Description = description, SubmittedByUserId = user.UserId });
        db.Add(new ActionChange { TenantId = tenantId, ActionItemId = itemId, ActorUserId = user.UserId,
            ChangeType = "execution_updated", Changes = JsonSerializer.Serialize(new { previous = item.Status, current = request.Status, evidenceAdded = description is not null }) });
        await db.SaveChangesAsync(ct);
        if (item.AssigneeUserId is Guid recipient)
            await ActionNotifications.Enqueue(db, tenantId, recipient, diagnosticId, itemId, ct);
        await audit.RecordAsync(tenantId, user.UserId, "action.execution_updated", "action_item", itemId.ToString(),
            new AuditRequestContext(null, null, HttpContext.TraceIdentifier), request.Status, ct);
        var updated = await db.Set<ActionItem>().AsNoTracking().SingleAsync(x => x.TenantId == tenantId && x.Id == itemId, ct);
        var evidence = await db.Set<ActionEvidence>().AsNoTracking().Where(x => x.TenantId == tenantId && x.ActionItemId == itemId)
            .OrderByDescending(x => x.CreatedAt).Select(x => new ExecutionEvidence(x.Id, x.ActionItemId, x.Description, x.SubmittedByUserId, x.CreatedAt)).ToListAsync(ct);
        return Describe(updated, member, evidence);
    }

    [HttpPost("{itemId:guid}/xp-review")]
    public async Task<IActionResult> ReviewXp(Guid tenantId,Guid diagnosticId,Guid itemId,XpReview input,CancellationToken ct)
    {
        try { await access.RequireTenantManagerAsync(tenantId,user.UserId,ct); }
        catch(UnauthorizedAccessException) { return StatusCode(403); }
        if(input.Kind is not ("approved" or "reversed") || string.IsNullOrWhiteSpace(input.Reason) || input.Reason.Length>2000) return BadRequest();
        var key=$"action-execution:{tenantId}:{itemId}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key},0))",ct);
        var item=await db.Set<ActionItem>().AsNoTracking().SingleOrDefaultAsync(x=>x.TenantId==tenantId && x.Id==itemId &&
          db.Set<ActionPlan>().Any(p=>p.TenantId==tenantId && p.Id==x.ActionPlanId && p.DiagnosticId==diagnosticId),ct);
        if(item is null) return NotFound();
        if(!await EngagementService.FeatureAllowed(db,tenantId,"gamification",ct) || item.Status!="completed" || !item.AssigneeUserId.HasValue ||
          !await db.Set<ActionEvidence>().AnyAsync(e=>e.TenantId==tenantId && e.ActionItemId==itemId,ct)) return Conflict();
        var kinds=await db.Database.SqlQuery<string>($"""
          SELECT kind AS "Value" FROM hub_client.xp_verifications WHERE tenant_id={tenantId} AND action_id={itemId}
          """).ToListAsync(ct);
        if(kinds.Contains(input.Kind)) return NoContent();
        XpEvent? entry;
        if(input.Kind=="approved")
        {
            if(kinds.Count>0) return Conflict();
            await EngagementService.Award(db,tenantId,item,ct);
            entry=await db.Set<XpEvent>().AsNoTracking().SingleOrDefaultAsync(x=>x.TenantId==tenantId &&
              x.IdempotencyKey=="action_completed:"+itemId,ct);
            if(entry is null) return Conflict("Nenhuma regra de XP publicada.");
        }
        else
        {
            if(!kinds.Contains("approved")) return Conflict();
            entry=await db.Set<XpEvent>().AsNoTracking().SingleOrDefaultAsync(x=>x.TenantId==tenantId &&
              x.IdempotencyKey=="action_completed:"+itemId,ct);
            if(entry is null) return Conflict();
            entry=new XpEvent { TenantId=tenantId,XpRuleVersionId=entry.XpRuleVersionId,MissionAssignmentId=entry.MissionAssignmentId,
              UserId=entry.UserId,Points=-entry.Points,IdempotencyKey="action_reversed:"+itemId };
            db.Add(entry); await db.SaveChangesAsync(ct);
        }
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_client.xp_verifications(id,tenant_id,action_id,event_id,kind,actor_id,reason)
          VALUES ({Guid.NewGuid()},{tenantId},{itemId},{entry.Id},{input.Kind},{user.UserId},{input.Reason.Trim()})
          """,ct);
        await audit.RecordAsync(tenantId,user.UserId,"xp."+input.Kind,"action_item",itemId.ToString(),
          new AuditRequestContext(null,null,HttpContext.TraceIdentifier),null,ct);
        return NoContent();
    }
}
public sealed record XpReview(string Kind,string Reason);
public sealed record XpState(Guid ActionId,string Kind);

public sealed record UpdateExecution(string Status, string ExpectedStatus, string? Evidence);
public sealed record ExecutionEvidence(Guid Id, Guid ActionItemId, string Description, Guid SubmittedBy, DateTimeOffset CreatedAt);
public sealed record ExecutedAction(Guid Id, Guid PlanId, string Title, string Status, DateTimeOffset? CompletedAt,
    bool CanExecute, IReadOnlyList<ExecutionEvidence> Evidence, Guid? AssigneeId, DateTimeOffset? DueAt,
    string ScheduleState, string ScheduleRuleVersion, string? XpState = null);
