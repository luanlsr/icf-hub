using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/tenants/{tenantId:guid}/diagnostics/{diagnosticId:guid}/reviews")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class DiagnosticReviewsController(AppDbContext db, AccessService access, ICurrentUserContext user, AuditService audit) : ControllerBase
{
    private async Task<bool> Visible(Guid tenantId, Guid id, CancellationToken ct)
    {
        var membership = await access.RequireMembershipAsync(tenantId, user.UserId, ct);
        var global = membership.Role is MembershipRole.Owner or MembershipRole.Administrator or MembershipRole.Manager;
        var units = membership.UnitScopes.Select(x => x.UnitId).ToArray();
        return await db.Set<Diagnostic>().AnyAsync(x => x.TenantId == tenantId && x.Id == id &&
            (global || (x.UnitId.HasValue && units.Contains(x.UnitId.Value))), ct);
    }

    private Task<List<DiagnosticReviewVersion>> History(Guid tenantId, Guid id, CancellationToken ct) =>
        db.Database.SqlQuery<DiagnosticReviewVersion>($"""
            SELECT id AS "Id", run_id AS "RunId", version AS "Version", reviewer_id AS "ReviewerId",
              decision AS "Decision", reason AS "Reason", created_at AS "CreatedAt"
            FROM hub_client.diagnostic_review_versions WHERE tenant_id = {tenantId} AND diagnostic_id = {id}
            """).OrderByDescending(x => x.Version).ToListAsync(ct);

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DiagnosticReviewVersion>>> List(Guid tenantId, Guid diagnosticId, CancellationToken ct)
    {
        if (!await Visible(tenantId, diagnosticId, ct)) return NotFound();
        return await History(tenantId, diagnosticId, ct);
    }

    [HttpPost]
    public async Task<ActionResult<DiagnosticReviewVersion>> Create(Guid tenantId, Guid diagnosticId, CreateDiagnosticReview request, CancellationToken ct)
    {
        try { await access.RequireTenantManagerAsync(tenantId, user.UserId, ct); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        if (!await Visible(tenantId, diagnosticId, ct)) return NotFound();
        if (request.Decision is not ("approved" or "changes_requested") || string.IsNullOrWhiteSpace(request.Reason) ||
            request.Reason.Trim().Length > 2000 || request.ExpectedVersion < 0)
            return ValidationProblem("Informe uma decisão e uma justificativa de até 2.000 caracteres.");
        if (!await db.Set<DiagnosticRun>().AnyAsync(x => x.TenantId == tenantId && x.DiagnosticId == diagnosticId &&
            x.Id == request.RunId && x.Status == "completed", ct))
            return Conflict(new { message = "Selecione um resultado concluído deste diagnóstico." });
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({$"diagnostic-review:{tenantId}:{diagnosticId}"}, 0))", ct);
        var history = await History(tenantId, diagnosticId, ct);
        var latest = history.FirstOrDefault()?.Version ?? 0;
        if (latest != request.ExpectedVersion) return Conflict(new { message = "O histórico mudou. Atualize antes de revisar." });
        if(request.Decision=="approved")
        {
            var dimensions=await db.Set<DimensionScore>().Where(x=>x.TenantId==tenantId && x.DiagnosticRunId==request.RunId &&
              x.DataSufficiency=="covered").Select(x=>x.DimensionId).ToListAsync(ct);
            var assessments=await db.Database.SqlQuery<AssessmentView>($"""
              SELECT id AS "Id",run_id AS "RunId",dimension_id AS "DimensionId",kind AS "Kind",source AS "Source",
                detail AS "Detail",actor_id AS "ActorId",created_at AS "CreatedAt",question_id AS "QuestionId"
              FROM hub_client.diagnostic_assessments WHERE tenant_id={tenantId} AND diagnostic_id={diagnosticId} AND run_id={request.RunId}
              """).ToListAsync(ct);
            if(dimensions.Count==0 || dimensions.Any(d=>!assessments.Any(a=>a.DimensionId==d && a.Kind=="support") ||
              !assessments.Any(a=>a.DimensionId==d && a.Kind is "counter" or "no-counter")))
              return Conflict(new {message="Registre evidência e contraprova ou justifique sua ausência nas dimensões cobertas."});
        }
        var id = Guid.NewGuid();
        var reason = request.Reason.Trim();
        var assessmentIds=await db.Database.SqlQuery<Guid>($"""
            SELECT id AS "Value" FROM hub_client.diagnostic_assessments
            WHERE tenant_id={tenantId} AND diagnostic_id={diagnosticId} AND run_id={request.RunId} ORDER BY id
            """).ToArrayAsync(ct);
        var priorities=await db.Database.SqlQuery<Guid>($"""
            SELECT id AS "Value" FROM hub_client.diagnostic_priorities
            WHERE tenant_id={tenantId} AND diagnostic_id={diagnosticId} AND run_id={request.RunId}
            ORDER BY version DESC LIMIT 1
            """).ToListAsync(ct);
        Guid? priority=priorities.Count>0 ? priorities[0] : null;
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO hub_client.diagnostic_review_versions
              (id, tenant_id, diagnostic_id, run_id, version, reviewer_id, decision, reason, assessment_ids, priority_id)
            VALUES ({id}, {tenantId}, {diagnosticId}, {request.RunId}, {latest + 1}, {user.UserId}, {request.Decision}, {reason}, {assessmentIds}, CAST({priority} AS uuid))
            """, ct);
        await audit.RecordAsync(tenantId, user.UserId, "diagnostic.review_recorded", "diagnostic_review", id.ToString(),
            new AuditRequestContext(null, null, HttpContext.TraceIdentifier), $"version:{latest + 1}", ct);
        return (await History(tenantId, diagnosticId, ct)).Single(x => x.Id == id);
    }
}

public sealed record CreateDiagnosticReview(Guid RunId, string Decision, string Reason, int ExpectedVersion);
public sealed record DiagnosticReviewVersion(Guid Id, Guid RunId, int Version, Guid ReviewerId, string Decision, string Reason, DateTimeOffset CreatedAt);
