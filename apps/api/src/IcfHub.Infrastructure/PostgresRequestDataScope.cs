using IcfHub.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace IcfHub.Infrastructure;

// Scoped per request. Transaction-local values cannot leak through connection pooling.
public sealed class PostgresRequestDataScope(AppDbContext db) : IRequestDataScope
{
    private IDbContextTransaction? transaction;

    public async Task BeginAsync(Guid? tenantId, Guid actorUserId, CancellationToken cancellationToken)
    {
        if (transaction is not null) throw new InvalidOperationException("A transação da requisição já foi iniciada.");
        transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        await db.Database.ExecuteSqlRawAsync("""
            DO $guard$ BEGIN
              IF EXISTS (SELECT 1 FROM pg_roles WHERE rolname = current_user AND (rolsuper OR rolbypassrls))
                OR EXISTS (SELECT 1 FROM pg_class c JOIN pg_namespace n ON n.oid = c.relnamespace
                  WHERE n.nspname = 'public' AND c.relname = 'tenants'
                    AND c.relowner = (SELECT oid FROM pg_roles WHERE rolname = current_user)) THEN
                RAISE EXCEPTION 'API runtime requires a non-owner NOSUPERUSER NOBYPASSRLS role' USING ERRCODE = '42501';
              END IF;
            END $guard$;
            """, cancellationToken);
        var tenant = tenantId?.ToString() ?? string.Empty;
        var user = actorUserId.ToString();
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT set_config('app.tenant_id', {tenant}, true), set_config('app.user_id', {user}, true), set_config('app.workspace_discovery', 'off', true), set_config('app.import_worker', 'off', true), set_config('app.diagnostic_worker', 'off', true), set_config('app.ai_worker', 'off', true), set_config('app.privacy_worker', 'off', true), set_config('app.crm_link_hash', '', true)",
            cancellationToken);
    }

    public Task CommitAsync(CancellationToken cancellationToken) =>
        transaction?.CommitAsync(cancellationToken)
        ?? throw new InvalidOperationException("Não existe transação ativa para confirmar.");

    public async ValueTask DisposeAsync()
    {
        if (transaction is null) return;
        // Disposing an uncommitted transaction rolls back business writes and audit together.
        await transaction.DisposeAsync();
        transaction = null;
    }
}
