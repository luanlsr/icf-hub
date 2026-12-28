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
[Route("api/v1/tenants/{tenantId:guid}/diagnostics/{diagnosticId:guid}/results")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class DiagnosticResultsController(AppDbContext db, AccessService access, ICurrentUserContext user, AuditService audit) : ControllerBase
{
    private async Task<Diagnostic?> Visible(Guid tenantId, Guid id, CancellationToken ct)
    {
        var membership = await access.RequireMembershipAsync(tenantId, user.UserId, ct);
        var global = membership.Role is MembershipRole.Owner or MembershipRole.Administrator or MembershipRole.Manager;
        var units = membership.UnitScopes.Select(x => x.UnitId).ToArray();
        return await db.Set<Diagnostic>().AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id &&
            (global || (x.UnitId.HasValue && units.Contains(x.UnitId.Value))), ct);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DiagnosticResultDto>>> List(Guid tenantId, Guid diagnosticId, CancellationToken ct)
    {
        if (await Visible(tenantId, diagnosticId, ct) is null) return NotFound();
        var runs = await db.Set<DiagnosticRun>().AsNoTracking().Where(x => x.TenantId == tenantId && x.DiagnosticId == diagnosticId)
            .OrderByDescending(x => x.CreatedAt).ToListAsync(ct);
        var results = new List<DiagnosticResultDto>();
        foreach (var run in runs) results.Add(await Describe(run, ct));
        return results;
    }

    [HttpPost]
    public async Task<ActionResult<DiagnosticResultDto>> RequestResult(Guid tenantId, Guid diagnosticId, CancellationToken ct)
    {
        try { await access.RequireTenantManagerAsync(tenantId, user.UserId, ct); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        var diagnostic = await Visible(tenantId, diagnosticId, ct);
        if (diagnostic is null) return NotFound();
        if (diagnostic.Status != "completed") return Conflict(new { message = "Conclua o questionário antes de processar." });
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({$"diagnostic-result:{tenantId}:{diagnosticId}:{ProvisionalDiagnosticRules.Version}"}, 0))", ct);
        var run = await db.Set<DiagnosticRun>().AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == tenantId &&
            x.DiagnosticId == diagnosticId && x.IdempotencyKey == ProvisionalDiagnosticRules.Version, ct);
        if (run is null)
        {
            run = new DiagnosticRun { TenantId = tenantId, DiagnosticId = diagnosticId,
                IdempotencyKey = ProvisionalDiagnosticRules.Version, Status = "queued" };
            db.Add(run);
            await db.SaveChangesAsync(ct);
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO hub_client.diagnostic_jobs (id, tenant_id, run_id, actor_id, status)
                VALUES ({Guid.NewGuid()}, {tenantId}, {run.Id}, {user.UserId}, 'queued')
                """, ct);
            await audit.RecordAsync(tenantId, user.UserId, "diagnostic.result_requested", "diagnostic_run", run.Id.ToString(),
                new AuditRequestContext(null, null, HttpContext.TraceIdentifier), ProvisionalDiagnosticRules.Version, ct);
        }
        else if (run.Status == "failed")
        {
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE hub_client.diagnostic_jobs SET status = 'queued', attempts = 0, actor_id = {user.UserId},
                  lease_token = NULL, lease_until = NULL WHERE tenant_id = {tenantId} AND run_id = {run.Id} AND status = 'failed'
                """, ct);
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE hub_client.diagnostic_runs SET "Status" = 'queued', "Failure" = NULL
                WHERE "TenantId" = {tenantId} AND "Id" = {run.Id} AND "Status" = 'failed'
                """, ct);
            await audit.RecordAsync(tenantId, user.UserId, "diagnostic.result_retried", "diagnostic_run", run.Id.ToString(),
                new AuditRequestContext(null, null, HttpContext.TraceIdentifier), null, ct);
            run = await db.Set<DiagnosticRun>().AsNoTracking().SingleAsync(x => x.TenantId == tenantId && x.Id == run.Id, ct);
        }
        return await Describe(run, ct);
    }

    private async Task<DiagnosticResultDto> Describe(DiagnosticRun run, CancellationToken ct)
    {
        var job = await db.Database.SqlQuery<string>($"""
            SELECT status AS "Value" FROM hub_client.diagnostic_jobs WHERE tenant_id = {run.TenantId} AND run_id = {run.Id}
            """).SingleOrDefaultAsync(ct);
        var dimensions = new List<DiagnosticResultDimension>();
        if (run.Status == "completed" && run.IdempotencyKey == ProvisionalDiagnosticRules.Version)
        {
            var scores = await db.Set<DimensionScore>().AsNoTracking().Where(x => x.TenantId == run.TenantId && x.DiagnosticRunId == run.Id).ToListAsync(ct);
            foreach (var score in scores)
            {
                var name = await db.Set<Dimension>().Where(x => x.Id == score.DimensionId).Select(x => x.Name).SingleAsync(ct);
                var explanation = JsonSerializer.Deserialize<CoverageExplanation>(score.Explanation);
                if (explanation is not null) dimensions.Add(new(score.DimensionId, name, explanation));
            }
        }
        CoverageExplanation? consolidated = null;
        if (dimensions.Count > 0)
        {
            consolidated = ProvisionalDiagnosticRules.Evaluate(dimensions.Sum(x => x.Coverage.Questions),
                dimensions.Sum(x => x.Coverage.Answered), dimensions.Sum(x => x.Coverage.MissingEvidence));
            if (consolidated.State == "covered" && dimensions.Any(x => x.Coverage.State != "covered"))
                consolidated = consolidated with { State = "partial", NextStep = "Solicitar perguntas para as dimensões sem cobertura." };
        }
        return new(run.Id, run.IdempotencyKey, job ?? run.Status, run.Failure, run.CompletedAt, true, consolidated, dimensions);
    }
}

public sealed record DiagnosticResultDimension(Guid Id, string Name, CoverageExplanation Coverage);
public sealed record DiagnosticResultDto(Guid Id, string RuleVersion, string Status, string? Failure,
    DateTimeOffset? CompletedAt, bool Provisional, CoverageExplanation? Consolidated, IReadOnlyList<DiagnosticResultDimension> Dimensions);
