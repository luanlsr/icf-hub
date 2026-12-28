using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api;

public static class PortfolioScope
{
    public static async Task<ClientAccount?> Resolve(AppDbContext db, Guid tenant, CancellationToken ct)
    {
        var account = await db.Set<ClientAccount>().AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == tenant, ct);
        if (account is null || account.Status != "active") return null;
        var allowed = (await db.Database.SqlQuery<bool>($"""
            SELECT (hub_management.portfolio_manager({account.OrganizationId}) OR EXISTS (
              SELECT 1 FROM hub_management.consultant_assignments a
              WHERE a."OrganizationId" = {account.OrganizationId} AND a."ClientAccountId" = {account.Id}
                AND a."ConsultantId" = hub_management.portfolio_consultant({account.OrganizationId})
                AND a."StartsAt" <= now() AND (a."EndsAt" IS NULL OR a."EndsAt" > now())
            )) AS "Value"
            """).ToListAsync(ct)).Single();
        return allowed ? account : null;
    }
}
