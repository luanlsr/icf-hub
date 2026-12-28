using IcfHub.Application;
using IcfHub.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api;

public static class PrivacyDenials
{
    public static async Task Record(IServiceScopeFactory scopes, Guid tenant, Guid actor, string operation, CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await using var data = scope.ServiceProvider.GetRequiredService<IRequestDataScope>();
        await data.BeginAsync(tenant, actor, ct);
        var count = await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_client.privacy_denials (id,tenant_id,actor_id,operation,bucket)
          VALUES ({Guid.NewGuid()},{tenant},{actor},{operation},date_trunc('minute',now()))
          ON CONFLICT (tenant_id,actor_id,operation,bucket) DO NOTHING
          """, ct);
        if (count > 0)
            await scope.ServiceProvider.GetRequiredService<AuditService>().RecordAsync(tenant, actor,
                "security.access_denied", "operation", operation, new AuditRequestContext(null, null, null), null, ct);
        await data.CommitAsync(ct);
    }
}
