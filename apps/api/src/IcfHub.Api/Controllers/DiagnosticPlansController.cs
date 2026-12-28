using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/tenants/{tenantId:guid}/diagnostics/{diagnosticId:guid}/plans")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class DiagnosticPlansController(AppDbContext db, AccessService access, ICurrentUserContext user, AuditService audit) : ControllerBase
{
    private async Task<Diagnostic?> Visible(Guid tenantId, Guid id, CancellationToken ct)
    {
        var membership = await access.RequireMembershipAsync(tenantId, user.UserId, ct);
        var global = membership.Role is MembershipRole.Owner or MembershipRole.Administrator or MembershipRole.Manager;
        var units = membership.UnitScopes.Select(x => x.UnitId).ToArray();
        return await db.Set<Diagnostic>().AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id &&
            (global || (x.UnitId.HasValue && units.Contains(x.UnitId.Value))), ct);
    }

    private async Task<List<Membership>> Assignees(Guid tenantId, Guid? unitId, CancellationToken ct)
    {
        var members = await db.Memberships.AsNoTracking().Include(x => x.UnitScopes)
            .Where(x => x.TenantId == tenantId && x.Status == MembershipStatus.Active &&
                x.Role != MembershipRole.Viewer && x.Role != MembershipRole.Support).ToListAsync(ct);
        return members.Where(x => unitId.HasValue ? AccessPolicy.CanAccessUnit(x, unitId.Value) :
            x.Role is MembershipRole.Owner or MembershipRole.Administrator or MembershipRole.Manager).ToList();
    }

    [HttpGet("assignees")]
    public async Task<ActionResult<IReadOnlyList<PlanAssignee>>> ListAssignees(Guid tenantId, Guid diagnosticId, CancellationToken ct)
    {
        try { await access.RequireTenantManagerAsync(tenantId, user.UserId, ct); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        var diagnostic = await Visible(tenantId, diagnosticId, ct);
        if (diagnostic is null) return NotFound();
        var ids = (await Assignees(tenantId, diagnostic.UnitId, ct)).Select(x => x.UserId).ToArray();
        return await db.Users.AsNoTracking().Where(x => ids.Contains(x.Id))
            .Select(x => new PlanAssignee(x.Id, x.DisplayName)).ToListAsync(ct);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DiagnosticPlanDto>>> List(Guid tenantId, Guid diagnosticId, CancellationToken ct)
    {
        if (await Visible(tenantId, diagnosticId, ct) is null) return NotFound();
        return await Plans(tenantId, diagnosticId, ct);
    }

    private async Task<List<DiagnosticPlanDto>> Plans(Guid tenantId, Guid id, CancellationToken ct)
    {
        var plans = await db.Set<ActionPlan>().AsNoTracking().Where(x => x.TenantId == tenantId && x.DiagnosticId == id)
            .OrderByDescending(x => x.CreatedAt).ToListAsync(ct);
        var ids = plans.Select(x => x.Id).ToArray();
        var items = await db.Set<ActionItem>().AsNoTracking().Where(x => x.TenantId == tenantId && ids.Contains(x.ActionPlanId))
            .Select(x => new PlanItemDto(x.Id, x.ActionPlanId, x.Title, x.Description, x.DimensionId, x.AssigneeUserId, x.DueAt, x.Status, x.Priority))
            .ToListAsync(ct);
        return plans.Select(x => new DiagnosticPlanDto(x.Id, x.Title, x.GoalId, x.Status,
            items.Where(item => item.PlanId == x.Id).ToList())).ToList();
    }

    [HttpPost]
    public async Task<ActionResult<DiagnosticPlanDto>> Create(Guid tenantId, Guid diagnosticId, ConfigureDiagnosticPlan request, CancellationToken ct)
    {
        try { await access.RequireTenantManagerAsync(tenantId, user.UserId, ct); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        var diagnostic = await Visible(tenantId, diagnosticId, ct);
        if (diagnostic is null) return NotFound();
        if (!await EngagementService.CanCreate(db, tenantId, "action_plans", ct))
            return StatusCode(403, new { message = "Recurso indisponível ou limite do plano atingido." });
        if (diagnostic.Status != "completed") return Conflict(new { message = "Conclua o diagnóstico." });
        if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length > 160 ||
            request.Items is null || request.Items.Count is < 1 or > 30 ||
            request.Items.Any(x => string.IsNullOrWhiteSpace(x.Title) || x.Title.Trim().Length > 160 ||
                (x.Description?.Length ?? 0) > 2000 || (x.Priority?.Length ?? 0) > 80 || x.DueAt == default || x.AssigneeId == Guid.Empty))
            return ValidationProblem("Informe título e ações com responsável e prazo válidos.");
        var key = $"diagnostic-plan:{tenantId}:{diagnosticId}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key}, 0))", ct);
        var template = await db.Set<DiagnosticTemplate>().AsNoTracking().SingleAsync(x => x.Id == diagnostic.DiagnosticTemplateId, ct);
        var dimensions = await db.Set<MethodologyDimension>().Where(x => x.MethodologyVersionId == template.MethodologyVersionId)
            .Select(x => x.DimensionId).ToListAsync(ct);
        if (request.Items.Any(x => !dimensions.Contains(x.DimensionId)))
            return ValidationProblem("Uma dimensão não pertence ao diagnóstico.");
        var allowed = (await Assignees(tenantId, diagnostic.UnitId, ct)).Select(x => x.UserId).ToHashSet();
        if (request.Items.Any(x => !allowed.Contains(x.AssigneeId)))
            return ValidationProblem("Um responsável não possui associação ativa e acesso ao escopo.");
        if (request.GoalId.HasValue && !await db.Set<Goal>().AnyAsync(x => x.TenantId == tenantId &&
            x.Id == request.GoalId && x.DiagnosticId == diagnosticId, ct))
            return ValidationProblem("A meta não pertence ao diagnóstico.");
        if (request.PriorityVersion.HasValue && !await db.Database.SqlQuery<int>($"""
            SELECT version AS "Value" FROM hub_client.diagnostic_priorities
            WHERE tenant_id = {tenantId} AND diagnostic_id = {diagnosticId} AND version = {request.PriorityVersion.Value}
            """).AnyAsync(ct))
            return ValidationProblem("A prioridade não pertence ao diagnóstico.");
        Guid planId;
        Guid? existingItemId = null;
        if (request.DraftId.HasValue)
        {
            var draft = (await Plans(tenantId, diagnosticId, ct)).SingleOrDefault(x => x.Id == request.DraftId);
            if (draft is null) return NotFound();
            if (draft.Status != "draft" || draft.Items.Count > 1 || await db.Set<ActionPlan>().AnyAsync(x =>
                x.TenantId == tenantId && x.Id == draft.Id && x.UnitId != diagnostic.UnitId, ct))
                return Conflict(new { message = "O rascunho não pode ser configurado." });
            planId = draft.Id;
            existingItemId = draft.Items.FirstOrDefault()?.Id;
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE hub_client.action_plans SET "Title" = {request.Title.Trim()}, "GoalId" = {request.GoalId}, "Status" = 'active'
                WHERE "TenantId" = {tenantId} AND "Id" = {planId}
                """, ct);
        }
        else
        {
            var plan = new ActionPlan { TenantId = tenantId, UnitId = diagnostic.UnitId, DiagnosticId = diagnosticId,
                GoalId = request.GoalId, Title = request.Title.Trim(), Status = "active", OwnerUserId = user.UserId };
            db.Add(plan);
            planId = plan.Id;
            await db.SaveChangesAsync(ct);
        }
        for (var index = 0; index < request.Items.Count; index++)
        {
            var item = request.Items[index];
            var due = item.DueAt.ToUniversalTime();
            if (index == 0 && existingItemId.HasValue)
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    UPDATE hub_client.action_items SET "Title" = {item.Title.Trim()}, "Description" = {item.Description?.Trim()},
                      "DimensionId" = {item.DimensionId}, "AssigneeUserId" = {item.AssigneeId}, "DueAt" = {due},
                      "Priority" = {item.Priority?.Trim()}, "Status" = 'active'
                    WHERE "TenantId" = {tenantId} AND "Id" = {existingItemId.Value} AND "ActionPlanId" = {planId}
                    """, ct);
            else db.Add(new ActionItem { TenantId = tenantId, ActionPlanId = planId, Title = item.Title.Trim(),
                Description = item.Description?.Trim(), DimensionId = item.DimensionId, AssigneeUserId = item.AssigneeId,
                DueAt = due, Priority = item.Priority?.Trim(), Status = "active" });
        }
        await db.SaveChangesAsync(ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO hub_client.plan_execution_context (tenant_id, plan_id, diagnostic_id, priority_version, actor_id)
            VALUES ({tenantId}, {planId}, {diagnosticId}, {request.PriorityVersion}, {user.UserId})
            """, ct);
        await audit.RecordAsync(tenantId, user.UserId, "diagnostic.plan_activated", "action_plan", planId.ToString(),
            new AuditRequestContext(null, null, HttpContext.TraceIdentifier), diagnosticId.ToString(), ct);
        return (await Plans(tenantId, diagnosticId, ct)).Single(x => x.Id == planId);
    }
}

public sealed record PlanAssignee(Guid Id, string Name);
public sealed record PlanItemDto(Guid Id, Guid PlanId, string Title, string? Description, Guid? DimensionId,
    Guid? AssigneeId, DateTimeOffset? DueAt, string Status, string? Priority);
public sealed record DiagnosticPlanDto(Guid Id, string Title, Guid? GoalId, string Status, IReadOnlyList<PlanItemDto> Items);
public sealed record ConfigurePlanItem(string Title, string? Description, Guid DimensionId, Guid AssigneeId, DateTimeOffset DueAt, string? Priority = null);
public sealed record ConfigureDiagnosticPlan(string Title, Guid? GoalId, int? PriorityVersion, Guid? DraftId, List<ConfigurePlanItem> Items);
