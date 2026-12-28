using System.Text.Json;
using IcfHub.Application;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController, Authorize]
[Route("api/v1/tenants/{tenantId:guid}/privacy")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class PrivacyController(AppDbContext db, AccessService access, ICurrentUserContext user, AuditService audit) : ControllerBase
{
    private async Task<bool> Allowed(Guid tenant, CancellationToken ct)
    {
        try { await access.RequireTenantManagerAsync(tenant, user.UserId, ct); return true; }
        catch (UnauthorizedAccessException) { return false; }
    }
    private Task Record(Guid tenant, string action, string kind, Guid id, CancellationToken ct) =>
        audit.RecordAsync(tenant, user.UserId, action, kind, id.ToString(),
            new AuditRequestContext(null, null, HttpContext.TraceIdentifier), null, ct);
    private Task<int> Lock(Guid tenant, Guid id, CancellationToken ct)
    {
        var key = $"privacy:{tenant}:{id}";
        return db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key}, 0))", ct);
    }
    private Task<List<PrivacyCaseRow>> Cases(Guid tenant, CancellationToken ct) =>
        db.Database.SqlQuery<PrivacyCaseRow>($"""
          SELECT id AS "Id", requester_id AS "RequesterId", kind AS "Kind", scope AS "Scope", target_id AS "TargetId",
            replacement AS "Replacement", purpose AS "Purpose", legal_basis AS "LegalBasis", reason AS "Reason", status AS "Status",
            reviewer_id AS "ReviewerId", review_reason AS "ReviewReason", outcome AS "Outcome",
            created_at AS "CreatedAt", completed_at AS "CompletedAt"
          FROM hub_client.privacy_cases WHERE tenant_id = {tenant} ORDER BY created_at DESC LIMIT 200
          """).ToListAsync(ct);

    [HttpGet("cases")]
    public async Task<IActionResult> List(Guid tenantId, CancellationToken ct) =>
        !await Allowed(tenantId, ct) ? StatusCode(403) : Ok(await Cases(tenantId, ct));

    [HttpPost("cases")]
    public async Task<IActionResult> RequestCase(Guid tenantId, PrivacyRequestInput input, CancellationToken ct)
    {
        if (!await Allowed(tenantId, ct)) return StatusCode(403);
        if (input.Kind is not ("export" or "correct" or "anonymize" or "delete") ||
            (input.Kind is "export" or "correct" ? input.Scope != "unit" : input.Scope is not ("export" or "unit-owner")) ||
            input.TargetId is null || !Valid(input.Purpose) || !Valid(input.LegalBasis) || !Valid(input.Reason) ||
            (input.Kind == "correct" && (string.IsNullOrWhiteSpace(input.Replacement) || input.Replacement.Length > 120)))
            return ValidationProblem("Informe escopo, alvo, finalidade, base legal e justificativa válidos.");
        if (input.Scope is "unit" or "unit-owner" && !await db.BusinessUnits.AnyAsync(x => x.TenantId == tenantId && x.Id == input.TargetId, ct))
            return NotFound();
        if (input.Scope == "export" && !(await db.Database.SqlQuery<Guid>($"""
            SELECT id AS "Value" FROM hub_client.privacy_cases WHERE tenant_id = {tenantId}
              AND id = {input.TargetId} AND kind = 'export' AND status = 'completed' AND result IS NOT NULL
            """).ToListAsync(ct)).Any()) return NotFound();
        var id = Guid.NewGuid();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_client.privacy_cases (id,tenant_id,requester_id,kind,scope,target_id,replacement,purpose,legal_basis,reason,status)
          VALUES ({id},{tenantId},{user.UserId},{input.Kind},{input.Scope},{input.TargetId},{(input.Kind == "correct" ? input.Replacement?.Trim() : null)},
            {input.Purpose.Trim()},{input.LegalBasis.Trim()},{input.Reason.Trim()},'pending')
          """, ct);
        await Record(tenantId, "privacy.requested", "privacy_case", id, ct);
        return Ok(new { id });
    }

    [HttpPost("cases/{id:guid}/review")]
    public async Task<IActionResult> Review(Guid tenantId, Guid id, PrivacyReview input, CancellationToken ct)
    {
        if (!await Allowed(tenantId, ct)) return StatusCode(403);
        if (input.Decision is not ("approved" or "rejected") || !Valid(input.Reason)) return ValidationProblem("Decisão inválida.");
        await Lock(tenantId, id, ct);
        var count = await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_client.privacy_cases SET status = {input.Decision}, reviewer_id = {user.UserId},
            review_reason = {input.Reason.Trim()}, reviewed_at = now()
          WHERE tenant_id = {tenantId} AND id = {id} AND status = 'pending' AND requester_id <> {user.UserId}
          """, ct);
        if (count == 0) return Conflict(new { message = "Exige solicitação pendente e revisor diferente do solicitante." });
        await Record(tenantId, "privacy.reviewed", "privacy_case", id, ct);
        return NoContent();
    }

    [HttpPost("cases/{id:guid}/execute")]
    public async Task<IActionResult> Execute(Guid tenantId, Guid id, CancellationToken ct)
    {
        if (!await Allowed(tenantId, ct)) return StatusCode(403);
        await Lock(tenantId, id, ct);
        var rows = await db.Database.SqlQuery<PrivacyExecution>($"""
          SELECT kind AS "Kind", scope AS "Scope", target_id AS "TargetId", replacement AS "Replacement", status AS "Status"
          FROM hub_client.privacy_cases WHERE tenant_id = {tenantId} AND id = {id}
          """).ToListAsync(ct);
        var item = rows.SingleOrDefault();
        if (item is null) return NotFound();
        if (item.Status is "completed" or "restricted") return NoContent();
        if (item.Status != "approved") return Conflict();
        string? result = null;
        var outcome = "Operação concluída.";
        if (item.Scope == "unit" && item.TargetId.HasValue)
        {
            var unit = await db.BusinessUnits.AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == tenantId && x.Id == item.TargetId, ct);
            if (unit is null) { outcome = "Filial não encontrada; nenhum dado alterado."; }
            else if (item.Kind == "export")
                result = JsonSerializer.Serialize(new { unit.Id, unit.Name, unit.Location, unit.Owner });
            else if (item.Kind == "correct")
            {
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                  UPDATE business_units SET "Name" = {item.Replacement} WHERE "TenantId" = {tenantId} AND "Id" = {unit.Id}
                  """, ct);
            }
        }
        else if (item.Scope == "unit-owner" && item.TargetId.HasValue)
        {
            var policy = (await db.Database.SqlQuery<RetentionView>($"""
              SELECT id AS "Id", version AS "Version", classification AS "Classification", purpose AS "Purpose",
                days AS "Days", approved_by AS "ApprovedBy" FROM hub_client.privacy_retention
              WHERE tenant_id = {tenantId} AND classification = 'unit-owner' ORDER BY version DESC LIMIT 1
              """).ToListAsync(ct)).SingleOrDefault();
            var unit = await db.BusinessUnits.AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == tenantId && x.Id == item.TargetId, ct);
            var changed = (await db.Database.SqlQuery<DateTimeOffset>($"""
              SELECT changed_at AS "Value" FROM hub_client.privacy_unit_owner_clock
              WHERE tenant_id = {tenantId} AND unit_id = {item.TargetId}
              """).ToListAsync(ct)).Select(x => (DateTimeOffset?)x).SingleOrDefault();
            if (policy is null || unit is null || changed is null || changed.Value.AddDays(policy.Days) > DateTimeOffset.UtcNow)
                outcome = "Campo preservado. Política aprovada ausente, prazo não atingido ou filial indisponível.";
            else
            {
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                  UPDATE business_units SET "Owner" = '' WHERE "TenantId" = {tenantId} AND "Id" = {unit.Id}
                  """, ct);
                outcome = "Campo de responsável removido conforme política. A filial foi preservada.";
            }
        }
        else if (item.Scope == "export" && item.TargetId.HasValue)
        {
            await Lock(tenantId, item.TargetId.Value, ct);
            var original = (await db.Database.SqlQuery<string>($"""
              SELECT result::text AS "Value" FROM hub_client.privacy_cases WHERE tenant_id = {tenantId}
                AND id = {item.TargetId} AND kind = 'export' AND status = 'completed' AND result IS NOT NULL
              """).ToListAsync(ct)).SingleOrDefault();
            if (original is null) outcome = "Exportação indisponível; nenhum dado alterado.";
            else
            {
                if (item.Kind == "anonymize")
                {
                    result = JsonSerializer.Serialize(new { anonymized = true });
                }
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                  UPDATE hub_client.privacy_cases SET result = CAST({result} AS jsonb)
                  WHERE tenant_id = {tenantId} AND id = {item.TargetId}
                  """, ct);
                result = null;
            }
        }
        var status = outcome is "Operação concluída." or "Campo de responsável removido conforme política. A filial foi preservada." ? "completed" : "restricted";
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_client.privacy_cases SET status = {status}, outcome = {outcome}, result = CAST({result} AS jsonb), completed_at = now()
          WHERE tenant_id = {tenantId} AND id = {id}
          """, ct);
        await Record(tenantId, "privacy.executed", "privacy_case", id, ct);
        return NoContent();
    }

    [HttpGet("cases/{id:guid}/result")]
    public async Task<IActionResult> Result(Guid tenantId, Guid id, CancellationToken ct)
    {
        if (!await Allowed(tenantId, ct)) return StatusCode(403);
        var result = (await db.Database.SqlQuery<string>($"""
          SELECT result::text AS "Value" FROM hub_client.privacy_cases
          WHERE tenant_id = {tenantId} AND id = {id} AND kind = 'export' AND status = 'completed' AND result IS NOT NULL
          """).ToListAsync(ct)).SingleOrDefault();
        if (result is null) return NotFound();
        await Record(tenantId, "privacy.export_read", "privacy_case", id, ct);
        return Content(result, "application/json");
    }

    [HttpPost("retention")]
    public async Task<IActionResult> Publish(Guid tenantId, RetentionInput input, CancellationToken ct)
    {
        if (!await Allowed(tenantId, ct)) return StatusCode(403);
        if (input.Classification is not ("unit-export" or "unit-owner") || !Valid(input.Purpose) || input.Days is < 1 or > 36500)
            return ValidationProblem("Informe classificação, finalidade e prazo aprovado.");
        await Lock(tenantId, tenantId, ct);
        var id = Guid.NewGuid();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_client.privacy_retention (id,tenant_id,version,classification,purpose,days,approved_by)
          SELECT {id},{tenantId},COALESCE(MAX(version),0)+1,{input.Classification},{input.Purpose},{input.Days},{user.UserId}
          FROM hub_client.privacy_retention WHERE tenant_id = {tenantId}
          """, ct);
        await Record(tenantId, "privacy.retention_published", "retention_policy", id, ct);
        return Ok(new { id });
    }

    [HttpGet("retention")]
    public async Task<IActionResult> Retention(Guid tenantId, CancellationToken ct)
    {
        if (!await Allowed(tenantId, ct)) return StatusCode(403);
        return Ok(await db.Database.SqlQuery<RetentionView>($"""
          SELECT id AS "Id", version AS "Version", classification AS "Classification", purpose AS "Purpose",
            days AS "Days", approved_by AS "ApprovedBy" FROM hub_client.privacy_retention
          WHERE tenant_id = {tenantId} ORDER BY version DESC
          """).ToListAsync(ct));
    }

    [HttpPost("retention/{id:guid}/dispose")]
    public async Task<IActionResult> Dispose(Guid tenantId, Guid id, CancellationToken ct)
    {
        if (!await Allowed(tenantId, ct)) return StatusCode(403);
        await Lock(tenantId, tenantId, ct);
        var policy = (await db.Database.SqlQuery<RetentionView>($"""
          SELECT id AS "Id", version AS "Version", classification AS "Classification", purpose AS "Purpose",
            days AS "Days", approved_by AS "ApprovedBy" FROM hub_client.privacy_retention
          WHERE tenant_id = {tenantId} AND classification = 'unit-export' ORDER BY version DESC LIMIT 1
          """).ToListAsync(ct)).SingleOrDefault();
        if (policy is null || policy.Id != id) return Conflict();
        var removed = await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_client.privacy_cases SET result = NULL WHERE tenant_id = {tenantId}
            AND kind = 'export' AND result IS NOT NULL AND completed_at < now() - ({policy.Days} * interval '1 day')
          """, ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_client.privacy_disposals (id,tenant_id,policy_id,actor_id,removed)
          VALUES ({Guid.NewGuid()},{tenantId},{id},{user.UserId},{removed})
          """, ct);
        await Record(tenantId, "privacy.retention_executed", "retention_policy", id, ct);
        return Ok(new { removed });
    }

    [HttpGet("audit")]
    public async Task<IActionResult> Audit(Guid tenantId, DateTimeOffset? before, CancellationToken ct)
    {
        if (!await Allowed(tenantId, ct)) return StatusCode(403);
        var rows = await db.AuditEntries.AsNoTracking().Where(x => x.TenantId == tenantId && (!before.HasValue || x.CreatedAt < before.Value))
            .OrderByDescending(x => x.CreatedAt).Take(100)
            .Select(x => new { x.Id, x.TenantId, x.ActorUserId, x.Action, x.ResourceType, x.ResourceId, x.TraceId, x.CreatedAt }).ToListAsync(ct);
        await Record(tenantId, "privacy.audit_read", "tenant", tenantId, ct);
        return Ok(rows);
    }

    [HttpPost("incidents")]
    public async Task<IActionResult> Incident(Guid tenantId, IncidentInput input, CancellationToken ct)
    {
        if (!await Allowed(tenantId, ct)) return StatusCode(403);
        if (!Valid(input.Title) || !Valid(input.Context) || input.Severity is not ("low" or "medium" or "high" or "critical"))
            return ValidationProblem("Informe título, contexto minimizado e severidade.");
        var id = Guid.NewGuid();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_client.privacy_incidents (id,tenant_id,reporter_id,title,severity,context,status)
          VALUES ({id},{tenantId},{user.UserId},{input.Title},{input.Severity},{input.Context},'open')
          """, ct);
        await Record(tenantId, "privacy.incident_reported", "security_incident", id, ct);
        return Ok(new { id });
    }

    [HttpGet("incidents")]
    public async Task<IActionResult> Incidents(Guid tenantId, CancellationToken ct)
    {
        if (!await Allowed(tenantId, ct)) return StatusCode(403);
        return Ok(await db.Database.SqlQuery<IncidentView>($"""
          SELECT id AS "Id", reporter_id AS "ReporterId", title AS "Title", severity AS "Severity",
            context AS "Context", status AS "Status", created_at AS "CreatedAt" FROM hub_client.privacy_incidents
          WHERE tenant_id = {tenantId} ORDER BY created_at DESC LIMIT 200
          """).ToListAsync(ct));
    }

    [HttpGet("denials")]
    public async Task<IActionResult> Denials(Guid tenantId, CancellationToken ct)
    {
        if (!await Allowed(tenantId, ct)) return StatusCode(403);
        return Ok(await db.Database.SqlQuery<DenialView>($"""
          SELECT id AS "Id", actor_id AS "ActorId", operation AS "Operation", created_at AS "CreatedAt"
          FROM hub_client.privacy_denials WHERE tenant_id = {tenantId} ORDER BY created_at DESC LIMIT 100
          """).ToListAsync(ct));
    }

    [HttpPost("incidents/{id:guid}/status")]
    public async Task<IActionResult> IncidentStatus(Guid tenantId, Guid id, IncidentStatusInput input, CancellationToken ct)
    {
        if (!await Allowed(tenantId, ct)) return StatusCode(403);
        if (input.Status is not ("investigating" or "resolved")) return ValidationProblem("Estado inválido.");
        var count = await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_client.privacy_incidents SET status = {input.Status}, updated_at = now()
          WHERE tenant_id = {tenantId} AND id = {id} AND status IN ('open','investigating')
          """, ct);
        if (count == 0) return Conflict();
        await Record(tenantId, "privacy.incident_status", "security_incident", id, ct);
        return NoContent();
    }
    private static bool Valid(string? value) => !string.IsNullOrWhiteSpace(value) && value.Length <= 1000;
}

public sealed record PrivacyRequestInput(string Kind, string Scope, Guid? TargetId, string? Replacement, string Purpose, string LegalBasis, string Reason);
public sealed record PrivacyReview(string Decision, string Reason);
public sealed record PrivacyCaseRow(Guid Id, Guid RequesterId, string Kind, string Scope, Guid? TargetId, string? Replacement, string Purpose, string LegalBasis,
    string Reason, string Status, Guid? ReviewerId, string? ReviewReason, string? Outcome, DateTimeOffset CreatedAt, DateTimeOffset? CompletedAt);
public sealed record PrivacyExecution(string Kind, string Scope, Guid? TargetId, string? Replacement, string Status);
public sealed record RetentionInput(string Classification, string Purpose, int Days);
public sealed record RetentionView(Guid Id, int Version, string Classification, string Purpose, int Days, Guid ApprovedBy);
public sealed record IncidentInput(string Title, string Severity, string Context);
public sealed record IncidentStatusInput(string Status);
public sealed record IncidentView(Guid Id, Guid ReporterId, string Title, string Severity, string Context, string Status, DateTimeOffset CreatedAt);
public sealed record DenialView(Guid Id, Guid ActorId, string Operation, DateTimeOffset CreatedAt);
