using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController]
[Route("api/v1/tenants")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class TenantsController(AppDbContext db, AccessService access, AuditService audit, ICurrentUserContext currentUser) : ControllerBase
{
    [Authorize]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TenantSummary>>> List(CancellationToken cancellationToken) =>
        await ListOwnAsync(cancellationToken);

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<CreateTenantResponse>> Create(CreateTenantRequest request, CancellationToken cancellationToken)
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrWhiteSpace(email) || !User.HasClaim(HubPrincipalFactory.ConfirmedEmailClaim, "true")) return Forbid();
        if (request.Email is not null && !string.Equals(request.Email.Trim(), email, StringComparison.OrdinalIgnoreCase))
            return BadRequest(new ProblemDetails { Title = "Use o e-mail da conta autenticada." });
        try
        {
            var actorKey = $"icfhub-tenant-bootstrap:{currentUser.UserId}";
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"SELECT pg_advisory_xact_lock(hashtextextended({actorKey}, 0))", cancellationToken);
            var existing = await ListOwnAsync(cancellationToken);
            var previous = existing.FirstOrDefault(item => item.Role == nameof(MembershipRole.Owner)
                && string.Equals(item.Name, request.Name.Trim(), StringComparison.OrdinalIgnoreCase)
                && string.Equals(item.Sector, request.Sector.Trim(), StringComparison.OrdinalIgnoreCase));
            if (previous is not null) return Ok(new CreateTenantResponse(previous.Id, previous.Name, previous.Sector));
            if (existing.Count > 0) return Conflict(new ProblemDetails { Title = "Esta conta já tem uma empresa disponível." });

            var tenant = await access.CreateTenantAsync(currentUser.UserId, email, request.Name, request.Sector, cancellationToken);
            await audit.RecordAsync(tenant.Id, currentUser.UserId, "tenant.created", "tenant", tenant.Id.ToString(), RequestAuditContext(), null, cancellationToken);
            return CreatedAtAction(nameof(Get), new { tenantId = tenant.Id }, new CreateTenantResponse(tenant.Id, tenant.Name, tenant.Sector));
        }
        catch (ArgumentException exception)
        {
            return ValidationProblem(exception.Message);
        }
    }

    [HttpGet("{tenantId:guid}")]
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

    [Authorize]
    [HttpGet("{tenantId:guid}/setup")]
    public async Task<ActionResult<TenantSetupResponse>> ReadSetup(Guid tenantId, CancellationToken cancellationToken)
    {
        var tenant = await FindManagedTenantAsync(tenantId, cancellationToken);
        return tenant is null ? StatusCode(403) : SetupResponse(tenant);
    }

    [Authorize]
    [HttpPut("{tenantId:guid}/setup")]
    public async Task<ActionResult<TenantSetupResponse>> Configure(Guid tenantId, TenantSetupRequest request, CancellationToken cancellationToken)
    {
        var tenant = await FindManagedTenantAsync(tenantId, cancellationToken);
        if (tenant is null) return StatusCode(403);
        if (request.Revision != tenant.SetupRevision) return SetupConflict();
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Sector))
            return ValidationProblem("Informe nome e segmento.");

        tenant.Configure(request.Name.Trim(), request.Sector.Trim(),
            string.IsNullOrWhiteSpace(request.Objective) ? null : request.Objective.Trim(), request.EmployeeCount, request.ProductCount);
        return await SaveSetupAsync(tenant, "tenant.setup_updated", cancellationToken);
    }

    [Authorize]
    [HttpPost("{tenantId:guid}/onboarding/advance")]
    public async Task<ActionResult<TenantSetupResponse>> Advance(Guid tenantId, OnboardingAdvanceRequest request, CancellationToken cancellationToken)
    {
        var tenant = await FindManagedTenantAsync(tenantId, cancellationToken);
        if (tenant is null) return StatusCode(403);
        if (request.Revision != tenant.SetupRevision) return SetupConflict();
        if (!tenant.AdvanceOnboarding())
            return Conflict(new ProblemDetails { Title = "Salve os dados básicos antes de avançar ou consulte a etapa atual." });

        return await SaveSetupAsync(tenant, "tenant.onboarding_advanced", cancellationToken);
    }

    private async Task<List<TenantSummary>> ListOwnAsync(CancellationToken cancellationToken)
    {
        await db.Database.ExecuteSqlRawAsync("SELECT set_config('app.workspace_discovery', 'on', true)", cancellationToken);
        var workspaces = await (from membership in db.Memberships.AsNoTracking()
            join tenant in db.Tenants.AsNoTracking() on membership.TenantId equals tenant.Id
            where membership.UserId == currentUser.UserId && membership.Status == MembershipStatus.Active
            orderby tenant.Name, tenant.Id
            select new { tenant.Id, tenant.Name, tenant.Sector, membership.Role }).ToListAsync(cancellationToken);
        await db.Database.ExecuteSqlRawAsync("SELECT set_config('app.workspace_discovery', 'off', true)", cancellationToken);
        return workspaces.Select(item => new TenantSummary(item.Id, item.Name, item.Sector, item.Role.ToString())).ToList();
    }

    private async Task<Tenant?> FindManagedTenantAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        try
        {
            await access.RequireTenantManagerAsync(tenantId, currentUser.UserId, cancellationToken);
            return await access.GetTenantAsync(tenantId, cancellationToken);
        }
        catch (UnauthorizedAccessException) { return null; }
    }

    private async Task<ActionResult<TenantSetupResponse>> SaveSetupAsync(Tenant tenant, string action, CancellationToken cancellationToken)
    {
        try
        {
            await audit.RecordAsync(tenant.Id, currentUser.UserId, action, "tenant", tenant.Id.ToString(),
                RequestAuditContext(), null, cancellationToken);
            return SetupResponse(tenant);
        }
        catch (DbUpdateConcurrencyException) { return SetupConflict(); }
    }

    private ConflictObjectResult SetupConflict() =>
        Conflict(new ProblemDetails { Title = "A configuração foi alterada. Recarregue para consultar os dados atuais." });

    private static TenantSetupResponse SetupResponse(Tenant tenant) =>
        new(tenant.Name, tenant.Sector, tenant.Objective, tenant.EmployeeCount, tenant.ProductCount, tenant.OnboardingStep, tenant.SetupRevision);

    private AuditRequestContext RequestAuditContext() =>
        new(HttpContext.Connection.RemoteIpAddress?.ToString(), Request.Headers.UserAgent.ToString(), HttpContext.TraceIdentifier);
}

public sealed record CreateTenantRequest([Required, MaxLength(160)] string Name, [Required, MaxLength(120)] string Sector, string? Email = null);
public sealed record CreateTenantResponse(Guid Id, string Name, string Sector);
public sealed record TenantResponse(Guid Id, string Name, string Sector, string Role, bool CanManageAccess);
public sealed record TenantSummary(Guid Id, string Name, string Sector, string Role);
public sealed record TenantSetupRequest(
    [Required, MaxLength(160)] string Name, [Required, MaxLength(120)] string Sector,
    [MaxLength(500)] string? Objective, [Range(0, int.MaxValue)] int? EmployeeCount, [Range(0, int.MaxValue)] int? ProductCount,
    [Range(0, int.MaxValue)] int Revision);
public sealed record OnboardingAdvanceRequest([Range(0, int.MaxValue)] int Revision);
public sealed record TenantSetupResponse(string Name, string Sector, string? Objective, int? EmployeeCount, int? ProductCount, int Step, int Revision);
