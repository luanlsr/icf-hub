using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/tenants/{tenantId:guid}/diagnostics/{diagnosticId:guid}/guidance")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class DiagnosticGuidanceController(AppDbContext db, AccessService access, ICurrentUserContext user, AuditService audit) : ControllerBase
{
    private async Task<Diagnostic?> Visible(Guid tenantId, Guid id, CancellationToken ct)
    {
        var membership = await access.RequireMembershipAsync(tenantId, user.UserId, ct);
        var global = membership.Role is MembershipRole.Owner or MembershipRole.Administrator or MembershipRole.Manager;
        var units = membership.UnitScopes.Select(x => x.UnitId).ToArray();
        return await db.Set<Diagnostic>().AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id &&
            (global || (x.UnitId.HasValue && units.Contains(x.UnitId.Value))), ct);
    }

    private async Task<GuidanceSelection?> Selection(Guid tenantId, Guid id, CancellationToken ct) =>
        (await db.Database.SqlQuery<GuidanceSelection>($"""
            SELECT version AS "Version", run_id AS "RunId", dimension_id AS "DimensionId", reason AS "Reason"
            FROM hub_client.diagnostic_priorities WHERE tenant_id = {tenantId} AND diagnostic_id = {id}
            ORDER BY version DESC LIMIT 1
            """).ToListAsync(ct)).FirstOrDefault();

    private Task<List<GuidanceFollowup>> Followups(Guid tenantId, Guid id, int version, CancellationToken ct) =>
        db.Database.SqlQuery<GuidanceFollowup>($"""
            SELECT kind AS "Kind", support_id AS "SupportId", plan_id AS "PlanId"
            FROM hub_client.diagnostic_guidance_followups
            WHERE tenant_id = {tenantId} AND diagnostic_id = {id} AND priority_version = {version}
            """).ToListAsync(ct);

    [HttpGet]
    public async Task<ActionResult<DiagnosticGuidance>> Get(Guid tenantId, Guid diagnosticId, CancellationToken ct)
    {
        var diagnostic = await Visible(tenantId, diagnosticId, ct);
        if (diagnostic is null) return NotFound();
        var selected = await Selection(tenantId, diagnosticId, ct);
        if (selected is null) return new DiagnosticGuidance(null, null, null, [], []);
        var name = await db.Set<Dimension>().Where(x => x.Id == selected.DimensionId).Select(x => x.Name).SingleAsync(ct);
        var recommendations = new[] {
            $"Definir o resultado desejado para {name} e registrar um plano de ação.",
            "Reunir evidências adicionais para acompanhar a prioridade selecionada."
        };
        return new DiagnosticGuidance(selected.Version, name, selected.Reason, recommendations,
            await Followups(tenantId, diagnosticId, selected.Version, ct));
    }

    [HttpPost("{kind}")]
    public async Task<ActionResult<GuidanceFollowup>> Create(Guid tenantId, Guid diagnosticId, string kind, CreateGuidanceFollowup request, CancellationToken ct)
    {
        try { await access.RequireTenantManagerAsync(tenantId, user.UserId, ct); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        var diagnostic = await Visible(tenantId, diagnosticId, ct);
        if (diagnostic is null) return NotFound();
        if (kind is not ("support" or "plan")) return NotFound();
        if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length > 160 ||
            string.IsNullOrWhiteSpace(request.Details) || request.Details.Trim().Length > 2000)
            return ValidationProblem("Informe título e contexto válidos.");
        var key = $"diagnostic-priority:{tenantId}:{diagnosticId}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key}, 0))", ct);
        var selected = await Selection(tenantId, diagnosticId, ct);
        if (selected is null || selected.Version != request.PriorityVersion)
            return Conflict(new { message = "A prioridade mudou. Atualize antes de continuar." });
        var existing = (await Followups(tenantId, diagnosticId, selected.Version, ct)).SingleOrDefault(x => x.Kind == kind);
        if (existing is not null) return existing;
        if (kind == "support" && !await EngagementService.CanCreate(db, tenantId, "consultative_support", ct))
            return StatusCode(403, new { message = "Recurso indisponível ou limite do plano atingido." });
        Guid? supportId = null;
        Guid? planId = null;
        if (kind == "support")
        {
            var support = new SupportRequest { TenantId = tenantId, DiagnosticId = diagnosticId, UnitId = diagnostic.UnitId,
                RequestedByUserId = user.UserId, Title = request.Title.Trim(), Context = request.Details.Trim(), Status = "requested" };
            db.Add(support);
            supportId = support.Id;
            await db.SaveChangesAsync(ct);
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO hub_management.support_events (id, tenant_id, request_id, actor_id, previous_status, status)
                VALUES ({Guid.NewGuid()}, {tenantId}, {support.Id}, {user.UserId}, 'none', 'requested')
                """, ct);
        }
        else
        {
            var plan = new ActionPlan { TenantId = tenantId, DiagnosticId = diagnosticId, UnitId = diagnostic.UnitId,
                OwnerUserId = user.UserId, Title = request.Title.Trim(), Status = "draft" };
            db.Add(plan);
            planId = plan.Id;
            db.Add(new ActionItem { TenantId = tenantId, ActionPlanId = plan.Id, DimensionId = selected.DimensionId,
                Title = request.Title.Trim(), Description = request.Details.Trim(), Status = "draft", AssigneeUserId = user.UserId });
        }
        await db.SaveChangesAsync(ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO hub_client.diagnostic_guidance_followups
              (tenant_id, diagnostic_id, priority_version, kind, support_id, plan_id, actor_id)
            VALUES ({tenantId}, {diagnosticId}, {selected.Version}, {kind}, {supportId}, {planId}, {user.UserId})
            """, ct);
        await audit.RecordAsync(tenantId, user.UserId, "diagnostic.guidance_followup_created", kind,
            (supportId ?? planId)!.Value.ToString(), new AuditRequestContext(null, null, HttpContext.TraceIdentifier),
            $"priority:{selected.Version}", ct);
        return new GuidanceFollowup(kind, supportId, planId);
    }
}

public sealed record GuidanceSelection(int Version, Guid RunId, Guid DimensionId, string Reason);
public sealed record GuidanceFollowup(string Kind, Guid? SupportId, Guid? PlanId);
public sealed record DiagnosticGuidance(int? PriorityVersion, string? DimensionName, string? Reason,
    IReadOnlyList<string> Recommendations, IReadOnlyList<GuidanceFollowup> Followups);
public sealed record CreateGuidanceFollowup(int PriorityVersion, string Title, string Details);
