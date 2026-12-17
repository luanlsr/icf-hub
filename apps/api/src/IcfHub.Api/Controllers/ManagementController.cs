using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/management/workspace")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ManagementController(AppDbContext db, ICurrentUserContext currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ManagementWorkspaceResponse>> Get(CancellationToken cancellationToken)
    {
        var workspace = await (
            from membership in db.StaffMemberships
            join organization in db.ManagementOrganizations on membership.OrganizationId equals organization.Id
            join role in db.StaffRoles on new { membership.OrganizationId, Id = membership.RoleId }
                equals new { role.OrganizationId, role.Id }
            where membership.UserId == currentUser.UserId && membership.Status == MembershipStatus.Active
                && organization.Slug == "ilimit"
            select new ManagementWorkspaceResponse(organization.Id, organization.Name, role.Code, role.Name))
            .SingleOrDefaultAsync(cancellationToken);

        return workspace is null ? StatusCode(StatusCodes.Status403Forbidden) : workspace;
    }
}

public sealed record ManagementWorkspaceResponse(Guid OrganizationId, string OrganizationName, string RoleCode, string RoleName);
