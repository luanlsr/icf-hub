using IcfHub.Application;
using IcfHub.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api;

public sealed record PrivacyRetentionTarget(Guid TenantId, Guid PolicyId);

public sealed class PrivacyRetentionWorker(IServiceScopeFactory scopes, ILogger<PrivacyRetentionWorker> logger) : BackgroundService
{
    public static async Task<List<PrivacyRetentionTarget>> Discover(AppDbContext db, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        await db.Database.ExecuteSqlRawAsync("SELECT set_config('app.privacy_worker','on',true)", ct);
        var policies = await db.Database.SqlQuery<PrivacyRetentionTarget>($"""
          SELECT DISTINCT ON (tenant_id) tenant_id AS "TenantId", id AS "PolicyId"
          FROM hub_client.privacy_retention WHERE classification = 'unit-export' ORDER BY tenant_id, version DESC
          """).ToListAsync(ct);
        await tx.CommitAsync(ct);
        return policies;
    }

    public async Task<int> Process(PrivacyRetentionTarget target, CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await using var data = scope.ServiceProvider.GetRequiredService<IRequestDataScope>();
        await data.BeginAsync(target.TenantId, Guid.Empty, ct);
        var key = $"privacy:{target.TenantId}:{target.TenantId}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key},0))", ct);
        var policy = (await db.Database.SqlQuery<PolicyRow>($"""
          SELECT id AS "Id", days AS "Days" FROM hub_client.privacy_retention
          WHERE tenant_id = {target.TenantId} AND classification = 'unit-export' ORDER BY version DESC LIMIT 1
          """).ToListAsync(ct)).SingleOrDefault();
        if (policy is null || policy.Id != target.PolicyId) return 0;
        var removed = await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_client.privacy_cases SET result = NULL WHERE tenant_id = {target.TenantId}
            AND kind = 'export' AND result IS NOT NULL AND completed_at < now() - ({policy.Days} * interval '1 day')
          """, ct);
        if (removed > 0)
        {
            await db.Database.ExecuteSqlInterpolatedAsync($"""
              INSERT INTO hub_client.privacy_disposals (id,tenant_id,policy_id,actor_id,removed,mode)
              VALUES ({Guid.NewGuid()},{target.TenantId},{policy.Id},{Guid.Empty},{removed},'scheduled')
              """, ct);
            await scope.ServiceProvider.GetRequiredService<AuditService>().RecordAsync(target.TenantId, Guid.Empty,
                "privacy.retention_scheduled", "retention_policy", policy.Id.ToString(),
                new AuditRequestContext(null, null, null), null, ct);
        }
        await data.CommitAsync(ct);
        return removed;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                List<PrivacyRetentionTarget> targets;
                await using (var scope = scopes.CreateAsyncScope())
                    targets = await Discover(scope.ServiceProvider.GetRequiredService<AppDbContext>(), stoppingToken);
                foreach (var target in targets)
                {
                    try { await Process(target, stoppingToken); }
                    catch (Exception e) when (e is not OperationCanceledException)
                    { logger.LogWarning("Falha na retenção do tenant {TenantId}. Tipo {ErrorType}.", target.TenantId, e.GetType().Name); }
                }
            }
            catch (Exception e) when (e is not OperationCanceledException)
            { logger.LogWarning("Falha na descoberta de retenção. Tipo {ErrorType}.", e.GetType().Name); }
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }
    private sealed record PolicyRow(Guid Id, int Days);
}
