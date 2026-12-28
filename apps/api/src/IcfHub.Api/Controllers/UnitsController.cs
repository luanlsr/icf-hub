using System.ComponentModel.DataAnnotations;
using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace IcfHub.Api.Controllers;

[ApiController]
[Route("api/v1/tenants/{tenantId:guid}/units")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class UnitsController(AppDbContext db, AccessService access, AuditService audit, ICurrentUserContext currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UnitResponse>>> List(Guid tenantId, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated) return Unauthorized();
        try
        {
            var membership = await access.RequireMembershipAsync(tenantId, currentUser.UserId, cancellationToken);
            var units = await db.BusinessUnits.Where(unit => unit.TenantId == tenantId)
                .OrderBy(unit => unit.Name).ThenBy(unit => unit.Id).ToListAsync(cancellationToken);
            var visible = units.Where(unit => AccessPolicy.CanAccessUnit(membership, unit.Id));
            return visible.Select(unit => new UnitResponse(unit.Id, unit.Name, unit.Location, unit.Owner)).ToList();
        }
        catch (UnauthorizedAccessException) { return StatusCode(StatusCodes.Status403Forbidden); }
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<UnitResponse>> Create(Guid tenantId, UnitSetupRequest request, CancellationToken cancellationToken)
    {
        if (!await CanManageAsync(tenantId, cancellationToken)) return StatusCode(403);
        if (string.IsNullOrWhiteSpace(request.Name)) return ValidationProblem("Informe o nome da filial.");

        var unit = new BusinessUnit(Guid.NewGuid(), tenantId, request.Name.Trim(), request.Location?.Trim() ?? "", request.Owner?.Trim() ?? "");
        db.BusinessUnits.Add(unit);
        var result = await SaveAsync(unit, "unit.created", cancellationToken);
        return result is null ? CreatedAtAction(nameof(List), new { tenantId }, ToResponse(unit)) : result;
    }

    [Authorize]
    [HttpPut("{unitId:guid}")]
    public async Task<ActionResult<UnitResponse>> Update(Guid tenantId, Guid unitId, UnitSetupRequest request, CancellationToken cancellationToken)
    {
        if (!await CanManageAsync(tenantId, cancellationToken)) return StatusCode(403);
        if (string.IsNullOrWhiteSpace(request.Name)) return ValidationProblem("Informe o nome da filial.");

        var unit = await db.BusinessUnits.SingleOrDefaultAsync(item => item.TenantId == tenantId && item.Id == unitId, cancellationToken);
        if (unit is null) return NotFound();
        unit.Configure(request.Name.Trim(), request.Location?.Trim() ?? "", request.Owner?.Trim() ?? "");
        var result = await SaveAsync(unit, "unit.updated", cancellationToken);
        return result is null ? ToResponse(unit) : result;
    }

    private async Task<bool> CanManageAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        try
        {
            await access.RequireTenantManagerAsync(tenantId, currentUser.UserId, cancellationToken);
            return true;
        }
        catch (UnauthorizedAccessException) { return false; }
    }

    private async Task<ConflictObjectResult?> SaveAsync(BusinessUnit unit, string action, CancellationToken cancellationToken)
    {
        try
        {
            var context = new AuditRequestContext(HttpContext.Connection.RemoteIpAddress?.ToString(),
                Request.Headers.UserAgent.ToString(), HttpContext.TraceIdentifier);
            await audit.RecordAsync(unit.TenantId, currentUser.UserId, action, "unit", unit.Id.ToString(), context, null, cancellationToken);
            return null;
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_business_units_TenantId_Name" })
        {
            return Conflict(new ProblemDetails { Title = "Já existe uma filial com esse nome." });
        }
    }

    private static UnitResponse ToResponse(BusinessUnit unit) => new(unit.Id, unit.Name, unit.Location, unit.Owner);
}

public sealed record UnitResponse(Guid Id, string Name, string Location, string Owner);
public sealed record UnitSetupRequest([Required, MaxLength(120)] string Name, [MaxLength(160)] string? Location, [MaxLength(160)] string? Owner);
