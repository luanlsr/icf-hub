using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace IcfHub.Api.Controllers;

[ApiController, Authorize]
[Route("api/v1")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class PortfolioController(AppDbContext db, ICurrentUserContext user, AccessService access, AuditService audit) : ControllerBase
{
    private async Task<bool> Manager(Guid org, CancellationToken ct) =>
        (await db.Database.SqlQuery<bool>($"SELECT hub_management.portfolio_manager({org}) AS \"Value\"").ToListAsync(ct)).Single();

    private async Task<ClientAccount?> Account(Guid tenant, CancellationToken ct) =>
        await db.Set<ClientAccount>().AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == tenant && x.OrganizationId != Guid.Empty, ct);

    [HttpGet("management/portfolio")]
    public async Task<ActionResult<IReadOnlyList<PortfolioEntry>>> List(CancellationToken ct)
    {
        var accounts = await db.Set<ClientAccount>().AsNoTracking().Where(x => x.TenantId != null).OrderBy(x => x.Name).ToListAsync(ct);
        var ids = accounts.Select(x => x.Id).ToArray();
        var assignments = await db.Set<ConsultantAssignment>().AsNoTracking().Where(x => ids.Contains(x.ClientAccountId)
            && x.StartsAt <= DateTimeOffset.UtcNow && (x.EndsAt == null || x.EndsAt > DateTimeOffset.UtcNow)).ToListAsync(ct);
        var consultants = await db.Set<Consultant>().AsNoTracking().ToListAsync(ct);
        var health = await db.Set<PortfolioHealthRecord>().AsNoTracking().Where(x => ids.Contains(x.ClientAccountId))
            .OrderByDescending(x => x.AssessedOn).ThenByDescending(x => x.CreatedAt).ToListAsync(ct);
        return accounts.Select(x => new PortfolioEntry(x.TenantId!.Value, x.Name, x.Status,
            assignments.Where(a => a.OrganizationId == x.OrganizationId && a.ClientAccountId == x.Id)
                .Select(a => consultants.FirstOrDefault(c => c.OrganizationId == x.OrganizationId && c.Id == a.ConsultantId)?.DisplayName)
                .FirstOrDefault(), health.FirstOrDefault(h => h.OrganizationId == x.OrganizationId && h.ClientAccountId == x.Id)?.Assessment,
            health.FirstOrDefault(h => h.OrganizationId == x.OrganizationId && h.ClientAccountId == x.Id)?.AssessedOn,
            health.Count(h => h.OrganizationId == x.OrganizationId && h.ClientAccountId == x.Id),
            Evolution(health.Where(h => h.OrganizationId == x.OrganizationId && h.ClientAccountId == x.Id).Take(2).ToList()),
            assignments.FirstOrDefault(a => a.OrganizationId == x.OrganizationId && a.ClientAccountId == x.Id)?.ConsultantId)).ToList();
    }

    private static string Evolution(IReadOnlyList<PortfolioHealthRecord> assessments) =>
        assessments.Count < 2 ? "insufficient" : assessments[0].Assessment == assessments[1].Assessment ? "unchanged" : "changed";

    [HttpPost("tenants/{tenantId:guid}/ilimit-link")]
    public async Task<IActionResult> Link(Guid tenantId, CancellationToken ct)
    {
        try { await access.RequireTenantManagerAsync(tenantId, user.UserId, ct); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        var org = await db.ManagementOrganizations.SingleOrDefaultAsync(x => x.Slug == "ilimit", ct);
        if (org is null) return Conflict(new { message = "Organização iLimit ainda não provisionada." });
        var key = $"portfolio-link:{tenantId}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key}, 0))", ct);
        var existing = await Account(tenantId, ct);
        if (existing is not null) return existing.Status == "active" ? NoContent() :
            Conflict(new { message = "Vínculo revogado. A reativação exige revisão administrativa." });
        var tenant = await db.Tenants.SingleAsync(x => x.Id == tenantId, ct);
        db.Add(new ClientAccount { OrganizationId = org.Id, TenantId = tenantId, Name = tenant.Name, Status = "active" });
        await db.SaveChangesAsync(ct);
        await audit.RecordAsync(tenantId, user.UserId, "portfolio.linked", "tenant", tenantId.ToString(),
            new AuditRequestContext(null, null, HttpContext.TraceIdentifier), null, ct);
        return NoContent();
    }

    [HttpPost("tenants/{tenantId:guid}/ilimit-unlink")]
    public async Task<IActionResult> Unlink(Guid tenantId, CancellationToken ct)
    {
        try { await access.RequireTenantManagerAsync(tenantId, user.UserId, ct); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        var key = $"portfolio-link:{tenantId}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key}, 0))", ct);
        var account = await Account(tenantId, ct);
        if (account is null) return NotFound();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE hub_management.client_accounts SET "Status" = 'revoked'
            WHERE "OrganizationId" = {account.OrganizationId} AND "Id" = {account.Id}
            """, ct);
        await Record(account, "portfolio.revoked", ct);
        return NoContent();
    }

    [HttpPost("tenants/{tenantId:guid}/ilimit-link/confirm")]
    public async Task<IActionResult> ConfirmCommercialLink(Guid tenantId, CommercialLinkConfirmation input, CancellationToken ct)
    {
        try { await access.RequireTenantManagerAsync(tenantId, user.UserId, ct); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        if (!input.Confirmed || input.Token is not { Length: 64 } || !input.Token.All(Uri.IsHexDigit)) return BadRequest();
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(input.Token.ToLowerInvariant()))).ToLowerInvariant();
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT set_config('app.crm_link_hash',{hash},true)", ct);
        var tenantLock = $"portfolio-link:{tenantId}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({tenantLock},0))", ct);
        var intent = (await db.Database.SqlQuery<CommercialLinkIntent>($"""
          SELECT id AS "Id", organization_id AS "OrganizationId", account_id AS "AccountId", tenant_id AS "TenantId",
            consumed_at AS "ConsumedAt" FROM hub_management.crm_link_intents
          WHERE token_hash = {hash} AND intended_tenant_id = {tenantId} AND (consumed_at IS NOT NULL OR expires_at > now())
          """).ToListAsync(ct)).SingleOrDefault();
        if (intent is null) return NotFound();
        if (intent.ConsumedAt.HasValue) return intent.TenantId == tenantId ? NoContent() : Conflict();
        var accountLock = $"crm-account:{intent.OrganizationId}:{intent.AccountId}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({accountLock},0))", ct);
        if (await Account(tenantId, ct) is not null) return Conflict(new { message = "Empresa já vinculada. Requer reconciliação." });
        var updated = await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_management.client_accounts SET "TenantId" = {tenantId}, "Status" = 'active'
          WHERE "OrganizationId" = {intent.OrganizationId} AND "Id" = {intent.AccountId} AND "TenantId" IS NULL
          """, ct);
        if (updated != 1) return Conflict();
        var consumed = await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_management.crm_link_intents SET consumed_at = now(), tenant_id = {tenantId}
          WHERE id = {intent.Id} AND consumed_at IS NULL AND expires_at > now()
          """, ct);
        if (consumed != 1) return Conflict();
        await audit.RecordAsync(tenantId, user.UserId, "portfolio.commercial_link_consented", "client_account", intent.AccountId.ToString(),
            new AuditRequestContext(null, null, HttpContext.TraceIdentifier), null, ct);
        return NoContent();
    }

    [HttpGet("tenants/{tenantId:guid}/management/overview"), ManagementAccess]
    public async Task<ActionResult<PortfolioOverview>> Overview(Guid tenantId, CancellationToken ct)
    {
        var account = await PortfolioScope.Resolve(db, tenantId, ct);
        if (account is null) return StatusCode(403);
        var diagnostics = await db.Set<Diagnostic>().AsNoTracking().Where(x => x.TenantId == tenantId)
            .OrderByDescending(x => x.CreatedAt).Select(x => new PortfolioDiagnostic(x.Id, x.Status, x.CreatedAt)).ToListAsync(ct);
        var pending = await db.Set<SupportRequest>().CountAsync(x => x.TenantId == tenantId && x.Status != "resolved" && x.Status != "cancelled", ct);
        var actions = await db.Set<ActionItem>().Where(x => x.TenantId == tenantId && x.Status != "draft")
            .Select(x => new { x.Status, x.DueAt }).ToListAsync(ct);
        var overdue = actions.Count(x => ActionScheduleRules.Evaluate(x.Status, x.DueAt, DateTimeOffset.UtcNow) == "overdue");
        await Record(account, "portfolio.overview", ct);
        var deliveries = (await db.Database.SqlQuery<int>($"""
            SELECT count(*)::int AS "Value" FROM hub_management.consultative_notes WHERE tenant_id = {tenantId}
            """).ToListAsync(ct)).Single();
        var connections = await db.Set<IntegrationConnection>().Where(x => x.TenantId == tenantId)
            .Select(x => new PortfolioConnection(x.Provider, x.Status)).ToListAsync(ct);
        return new PortfolioOverview(account.TenantId!.Value, account.Name, diagnostics, pending, actions.Count, overdue, deliveries, connections);
    }

    [HttpGet("tenants/{tenantId:guid}/management/consultants"), ManagementAccess]
    public async Task<ActionResult<IReadOnlyList<PortfolioConsultant>>> Consultants(Guid tenantId, CancellationToken ct)
    {
        var account = await PortfolioScope.Resolve(db, tenantId, ct);
        if (account is null || !await Manager(account.OrganizationId, ct)) return StatusCode(403);
        return await db.Set<Consultant>().Where(x => x.OrganizationId == account.OrganizationId && x.Status == "active")
            .OrderBy(x => x.DisplayName).Select(x => new PortfolioConsultant(x.Id, x.DisplayName)).ToListAsync(ct);
    }

    [HttpPost("tenants/{tenantId:guid}/management/assignment"), ManagementAccess]
    public async Task<IActionResult> Assign(Guid tenantId, AssignConsultant input, CancellationToken ct)
    {
        var consentKey = $"portfolio-link:{tenantId}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({consentKey}, 0))", ct);
        var account = await PortfolioScope.Resolve(db, tenantId, ct);
        if (account is null || !await Manager(account.OrganizationId, ct)) return StatusCode(403);
        if (string.IsNullOrWhiteSpace(input.Reason) || input.Reason.Trim().Length > 1000) return ValidationProblem("Informe uma justificativa de até 1.000 caracteres.");
        if (!await db.Set<Consultant>().AnyAsync(x => x.OrganizationId == account.OrganizationId && x.Id == input.ConsultantId && x.Status == "active", ct))
            return ValidationProblem("Consultor fora do escopo.");
        var key = $"portfolio-assignment:{account.OrganizationId}:{account.Id}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key}, 0))", ct);
        var now = DateTimeOffset.UtcNow;
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE hub_management.consultant_assignments SET "EndsAt" = {now}
            WHERE "OrganizationId" = {account.OrganizationId} AND "ClientAccountId" = {account.Id}
              AND "StartsAt" <= {now} AND ("EndsAt" IS NULL OR "EndsAt" > {now})
            """, ct);
        db.Add(new ConsultantAssignment { OrganizationId = account.OrganizationId, ClientAccountId = account.Id,
            ConsultantId = input.ConsultantId, AssignedByUserId = user.UserId, StartsAt = now, Reason = input.Reason.Trim() });
        await db.SaveChangesAsync(ct);
        await Record(account, "portfolio.assigned", ct);
        return NoContent();
    }

    [HttpGet("tenants/{tenantId:guid}/management/assignments"), ManagementAccess]
    public async Task<ActionResult<List<AssignmentHistory>>> Assignments(Guid tenantId, CancellationToken ct)
    {
        var account = await PortfolioScope.Resolve(db, tenantId, ct);
        if (account is null) return StatusCode(403);
        var names = await db.Set<Consultant>().Where(x => x.OrganizationId == account.OrganizationId).ToListAsync(ct);
        var history = await db.Set<ConsultantAssignment>().Where(x => x.OrganizationId == account.OrganizationId && x.ClientAccountId == account.Id)
            .OrderByDescending(x => x.StartsAt).ToListAsync(ct);
        return history.Select(x => new AssignmentHistory(x.ConsultantId, names.FirstOrDefault(n => n.Id == x.ConsultantId)?.DisplayName,
            x.StartsAt, x.EndsAt, x.Reason, x.AssignedByUserId)).ToList();
    }

    [HttpPost("tenants/{tenantId:guid}/management/health"), ManagementAccess]
    public async Task<IActionResult> Health(Guid tenantId, RecordHealth input, CancellationToken ct)
    {
        var account = await PortfolioScope.Resolve(db, tenantId, ct);
        if (account is null || !await Manager(account.OrganizationId, ct)) return StatusCode(403);
        if (string.IsNullOrWhiteSpace(input.Assessment) || input.Assessment.Trim().Length > 120 ||
            string.IsNullOrWhiteSpace(input.Rationale) || input.Rationale.Trim().Length > 2000)
            return ValidationProblem("Informe avaliação e justificativa.");
        db.Add(new PortfolioHealthRecord { OrganizationId = account.OrganizationId, ClientAccountId = account.Id,
            RecordedByUserId = user.UserId, Assessment = input.Assessment.Trim(), Rationale = input.Rationale.Trim(),
            AssessedOn = DateOnly.FromDateTime(DateTime.UtcNow) });
        await db.SaveChangesAsync(ct);
        await Record(account, "portfolio.health_recorded", ct);
        return NoContent();
    }

    [HttpPost("tenants/{tenantId:guid}/management/capacity"), ManagementAccess]
    public async Task<IActionResult> Capacity(Guid tenantId, DeclareCapacity input, CancellationToken ct)
    {
        var account = await PortfolioScope.Resolve(db, tenantId, ct);
        if (account is null) return StatusCode(403);
        var own = (await db.Database.SqlQuery<Guid?>($"SELECT hub_management.portfolio_consultant({account.OrganizationId}) AS \"Value\"").ToListAsync(ct)).Single();
        if (!await Manager(account.OrganizationId, ct) && own != input.ConsultantId) return StatusCode(403);
        if (input.ClientLimit < 0 || string.IsNullOrWhiteSpace(input.Note) || input.Note.Trim().Length > 1000 ||
            !await db.Set<Consultant>().AnyAsync(x => x.OrganizationId == account.OrganizationId && x.Id == input.ConsultantId, ct))
            return ValidationProblem("Informe consultor, limite declarado e observação válidos.");
        db.Add(new CapacityDeclaration { OrganizationId = account.OrganizationId, ConsultantId = input.ConsultantId,
            ClientLimit = input.ClientLimit, EffectiveFrom = DateOnly.FromDateTime(DateTime.UtcNow), DeclaredByUserId = user.UserId,
            Note = input.Note.Trim() });
        await db.SaveChangesAsync(ct);
        await Record(account, "portfolio.capacity_declared", ct);
        return NoContent();
    }

    private Task Record(ClientAccount account, string action, CancellationToken ct) =>
        audit.RecordAsync(account.TenantId!.Value, user.UserId, action, "client_account", account.Id.ToString(),
            new AuditRequestContext(null, null, HttpContext.TraceIdentifier), null, ct);
}

public sealed record PortfolioEntry(Guid TenantId, string Name, string Status, string? Consultant, string? Assessment, DateOnly? AssessedOn, int AssessmentCount, string Evolution, Guid? ConsultantId);
public sealed record PortfolioDiagnostic(Guid Id, string Status, DateTimeOffset CreatedAt);
public sealed record PortfolioOverview(Guid TenantId, string Name, IReadOnlyList<PortfolioDiagnostic> Diagnostics, int PendingSupport, int Actions, int Overdue, int ConsultativeDeliveries, IReadOnlyList<PortfolioConnection> Connections);
public sealed record PortfolioConnection(string Provider, string Status);
public sealed record PortfolioConsultant(Guid Id, string Name);
public sealed record AssignConsultant(Guid ConsultantId, string Reason);
public sealed record AssignmentHistory(Guid ConsultantId, string? Name, DateTimeOffset StartsAt, DateTimeOffset? EndsAt, string Reason, Guid AssignedBy);
public sealed record RecordHealth(string Assessment, string Rationale);
public sealed record DeclareCapacity(Guid ConsultantId, int ClientLimit, string Note);
public sealed record CommercialLinkConfirmation(string Token, bool Confirmed);
public sealed record CommercialLinkIntent(Guid Id, Guid OrganizationId, Guid AccountId, Guid? TenantId, DateTimeOffset? ConsumedAt);
