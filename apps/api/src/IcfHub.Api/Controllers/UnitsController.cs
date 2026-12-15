using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController]
[Route("api/v1/tenants/{tenantId:guid}/units")]
public sealed class UnitsController(AppDbContext db, AccessService access, ICurrentUserContext currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UnitResponse>>> List(Guid tenantId, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated) return Unauthorized();
        try
        {
            var membership = await access.RequireMembershipAsync(tenantId, currentUser.UserId, cancellationToken);
            var units = await db.BusinessUnits.Where(unit => unit.TenantId == tenantId).ToListAsync(cancellationToken);
            var visible = units.Where(unit => AccessPolicy.CanAccessUnit(membership, unit.Id));
            return visible.Select(unit => new UnitResponse(unit.Id, unit.Name, unit.Location, unit.Owner)).ToList();
        }
        catch (UnauthorizedAccessException) { return StatusCode(StatusCodes.Status403Forbidden); }
    }
}

public sealed record UnitResponse(Guid Id, string Name, string Location, string Owner);
