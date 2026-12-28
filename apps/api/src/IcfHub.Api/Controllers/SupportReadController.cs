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
[Route("api/v1/tenants/{tenantId:guid}/support")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class SupportReadController(AppDbContext db, ICurrentUserContext currentUser, AuditService audit) : ControllerBase
{
    [HttpGet("{scope}")]
    [SupportRead]
    public async Task<ActionResult<SupportReadResponse>> Read(Guid tenantId, string scope, CancellationToken cancellationToken)
    {
        if (scope is not ("empresa" or "estrutura")) return StatusCode(403);

        // The role is resolved from the active iLimit membership, never from the request.
        var roleCode = await (
            from membership in db.StaffMemberships
            join organization in db.ManagementOrganizations on membership.OrganizationId equals organization.Id
            join role in db.StaffRoles on new { membership.OrganizationId, Id = membership.RoleId }
                equals new { role.OrganizationId, role.Id }
            where membership.UserId == currentUser.UserId && membership.Status == MembershipStatus.Active
                && organization.Slug == "ilimit"
            select role.Code).SingleOrDefaultAsync(cancellationToken);
        if (!string.Equals(roleCode, "support", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(roleCode, "suporte", StringComparison.OrdinalIgnoreCase)) return StatusCode(403);

        var now = DateTimeOffset.UtcNow;
        var grant = await db.SupportAccessGrants.AsNoTracking()
            .Where(item => item.TenantId == tenantId && item.RevokedAt == null && item.ExpiresAt > now
                && (item.Scope == scope || item.Scope == "empresa"))
            .OrderByDescending(item => item.ExpiresAt).FirstOrDefaultAsync(cancellationToken);
        if (grant is null) return StatusCode(403);

        SupportTenantResponse? company = null;
        if (scope == "empresa")
        {
            company = await db.Tenants.AsNoTracking().Where(item => item.Id == tenantId)
                .Select(item => new SupportTenantResponse(item.Id, item.Name, item.Sector)).SingleOrDefaultAsync(cancellationToken);
            if (company is null) return NotFound();
        }
        var units = await db.BusinessUnits.AsNoTracking().Where(item => item.TenantId == tenantId)
            .OrderBy(item => item.Name).Select(item => new SupportUnitResponse(item.Id, item.Name, item.Location))
            .ToListAsync(cancellationToken);
        var context = new AuditRequestContext(HttpContext.Connection.RemoteIpAddress?.ToString(),
            Request.Headers.UserAgent.ToString(), HttpContext.TraceIdentifier);
        await audit.RecordAsync(tenantId, currentUser.UserId, "support.read", "support_grant", grant.Id.ToString(),
            context, JsonSerializer.Serialize(new { scope }), cancellationToken);
        return new SupportReadResponse(company, units);
    }
}

public sealed record SupportTenantResponse(Guid Id, string Name, string Sector);
public sealed record SupportUnitResponse(Guid Id, string Name, string Location);
public sealed record SupportReadResponse(SupportTenantResponse? Company, IReadOnlyList<SupportUnitResponse> Units);
