using IcfHub.Application;
using IcfHub.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api;

public sealed record MetricJobState(string Status, int Attempts, string? Failure);
public sealed record MetricJobSummary(Guid BatchId, string Status);
public sealed record MetricJobClaim(Guid TenantId, Guid BatchId, Guid ActorId, Guid JobId, Guid Token, string Status, int Attempts, string Kind);

public static class MetricImportQueue
{
    public static async Task<Dictionary<Guid, string>> StatusesAsync(AppDbContext db, Guid tenantId, Guid[] batchIds, CancellationToken cancellationToken)
    {
        var rows = await db.Database.SqlQuery<MetricJobSummary>($"""
            SELECT batch_id AS "BatchId", status AS "Status" FROM hub_client.metric_import_jobs
            WHERE tenant_id = {tenantId} AND batch_id = ANY({batchIds})
            """).ToListAsync(cancellationToken);
        return rows.ToDictionary(row => row.BatchId, row => row.Status);
    }

    public static async Task<MetricJobState?> StateAsync(AppDbContext db, Guid tenantId, Guid batchId, CancellationToken cancellationToken)
    {
        var rows = await db.Database.SqlQuery<MetricJobState>($"""
            SELECT status AS "Status", attempts AS "Attempts", failure AS "Failure"
            FROM hub_client.metric_import_jobs WHERE tenant_id = {tenantId} AND batch_id = {batchId}
            """).ToListAsync(cancellationToken);
        return rows.SingleOrDefault();
    }

    public static Task EnqueueAsync(AppDbContext db, Guid tenantId, Guid batchId, Guid actorId, CancellationToken cancellationToken, string kind = "apply")
    {
        var id = Guid.NewGuid();
        return db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO hub_client.metric_import_jobs AS job (id, tenant_id, batch_id, actor_id, status, kind)
            VALUES ({id}, {tenantId}, {batchId}, {actorId}, 'queued', {kind})
            ON CONFLICT (tenant_id, batch_id) DO UPDATE SET status = 'queued', actor_id = EXCLUDED.actor_id,
              kind = EXCLUDED.kind, attempts = 0, failure = NULL, lease_token = NULL, lease_until = NULL, updated_at = now()
            WHERE (job.status = 'failed' AND job.kind = EXCLUDED.kind)
               OR (job.status = 'completed' AND job.kind = 'validate' AND EXCLUDED.kind = 'apply')
            """, cancellationToken);
    }

    public static async Task<MetricJobClaim?> ClaimAsync(AppDbContext db, CancellationToken cancellationToken, Guid? jobId = null)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        await db.Database.ExecuteSqlRawAsync("SELECT set_config('app.tenant_id', '', true), set_config('app.user_id', '', true), set_config('app.import_worker', 'on', true)", cancellationToken);
        var token = Guid.NewGuid();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE hub_client.metric_import_jobs SET
              status = CASE WHEN attempts >= 3 THEN 'failed' ELSE 'running' END,
              failure = CASE WHEN attempts >= 3 THEN 'attempts_exhausted' ELSE NULL END,
              attempts = CASE WHEN attempts >= 3 THEN attempts ELSE attempts + 1 END,
              lease_token = {token}, lease_until = now() + interval '5 minutes', updated_at = now()
            WHERE id = (SELECT id FROM hub_client.metric_import_jobs
              WHERE (status = 'queued' OR (status = 'running' AND lease_until < now()))
                AND (CAST({jobId} AS uuid) IS NULL OR id = {jobId})
              ORDER BY created_at FOR UPDATE SKIP LOCKED LIMIT 1)
            """, cancellationToken);
        var claims = await db.Database.SqlQuery<MetricJobClaim>($"""
            SELECT tenant_id AS "TenantId", batch_id AS "BatchId", actor_id AS "ActorId", id AS "JobId",
              lease_token AS "Token", status AS "Status", attempts AS "Attempts", kind AS "Kind"
            FROM hub_client.metric_import_jobs WHERE lease_token = {token}
            """).ToListAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return claims.SingleOrDefault();
    }

    public static async Task<bool> LockAsync(AppDbContext db, MetricJobClaim claim, CancellationToken cancellationToken)
    {
        var ids = await db.Database.SqlQuery<Guid>($"""
            SELECT id AS "Value" FROM hub_client.metric_import_jobs
            WHERE tenant_id = {claim.TenantId} AND id = {claim.JobId} AND lease_token = {claim.Token} AND status = 'running'
            FOR UPDATE
            """).ToListAsync(cancellationToken);
        return ids.Count == 1;
    }

    public static Task CompleteAsync(AppDbContext db, MetricJobClaim claim, CancellationToken cancellationToken) =>
        db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE hub_client.metric_import_jobs SET status = 'completed', failure = NULL, lease_token = NULL,
              lease_until = NULL, updated_at = now() WHERE tenant_id = {claim.TenantId} AND id = {claim.JobId} AND lease_token = {claim.Token}
            """, cancellationToken);

    public static async Task FailAsync(AppDbContext db, MetricJobClaim claim, string failure, bool retry, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var tenant = claim.TenantId.ToString();
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT set_config('app.tenant_id', {tenant}, true), set_config('app.user_id', '', true), set_config('app.import_worker', 'on', true)", cancellationToken);
        var status = retry && claim.Attempts < 3 ? "queued" : "failed";
        var updated = await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE hub_client.metric_import_jobs SET status = {status}, failure = {failure}, lease_token = NULL,
              lease_until = NULL, updated_at = now() WHERE id = {claim.JobId} AND lease_token = {claim.Token} AND status = 'running'
            """, cancellationToken);
        if (updated == 1 && claim.Kind == "validate" && failure == "invalid_file")
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE hub_client.metric_import_payloads SET content = NULL
                WHERE tenant_id = {claim.TenantId} AND batch_id = {claim.BatchId}
                """, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}

public sealed class MetricImportWorker(IServiceScopeFactory scopes, ILogger<MetricImportWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                MetricJobClaim? claim;
                await using (var scope = scopes.CreateAsyncScope())
                    claim = await MetricImportQueue.ClaimAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>(), stoppingToken);
                if (claim is not null && claim.Status == "running") await ProcessAsync(claim, stoppingToken);
                if (claim is null) await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            catch (Exception exception)
            {
                logger.LogWarning("Falha ao consultar a fila de importação. Tipo {ErrorType}.", exception.GetType().Name);
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private async Task ProcessAsync(MetricJobClaim claim, CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            var services = scope.ServiceProvider;
            var db = services.GetRequiredService<AppDbContext>();
            var dataScope = services.GetRequiredService<IRequestDataScope>();
            await using (dataScope)
            {
                await dataScope.BeginAsync(claim.TenantId, claim.ActorId, cancellationToken);
                if (!await MetricImportQueue.LockAsync(db, claim, cancellationToken)) return;
                if (claim.Kind == "validate")
                    await services.GetRequiredService<MetricValidationProcessor>().ProcessAsync(claim.TenantId, claim.BatchId, claim.ActorId, claim.JobId, cancellationToken);
                else
                    await services.GetRequiredService<MetricImportProcessor>().ProcessAsync(claim.TenantId, claim.BatchId, claim.ActorId, claim.JobId, cancellationToken);
                await MetricImportQueue.CompleteAsync(db, claim, cancellationToken);
                await dataScope.CommitAsync(cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            var failure = exception switch
            {
                MetricImportConflictException conflict => $"value_conflict:{conflict.RowNumber}",
                MetricValidationException or InvalidDataException or System.Text.DecoderFallbackException => "invalid_file",
                UnauthorizedAccessException => "permission_revoked",
                _ => "processing_error"
            };
            var retry = exception is not (MetricImportConflictException or UnauthorizedAccessException or MetricValidationException or InvalidDataException or System.Text.DecoderFallbackException);
            await using var scope = scopes.CreateAsyncScope();
            await MetricImportQueue.FailAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>(), claim, failure, retry, cancellationToken);
            logger.LogWarning("Importação {JobId} falhou com código {Failure}.", claim.JobId, failure);
        }
    }
}
