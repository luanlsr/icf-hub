using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

namespace IcfHub.Api.Controllers;

[ApiController]
[Route("api/v1/tenants/{tenantId:guid}/access")]
public sealed class AccessController(AppDbContext db, AccessService access, AuditService audit, ICurrentUserContext currentUser) : ControllerBase
{
    [Authorize]
    [InvitationAcceptance]
    [EnableRateLimiting("auth-login")]
    [HttpPost("invitations/{invitationId:guid}/accept")]
    public async Task<IActionResult> AcceptInvitation(Guid tenantId, Guid invitationId,
        [FromServices] InvitationService invitations, CancellationToken cancellationToken)
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (!User.HasClaim(HubPrincipalFactory.ConfirmedEmailClaim, "true") || string.IsNullOrWhiteSpace(email))
            return StatusCode(403);
        var result = await invitations.AcceptAsync(tenantId, invitationId, currentUser.UserId, email, RequestAuditContext(), cancellationToken);
        return result switch
        {
            InvitationAcceptanceResult.Accepted or InvitationAcceptanceResult.AlreadyAccepted => NoContent(),
            InvitationAcceptanceResult.Missing => NotFound(),
            InvitationAcceptanceResult.Denied => StatusCode(403),
            InvitationAcceptanceResult.Expired or InvitationAcceptanceResult.Revoked => StatusCode(410),
            InvitationAcceptanceResult.Conflict => Conflict(new { message = "A associação ou o convite já possui outro estado. Solicite revisão ao administrador." }),
            _ => ValidationProblem("O convite não possui role ou escopos válidos.")
        };
    }

    [HttpPost("members/{userId:guid}/suspend")]
    public Task<IActionResult> SuspendMember(Guid tenantId, Guid userId, CancellationToken cancellationToken) =>
        ChangeMemberStatus(tenantId, userId, MembershipStatus.Suspended, cancellationToken);

    [HttpPost("members/{userId:guid}/activate")]
    public Task<IActionResult> ActivateMember(Guid tenantId, Guid userId, CancellationToken cancellationToken) =>
        ChangeMemberStatus(tenantId, userId, MembershipStatus.Active, cancellationToken);

    [HttpDelete("members/{userId:guid}")]
    public Task<IActionResult> RemoveMember(Guid tenantId, Guid userId, CancellationToken cancellationToken) =>
        ChangeMemberStatus(tenantId, userId, MembershipStatus.Revoked, cancellationToken);

    private async Task<IActionResult> ChangeMemberStatus(Guid tenantId, Guid userId, MembershipStatus status, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated) return Unauthorized();
        try
        {
            await access.RequireTenantManagerAsync(tenantId, currentUser.UserId, cancellationToken);
            if (userId == currentUser.UserId) return StatusCode(403);
            var membership = await db.Memberships.FromSqlInterpolated(
                $"""SELECT * FROM public.memberships WHERE "TenantId" = {tenantId} AND "UserId" = {userId} FOR UPDATE""")
                .SingleOrDefaultAsync(cancellationToken);
            if (membership is null) return NotFound();
            if (membership.Role == MembershipRole.Owner) return StatusCode(403);
            if (membership.Status == status) return NoContent();
            if (membership.Status == MembershipStatus.Revoked)
                return Conflict(new ProblemDetails { Title = "O acesso deste membro foi revogado." });
            string action;
            switch (status)
            {
                case MembershipStatus.Active: membership.Activate(); action = "member.activated"; break;
                case MembershipStatus.Suspended: membership.Suspend(); action = "member.suspended"; break;
                default: membership.Revoke(); action = "member.revoked"; break;
            }
            await audit.RecordAsync(tenantId, currentUser.UserId, action, "membership", userId.ToString(), RequestAuditContext(), null, cancellationToken);
            return NoContent();
        }
        catch (UnauthorizedAccessException) { return StatusCode(StatusCodes.Status403Forbidden); }
    }

    [HttpGet("members")]
    public async Task<ActionResult<IReadOnlyList<MemberResponse>>> ListMembers(Guid tenantId, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated) return Unauthorized();
        try
        {
            await access.RequireTenantManagerAsync(tenantId, currentUser.UserId, cancellationToken);
            var members = await db.Memberships.AsNoTracking()
                .Include(item => item.UnitScopes)
                .Where(item => item.TenantId == tenantId)
                .Join(db.Users.AsNoTracking(), membership => membership.UserId, user => user.Id,
                    (membership, user) => new MemberResponse(
                        membership.UserId,
                        user.DisplayName,
                        user.Email,
                        membership.Role.ToString(),
                        membership.Status.ToString(),
                        membership.UnitScopes.Select(scope => scope.UnitId).ToArray()))
                .ToListAsync(cancellationToken);
            return members;
        }
        catch (UnauthorizedAccessException) { return StatusCode(StatusCodes.Status403Forbidden); }
    }

    [HttpGet("invitations")]
    public async Task<ActionResult<IReadOnlyList<InvitationResponse>>> ListInvitations(Guid tenantId, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated) return Unauthorized();
        try
        {
            await access.RequireTenantManagerAsync(tenantId, currentUser.UserId, cancellationToken);
            var invitations = await db.AccessInvitations.Include(item => item.UnitScopes)
                .Where(item => item.TenantId == tenantId).ToListAsync(cancellationToken);
            return invitations.Select(item => new InvitationResponse(item.Id, item.Email, item.Role.ToString(), item.ExpiresAt, item.UnitScopes.Select(scope => scope.UnitId).ToArray(), item.AcceptedAt, item.AcceptedByUserId, item.RevokedAt, item.RevokedByUserId, item.RevocationReason)).ToList();
        }
        catch (UnauthorizedAccessException) { return StatusCode(StatusCodes.Status403Forbidden); }
    }

    [HttpPost("invitations")]
    public async Task<ActionResult<InvitationResponse>> CreateInvitation(Guid tenantId, CreateInvitationRequest request, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated) return Unauthorized();
        try
        {
            await access.RequireTenantManagerAsync(tenantId, currentUser.UserId, cancellationToken);
            if (!Enum.TryParse<MembershipRole>(request.Role, true, out var role) || !Enum.IsDefined(role) || role is MembershipRole.Owner or MembershipRole.Support)
                return ValidationProblem("A role informada não pode ser usada em um convite.");
            if (!request.ExpiresAt.HasValue || request.ExpiresAt.Value <= DateTimeOffset.UtcNow)
                return ValidationProblem("O convite precisa ter validade futura.");
            var unitIds = request.UnitIds.Distinct().ToArray();
            var allowedUnits = await db.BusinessUnits.Where(item => item.TenantId == tenantId).Select(item => item.Id).ToListAsync(cancellationToken);
            if (unitIds.Length == 0 || unitIds.Any(id => !allowedUnits.Contains(id)))
                return ValidationProblem("Selecione filiais válidas desta empresa.");
            if (role is MembershipRole.Administrator or MembershipRole.Manager && unitIds.Length != allowedUnits.Count)
                return ValidationProblem("Esta role possui visão global: selecione todas as filiais.");

            var invitation = new AccessInvitation(Guid.NewGuid(), tenantId, request.Email.Trim(), role, request.ExpiresAt.Value);
            foreach (var unitId in request.UnitIds.Distinct())
                invitation.UnitScopes.Add(new InvitationUnitScope(invitation.Id, tenantId, unitId));
            db.AccessInvitations.Add(invitation);
            await db.SaveChangesAsync(cancellationToken);
            await audit.RecordAsync(tenantId, currentUser.UserId, "access.invitation_created", "invitation", invitation.Id.ToString(), RequestAuditContext(), JsonSerializer.Serialize(new { invitation.Email, Role = invitation.Role.ToString() }), cancellationToken);
            return Created($"/api/v1/tenants/{tenantId}/access/invitations/{invitation.Id}", new InvitationResponse(invitation.Id, invitation.Email, invitation.Role.ToString(), invitation.ExpiresAt, invitation.UnitScopes.Select(scope => scope.UnitId).ToArray()));
        }
        catch (UnauthorizedAccessException) { return StatusCode(StatusCodes.Status403Forbidden); }
    }

    [HttpPost("invitations/{invitationId:guid}/revoke")]
    public async Task<IActionResult> RevokeInvitation(Guid tenantId, Guid invitationId, RevokeInvitationRequest request,
        [FromServices] InvitationService invitations, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated) return Unauthorized();
        try
        {
            await access.RequireTenantManagerAsync(tenantId, currentUser.UserId, cancellationToken);
            if (string.IsNullOrWhiteSpace(request.Reason) || request.Reason.Trim().Length > 1000)
                return ValidationProblem("Informe uma justificativa de até 1000 caracteres.");
            var result = await invitations.RevokeAsync(tenantId, invitationId, currentUser.UserId, request.Reason.Trim(), RequestAuditContext(), cancellationToken);
            return result switch
            {
                InvitationRevocationResult.Revoked or InvitationRevocationResult.AlreadyRevoked => NoContent(),
                InvitationRevocationResult.Missing => NotFound(),
                InvitationRevocationResult.AlreadyAccepted => Conflict(new { message = "Um convite aceito não pode ser revogado; suspenda a associação ativa se necessário." }),
                _ => Conflict()
            };
        }
        catch (UnauthorizedAccessException) { return StatusCode(StatusCodes.Status403Forbidden); }
    }

    [HttpPost("support-grants")]
    public async Task<ActionResult<SupportGrantResponse>> GrantSupport(Guid tenantId, CreateSupportGrantRequest request, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated) return Unauthorized();
        try
        {
            await access.RequireTenantManagerAsync(tenantId, currentUser.UserId, cancellationToken);
            if (string.IsNullOrWhiteSpace(request.Reason) || string.IsNullOrWhiteSpace(request.Scope) || request.ExpiresAt <= DateTimeOffset.UtcNow)
                return ValidationProblem("Justificativa, escopo e validade futura são obrigatórios.");
            var grant = new SupportAccessGrant(Guid.NewGuid(), tenantId, currentUser.UserId, request.Reason.Trim(), request.Scope.Trim(), request.ExpiresAt);
            db.SupportAccessGrants.Add(grant);
            await db.SaveChangesAsync(cancellationToken);
            await audit.RecordAsync(tenantId, currentUser.UserId, "support.granted", "support_grant", grant.Id.ToString(), RequestAuditContext(), null, cancellationToken);
            return Ok(new SupportGrantResponse(grant.Id, grant.Reason, grant.Scope, grant.ExpiresAt, grant.IsActive(DateTimeOffset.UtcNow)));
        }
        catch (UnauthorizedAccessException) { return StatusCode(StatusCodes.Status403Forbidden); }
    }

    [HttpGet("support-grants")]
    public async Task<ActionResult<IReadOnlyList<SupportGrantResponse>>> ListSupportGrants(Guid tenantId, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated) return Unauthorized();
        try
        {
            await access.RequireTenantManagerAsync(tenantId, currentUser.UserId, cancellationToken);
            var now = DateTimeOffset.UtcNow;
            return await db.SupportAccessGrants.AsNoTracking()
                .Where(item => item.TenantId == tenantId)
                .OrderByDescending(item => item.CreatedAt)
                .Select(item => new SupportGrantResponse(item.Id, item.Reason, item.Scope, item.ExpiresAt, item.RevokedAt == null && item.ExpiresAt > now))
                .ToListAsync(cancellationToken);
        }
        catch (UnauthorizedAccessException) { return StatusCode(StatusCodes.Status403Forbidden); }
    }

    [HttpDelete("support-grants/{grantId:guid}")]
    public async Task<IActionResult> RevokeSupport(Guid tenantId, Guid grantId, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated) return Unauthorized();
        try
        {
            await access.RequireTenantManagerAsync(tenantId, currentUser.UserId, cancellationToken);
            var grant = await db.SupportAccessGrants.SingleOrDefaultAsync(item => item.Id == grantId && item.TenantId == tenantId, cancellationToken);
            if (grant is null) return NotFound();
            grant.Revoke();
            await db.SaveChangesAsync(cancellationToken);
            await audit.RecordAsync(tenantId, currentUser.UserId, "support.revoked", "support_grant", grant.Id.ToString(), RequestAuditContext(), null, cancellationToken);
            return NoContent();
        }
        catch (UnauthorizedAccessException) { return StatusCode(StatusCodes.Status403Forbidden); }
    }

    private AuditRequestContext RequestAuditContext() =>
        new(HttpContext.Connection.RemoteIpAddress?.ToString(), Request.Headers.UserAgent.ToString(), HttpContext.TraceIdentifier);
}

public sealed record CreateInvitationRequest([Required, EmailAddress, MaxLength(256)] string Email, [Required] string Role, [Required] Guid[] UnitIds, DateTimeOffset? ExpiresAt);
public sealed record RevokeInvitationRequest([Required, MaxLength(1000)] string Reason);
public sealed record MemberResponse(Guid Id, string Name, string Email, string Role, string Status, Guid[] UnitIds);
public sealed record InvitationResponse(Guid Id, string Email, string Role, DateTimeOffset ExpiresAt, Guid[] UnitIds, DateTimeOffset? AcceptedAt = null, Guid? AcceptedByUserId = null, DateTimeOffset? RevokedAt = null, Guid? RevokedByUserId = null, string? RevocationReason = null);
public sealed record CreateSupportGrantRequest(string Reason, string Scope, DateTimeOffset ExpiresAt);
public sealed record SupportGrantResponse(Guid Id, string Reason, string Scope, DateTimeOffset ExpiresAt, bool Active);
