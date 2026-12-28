using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController, Authorize]
[Route("api/v1")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ConsultativeController(AppDbContext db, ICurrentUserContext user, AccessService access, AuditService audit) : ControllerBase
{
    private Task<ClientAccount?> Account(Guid tenant, CancellationToken ct) =>
        PortfolioScope.Resolve(db, tenant, ct);

    [HttpGet("tenants/{tenantId:guid}/management/diagnostics/{diagnosticId:guid}/context"), ManagementAccess]
    public async Task<ActionResult<ConsultativeContext>> Context(Guid tenantId, Guid diagnosticId, CancellationToken ct)
    {
        if (await Account(tenantId, ct) is null) return StatusCode(403);
        var diagnostic = await db.Set<Diagnostic>().AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == tenantId && x.Id == diagnosticId, ct);
        if (diagnostic is null) return NotFound();
        var detail = await new DiagnosticsController(db, access, user, audit).Detail(diagnostic, ct);
        var plans = await db.Set<ActionPlan>().Where(x => x.TenantId == tenantId && x.DiagnosticId == diagnosticId)
            .Select(x => new ConsultativePlan(x.Id, x.Title)).ToListAsync(ct);
        return new ConsultativeContext(detail, plans);
    }

    private Task<List<ConsultativeNote>> Notes(Guid tenant, Guid diagnostic, CancellationToken ct) =>
        db.Database.SqlQuery<ConsultativeNote>($"""
            SELECT id AS "Id", diagnostic_id AS "DiagnosticId", plan_id AS "PlanId", kind AS "Kind",
              body AS "Body", author_id AS "AuthorId", created_at AS "CreatedAt"
            FROM hub_management.consultative_notes WHERE tenant_id = {tenant} AND diagnostic_id = {diagnostic}
            ORDER BY created_at DESC
            """).ToListAsync(ct);

    [HttpGet("tenants/{tenantId:guid}/management/diagnostics/{diagnosticId:guid}/notes"), ManagementAccess]
    public async Task<ActionResult<List<ConsultativeNote>>> List(Guid tenantId, Guid diagnosticId, CancellationToken ct)
    {
        if (await Account(tenantId, ct) is null) return StatusCode(403);
        if (!await db.Set<Diagnostic>().AnyAsync(x => x.TenantId == tenantId && x.Id == diagnosticId, ct)) return NotFound();
        return await Notes(tenantId, diagnosticId, ct);
    }

    [HttpPost("tenants/{tenantId:guid}/management/diagnostics/{diagnosticId:guid}/notes"), ManagementAccess]
    public async Task<IActionResult> Create(Guid tenantId, Guid diagnosticId, CreateConsultativeNote input, CancellationToken ct)
    {
        var account = await Account(tenantId, ct);
        if (account is null) return StatusCode(403);
        if (input.Kind is not ("review" or "comment") || string.IsNullOrWhiteSpace(input.Body) || input.Body.Trim().Length > 2000)
            return ValidationProblem("Informe tipo e conteúdo de até 2.000 caracteres.");
        if (!await db.Set<Diagnostic>().AnyAsync(x => x.TenantId == tenantId && x.Id == diagnosticId, ct)) return NotFound();
        if (input.PlanId.HasValue && !await db.Set<ActionPlan>().AnyAsync(x => x.TenantId == tenantId && x.Id == input.PlanId && x.DiagnosticId == diagnosticId, ct))
            return ValidationProblem("Plano fora do diagnóstico.");
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO hub_management.consultative_notes
              (id, organization_id, account_id, tenant_id, diagnostic_id, plan_id, kind, body, author_id)
            VALUES ({Guid.NewGuid()}, {account.OrganizationId}, {account.Id}, {tenantId}, {diagnosticId},
              {input.PlanId}, {input.Kind}, {input.Body.Trim()}, {user.UserId})
            """, ct);
        await audit.RecordAsync(tenantId, user.UserId, "consultative.note_created", "diagnostic", diagnosticId.ToString(),
            new AuditRequestContext(null, null, HttpContext.TraceIdentifier), input.Kind, ct);
        return NoContent();
    }

    [HttpGet("tenants/{tenantId:guid}/diagnostics/{diagnosticId:guid}/consultative-notes")]
    public async Task<ActionResult<List<ConsultativeNote>>> ClientNotes(Guid tenantId, Guid diagnosticId, CancellationToken ct)
    {
        var member = await access.RequireMembershipAsync(tenantId, user.UserId, ct);
        var global = member.Role is MembershipRole.Owner or MembershipRole.Administrator or MembershipRole.Manager;
        var units = member.UnitScopes.Select(x => x.UnitId).ToArray();
        if (!await db.Set<Diagnostic>().AnyAsync(x => x.TenantId == tenantId && x.Id == diagnosticId &&
            (global || (x.UnitId.HasValue && units.Contains(x.UnitId.Value))), ct)) return NotFound();
        return await Notes(tenantId, diagnosticId, ct);
    }

    [HttpGet("tenants/{tenantId:guid}/diagnostics/{diagnosticId:guid}/support-status")]
    public async Task<ActionResult<List<ManagedSupport>>> ClientSupport(Guid tenantId, Guid diagnosticId, CancellationToken ct)
    {
        var member = await access.RequireMembershipAsync(tenantId, user.UserId, ct);
        var global = member.Role is MembershipRole.Owner or MembershipRole.Administrator or MembershipRole.Manager;
        var units = member.UnitScopes.Select(x => x.UnitId).ToArray();
        if (!await db.Set<Diagnostic>().AnyAsync(x => x.TenantId == tenantId && x.Id == diagnosticId &&
            (global || (x.UnitId.HasValue && units.Contains(x.UnitId.Value))), ct)) return NotFound();
        return await SupportList(tenantId, diagnosticId, ct);
    }

    [HttpGet("tenants/{tenantId:guid}/management/support"), ManagementAccess]
    public async Task<ActionResult<List<ManagedSupport>>> Support(Guid tenantId, CancellationToken ct)
    {
        if (await Account(tenantId, ct) is null) return StatusCode(403);
        return await SupportList(tenantId, null, ct);
    }

    private Task<List<ManagedSupport>> SupportList(Guid tenant, Guid? diagnostic, CancellationToken ct) =>
        db.Database.SqlQuery<ManagedSupport>($"""
            SELECT s."Id", s."DiagnosticId", s."Title", s."Context", s."Status", s."CreatedAt",
              f.priority_version AS "PriorityVersion"
            FROM hub_client.support_requests s LEFT JOIN hub_client.diagnostic_guidance_followups f
              ON f.tenant_id = s."TenantId" AND f.support_id = s."Id"
            WHERE s."TenantId" = {tenant} AND (CAST({diagnostic} AS uuid) IS NULL OR s."DiagnosticId" = {diagnostic})
            ORDER BY s."CreatedAt" DESC
            """).ToListAsync(ct);

    [HttpPost("tenants/{tenantId:guid}/management/support/{id:guid}"), ManagementAccess]
    public async Task<IActionResult> UpdateSupport(Guid tenantId, Guid id, ChangeSupport input, CancellationToken ct)
    {
        if (await Account(tenantId, ct) is null) return StatusCode(403);
        var key = $"support-state:{tenantId}:{id}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key}, 0))", ct);
        var item = await db.Set<SupportRequest>().AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, ct);
        if (item is null) return NotFound();
        if (item.Status != input.ExpectedStatus || !(item.Status == "requested" && input.Status == "in_review" ||
            item.Status == "in_review" && input.Status == "resolved"))
            return Conflict(new { message = "Transição indisponível. Atualize a consulta." });
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE hub_client.support_requests SET "Status" = {input.Status} WHERE "TenantId" = {tenantId} AND "Id" = {id}
            """, ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO hub_management.support_events (id, tenant_id, request_id, actor_id, previous_status, status)
            VALUES ({Guid.NewGuid()}, {tenantId}, {id}, {user.UserId}, {item.Status}, {input.Status})
            """, ct);
        await audit.RecordAsync(tenantId, user.UserId, "support.status_changed", "support_request", id.ToString(),
            new AuditRequestContext(null, null, HttpContext.TraceIdentifier), input.Status, ct);
        return NoContent();
    }

    [HttpGet("tenants/{tenantId:guid}/management/support/{id:guid}/history"), ManagementAccess]
    public async Task<ActionResult<List<SupportEvent>>> SupportHistory(Guid tenantId, Guid id, CancellationToken ct)
    {
        if (await Account(tenantId, ct) is null) return StatusCode(403);
        return await db.Database.SqlQuery<SupportEvent>($"""
            SELECT actor_id AS "ActorId", previous_status AS "PreviousStatus", status AS "Status", created_at AS "CreatedAt"
            FROM hub_management.support_events WHERE tenant_id = {tenantId} AND request_id = {id} ORDER BY created_at
            """).ToListAsync(ct);
    }

    [HttpGet("tenants/{tenantId:guid}/management/capacity"), ManagementAccess]
    public async Task<ActionResult<List<ConsultantCapacity>>> Capacity(Guid tenantId, CancellationToken ct)
    {
        var account = await Account(tenantId, ct);
        if (account is null) return StatusCode(403);
        var org = account.OrganizationId;
        var consultants = await db.Set<Consultant>().Where(x => x.OrganizationId == org).ToListAsync(ct);
        var assignments = await db.Set<ConsultantAssignment>().Where(x => x.OrganizationId == org && x.StartsAt <= DateTimeOffset.UtcNow &&
            (x.EndsAt == null || x.EndsAt > DateTimeOffset.UtcNow)).ToListAsync(ct);
        var declarations = await db.Set<CapacityDeclaration>().Where(x => x.OrganizationId == org && x.EffectiveFrom <= DateOnly.FromDateTime(DateTime.UtcNow))
            .OrderByDescending(x => x.EffectiveFrom).ThenByDescending(x => x.CreatedAt).ToListAsync(ct);
        return consultants.Select(c => new ConsultantCapacity(c.Id, c.DisplayName, assignments.Count(a => a.ConsultantId == c.Id),
            declarations.FirstOrDefault(d => d.ConsultantId == c.Id)?.ClientLimit)).ToList();
    }
}

public sealed record ConsultativeNote(Guid Id, Guid DiagnosticId, Guid? PlanId, string Kind, string Body, Guid AuthorId, DateTimeOffset CreatedAt);
public sealed record CreateConsultativeNote(string Kind, string Body, Guid? PlanId);
public sealed record ManagedSupport(Guid Id, Guid? DiagnosticId, string Title, string? Context, string Status, DateTimeOffset CreatedAt, int? PriorityVersion);
public sealed record ChangeSupport(string Status, string ExpectedStatus);
public sealed record SupportEvent(Guid ActorId, string PreviousStatus, string Status, DateTimeOffset CreatedAt);
public sealed record ConsultantCapacity(Guid ConsultantId, string Name, int AssignedClients, int? DeclaredLimit);
public sealed record ConsultativePlan(Guid Id, string Title);
public sealed record ConsultativeContext(DiagnosticDetail Diagnostic, IReadOnlyList<ConsultativePlan> Plans);
