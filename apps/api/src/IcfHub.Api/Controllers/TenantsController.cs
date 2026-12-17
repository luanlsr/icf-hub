using IcfHub.Application;
using IcfHub.Domain;
using Microsoft.AspNetCore.Mvc;

namespace IcfHub.Api.Controllers;

[ApiController]
[Route("api/v1/tenants")]
public sealed class TenantsController(AccessService access, AuditService audit, ICurrentUserContext currentUser) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreateTenantResponse>> Create(CreateTenantRequest request, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated) return Unauthorized();
        try
        {
            var tenant = await access.CreateTenantAsync(currentUser.UserId, request.Email, request.Name, request.Sector, cancellationToken);
            await audit.RecordAsync(tenant.Id, currentUser.UserId, "tenant.created", "tenant", tenant.Id.ToString(), RequestAuditContext(), null, cancellationToken);
            return CreatedAtAction(nameof(Get), new { tenantId = tenant.Id }, new CreateTenantResponse(tenant.Id, tenant.Name, tenant.Sector));
        }
        catch (ArgumentException exception)
        {
            return ValidationProblem(exception.Message);
        }
    }

    [HttpGet("{tenantId:guid}")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<ActionResult<TenantResponse>> Get(Guid tenantId, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated) return Unauthorized();
        try
        {
            var membership = await access.RequireMembershipAsync(tenantId, currentUser.UserId, cancellationToken);
            var tenant = await access.GetTenantAsync(tenantId, cancellationToken);
            return tenant is null ? NotFound() : new TenantResponse(tenant.Id, tenant.Name, tenant.Sector,
                membership.Role.ToString(), AccessPolicy.CanManageTenant(membership));
        }
        catch (UnauthorizedAccessException) { return StatusCode(StatusCodes.Status403Forbidden); }
    }

    private AuditRequestContext RequestAuditContext() =>
        new(HttpContext.Connection.RemoteIpAddress?.ToString(), Request.Headers.UserAgent.ToString(), HttpContext.TraceIdentifier);
}

public sealed record CreateTenantRequest(string Name, string Sector, string Email);
public sealed record CreateTenantResponse(Guid Id, string Name, string Sector);
public sealed record TenantResponse(Guid Id, string Name, string Sector, string Role, bool CanManageAccess);
