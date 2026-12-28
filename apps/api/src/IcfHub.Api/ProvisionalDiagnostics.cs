using System.Text.Json;
using IcfHub.Application;
using IcfHub.Api.Controllers;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api;

public static class ProvisionalDiagnosticRules
{
    public const string Version = "mvp-coverage-v1";

    public static CoverageExplanation Evaluate(int questions, int answered, int missingEvidence)
    {
        var state = questions == 0 || answered == 0 ? "missing" :
            answered < questions || missingEvidence > 0 ? "partial" : "covered";
        var next = questions == 0 ? "Solicitar perguntas para esta dimensão na próxima versão do modelo."
            : answered < questions ? "Completar as respostas pendentes."
            : missingEvidence > 0 ? "Registrar evidências atuais para as respostas que as exigem."
            : "Cobertura registrada. A avaliação metodológica depende de revisão.";
        return new CoverageExplanation(Version, state, questions, answered, missingEvidence, next);
    }
}

public sealed record CoverageExplanation(string RuleVersion, string State, int Questions, int Answered, int MissingEvidence, string NextStep);
public sealed record DiagnosticClaim(Guid TenantId, Guid RunId, Guid ActorId, Guid JobId, Guid Token, int Attempts);

public static class DiagnosticJobQueue
{
    public static async Task<DiagnosticClaim?> ClaimAsync(AppDbContext db, CancellationToken cancellationToken)
    {
        await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);
        await db.Database.ExecuteSqlRawAsync("SELECT set_config('app.tenant_id', '', true), set_config('app.diagnostic_worker', 'on', true)", cancellationToken);
        var token = Guid.NewGuid();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE hub_client.diagnostic_jobs SET status = 'running', attempts = attempts + 1,
              lease_token = {token}, lease_until = now() + interval '5 minutes'
            WHERE id = (SELECT id FROM hub_client.diagnostic_jobs
              WHERE status = 'queued' OR (status = 'running' AND lease_until < now())
              ORDER BY created_at FOR UPDATE SKIP LOCKED LIMIT 1)
            """, cancellationToken);
        var claims = await db.Database.SqlQuery<DiagnosticClaim>($"""
            SELECT tenant_id AS "TenantId", run_id AS "RunId", actor_id AS "ActorId", id AS "JobId",
              lease_token AS "Token", attempts AS "Attempts" FROM hub_client.diagnostic_jobs WHERE lease_token = {token}
            """).ToListAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);
        return claims.SingleOrDefault();
    }

    public static async Task<bool> LockAsync(AppDbContext db, DiagnosticClaim claim, CancellationToken cancellationToken)
    {
        var ids = await db.Database.SqlQuery<Guid>($"""
            SELECT id AS "Value" FROM hub_client.diagnostic_jobs WHERE tenant_id = {claim.TenantId}
              AND id = {claim.JobId} AND lease_token = {claim.Token} AND status = 'running' FOR UPDATE
            """).ToListAsync(cancellationToken);
        return ids.Count == 1;
    }

    public static Task FinishAsync(AppDbContext db, DiagnosticClaim claim, string status, CancellationToken cancellationToken) =>
        db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE hub_client.diagnostic_jobs SET status = {status}, lease_token = NULL, lease_until = NULL
            WHERE tenant_id = {claim.TenantId} AND id = {claim.JobId} AND lease_token = {claim.Token}
            """, cancellationToken);
}

public sealed class ProvisionalDiagnosticProcessor(AppDbContext db, AccessService access, AuditService audit)
{
    public async Task ProcessAsync(DiagnosticClaim claim, CancellationToken cancellationToken)
    {
        await access.RequireTenantManagerAsync(claim.TenantId, claim.ActorId, cancellationToken);
        var run = await db.Set<DiagnosticRun>().AsNoTracking()
            .SingleAsync(item => item.TenantId == claim.TenantId && item.Id == claim.RunId, cancellationToken);
        if (run.IdempotencyKey != ProvisionalDiagnosticRules.Version) throw new InvalidOperationException("unsupported_rule");
        var diagnostic = await db.Set<Diagnostic>().AsNoTracking()
            .SingleAsync(item => item.TenantId == claim.TenantId && item.Id == run.DiagnosticId, cancellationToken);
        if (diagnostic.Status != "completed") throw new InvalidOperationException("diagnostic_not_completed");
        var template = await db.Set<DiagnosticTemplate>().AsNoTracking()
            .SingleAsync(item => item.Id == diagnostic.DiagnosticTemplateId, cancellationToken);
        var dimensions = await db.Set<MethodologyDimension>().AsNoTracking()
            .Where(item => item.MethodologyVersionId == template.MethodologyVersionId).OrderBy(item => item.Position).ToListAsync(cancellationToken);
        var questions = await db.Set<DiagnosticQuestion>().AsNoTracking()
            .Where(item => item.DiagnosticTemplateId == template.Id).ToListAsync(cancellationToken);
        var answers = await db.Set<DiagnosticAnswer>().AsNoTracking()
            .Where(item => item.TenantId == claim.TenantId && item.DiagnosticId == diagnostic.Id).ToListAsync(cancellationToken);
        var evidence = await db.Set<DiagnosticEvidence>().AsNoTracking()
            .Where(item => item.TenantId == claim.TenantId && item.DiagnosticId == diagnostic.Id).ToListAsync(cancellationToken);
        var superseded = evidence.Where(item => item.PreviousEvidenceId.HasValue).Select(item => item.PreviousEvidenceId!.Value).ToHashSet();
        foreach (var dimension in dimensions)
        {
            var items = questions.Where(item => item.DimensionId == dimension.DimensionId).ToList();
            var answered = items.Count(question => answers.Any(answer => answer.DiagnosticQuestionId == question.Id));
            var missingEvidence = items.Where(question => question.EvidenceRequired).Count(question =>
            {
                var answer = answers.SingleOrDefault(item => item.DiagnosticQuestionId == question.Id);
                return answer is null || !evidence.Any(item => item.DiagnosticAnswerId == answer.Id && !superseded.Contains(item.Id) &&
                    item.AnswerFingerprint == DiagnosticsController.Fingerprint(answer.DiagnosticOptionId, answer.Response));
            });
            var result = ProvisionalDiagnosticRules.Evaluate(items.Count, answered, missingEvidence);
            db.Add(new DimensionScore { TenantId = claim.TenantId, DiagnosticRunId = run.Id, DimensionId = dimension.DimensionId,
                MaturityValue = null, DataSufficiency = result.State, Explanation = JsonSerializer.Serialize(result) });
        }
        await db.SaveChangesAsync(cancellationToken);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE hub_client.diagnostic_runs SET "Status" = 'completed', "StartedAt" = COALESCE("StartedAt", now()),
              "CompletedAt" = now(), "Failure" = NULL WHERE "TenantId" = {claim.TenantId} AND "Id" = {run.Id}
            """, cancellationToken);
        await audit.RecordAsync(claim.TenantId, claim.ActorId, "diagnostic.result_generated", "diagnostic_run", run.Id.ToString(),
            new AuditRequestContext(null, null, claim.JobId.ToString()), ProvisionalDiagnosticRules.Version, cancellationToken);
    }
}

public sealed class DiagnosticWorker(IServiceScopeFactory scopes, ILogger<DiagnosticWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                DiagnosticClaim? claim;
                await using (var scope = scopes.CreateAsyncScope())
                    claim = await DiagnosticJobQueue.ClaimAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>(), stoppingToken);
                if (claim is null) await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
                else await ProcessAsync(claim, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            catch (Exception error)
            {
                logger.LogWarning("Falha na fila de diagnóstico. Tipo {ErrorType}.", error.GetType().Name);
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private async Task ProcessAsync(DiagnosticClaim claim, CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            var services = scope.ServiceProvider;
            var db = services.GetRequiredService<AppDbContext>();
            await using var data = services.GetRequiredService<IRequestDataScope>();
            await data.BeginAsync(claim.TenantId, claim.ActorId, cancellationToken);
            if (!await DiagnosticJobQueue.LockAsync(db, claim, cancellationToken)) return;
            if (claim.Attempts > 3) throw new InvalidOperationException("attempts_exhausted");
            await services.GetRequiredService<ProvisionalDiagnosticProcessor>().ProcessAsync(claim, cancellationToken);
            await DiagnosticJobQueue.FinishAsync(db, claim, "completed", cancellationToken);
            await data.CommitAsync(cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception error)
        {
            await using var scope = scopes.CreateAsyncScope();
            var services = scope.ServiceProvider;
            var db = services.GetRequiredService<AppDbContext>();
            await using var data = services.GetRequiredService<IRequestDataScope>();
            await data.BeginAsync(claim.TenantId, claim.ActorId, cancellationToken);
            if (!await DiagnosticJobQueue.LockAsync(db, claim, cancellationToken)) return;
            var retry = error is not UnauthorizedAccessException && claim.Attempts < 3;
            var failure = error is UnauthorizedAccessException ? "permission_revoked" : "processing_error";
            var status = retry ? "queued" : "failed";
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE hub_client.diagnostic_runs SET "Status" = {status}, "Failure" = {failure}
                WHERE "TenantId" = {claim.TenantId} AND "Id" = {claim.RunId}
                """, cancellationToken);
            await DiagnosticJobQueue.FinishAsync(db, claim, status, cancellationToken);
            await data.CommitAsync(cancellationToken);
        }
    }
}
