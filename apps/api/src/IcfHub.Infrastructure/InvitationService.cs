using IcfHub.Application;
using IcfHub.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Infrastructure;

public enum InvitationAcceptanceResult { Accepted, AlreadyAccepted, Missing, Denied, Expired, Revoked, Conflict, Invalid }

public enum InvitationRevocationResult { Revoked, AlreadyRevoked, Missing, AlreadyAccepted }

public sealed class InvitationService(AppDbContext db, AuditService audit, ILookupNormalizer normalizer)
{
    public async Task<InvitationAcceptanceResult> AcceptAsync(Guid tenantId, Guid invitationId, Guid userId,
        string verifiedEmail, AuditRequestContext context, CancellationToken cancellationToken)
    {
        if (db.Database.CurrentTransaction is null) throw new InvalidOperationException("O aceite exige transação de requisição.");
        var lockKey = $"icf:membership:{tenantId}:{userId}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({lockKey}, 0))", cancellationToken);
        var invitation = await db.AccessInvitations.FromSqlInterpolated(
            $"SELECT * FROM access_invitations WHERE \"Id\" = {invitationId} AND \"TenantId\" = {tenantId} FOR UPDATE")
            .SingleOrDefaultAsync(cancellationToken);
        if (invitation is null) return InvitationAcceptanceResult.Missing;
        var membership = await db.Memberships.Include(item => item.UnitScopes)
            .SingleOrDefaultAsync(item => item.TenantId == tenantId && item.UserId == userId, cancellationToken);
        if (invitation.AcceptedAt.HasValue)
            return invitation.AcceptedByUserId == userId && membership?.Status == MembershipStatus.Active
                ? InvitationAcceptanceResult.AlreadyAccepted : InvitationAcceptanceResult.Conflict;
        if (invitation.RevokedAt.HasValue) return InvitationAcceptanceResult.Revoked;
        if (normalizer.NormalizeEmail(invitation.Email) != normalizer.NormalizeEmail(verifiedEmail))
            return InvitationAcceptanceResult.Denied;
        if (invitation.ExpiresAt <= DateTimeOffset.UtcNow) return InvitationAcceptanceResult.Expired;
        if (membership is not null) return InvitationAcceptanceResult.Conflict;
        if (!Enum.IsDefined(invitation.Role) || invitation.Role is MembershipRole.Owner or MembershipRole.Support)
            return InvitationAcceptanceResult.Invalid;
        var unitIds = await db.InvitationUnitScopes.Where(item => item.TenantId == tenantId && item.InvitationId == invitationId)
            .Select(item => item.UnitId).Distinct().ToListAsync(cancellationToken);
        var allUnits = await db.BusinessUnits.Where(item => item.TenantId == tenantId).Select(item => item.Id).ToListAsync(cancellationToken);
        if (unitIds.Count == 0 || unitIds.Any(id => !allUnits.Contains(id))) return InvitationAcceptanceResult.Invalid;
        // Existing policy grants these roles global unit visibility. Never accept a misleading partial scope.
        if (invitation.Role is MembershipRole.Administrator or MembershipRole.Manager && unitIds.Count != allUnits.Count)
            return InvitationAcceptanceResult.Invalid;
        if (!await db.Users.AnyAsync(item => item.Id == userId, cancellationToken))
            db.Users.Add(new UserAccount(userId, verifiedEmail, "Usuário convidado"));
        membership = new Membership(tenantId, userId, invitation.Role);
        foreach (var unitId in unitIds) membership.UnitScopes.Add(new MembershipUnit(tenantId, userId, unitId));
        db.Memberships.Add(membership);
        invitation.Accept(userId, DateTimeOffset.UtcNow);
        await db.SaveChangesAsync(cancellationToken);
        await audit.RecordAsync(tenantId, userId, "access.invitation_accepted", "invitation", invitation.Id.ToString(), context, null, cancellationToken);
        return InvitationAcceptanceResult.Accepted;
    }

    public async Task<InvitationRevocationResult> RevokeAsync(Guid tenantId, Guid invitationId, Guid userId,
        string reason, AuditRequestContext context, CancellationToken cancellationToken)
    {
        if (db.Database.CurrentTransaction is null) throw new InvalidOperationException("A revogação exige transação de requisição.");
        var invitation = await db.AccessInvitations.FromSqlInterpolated(
            $"SELECT * FROM access_invitations WHERE \"Id\" = {invitationId} AND \"TenantId\" = {tenantId} FOR UPDATE")
            .SingleOrDefaultAsync(cancellationToken);
        if (invitation is null) return InvitationRevocationResult.Missing;
        if (invitation.AcceptedAt.HasValue) return InvitationRevocationResult.AlreadyAccepted;
        if (invitation.RevokedAt.HasValue) return InvitationRevocationResult.AlreadyRevoked;

        invitation.Revoke(userId, reason, DateTimeOffset.UtcNow);
        await db.SaveChangesAsync(cancellationToken);
        await audit.RecordAsync(tenantId, userId, "access.invitation_revoked", "invitation", invitation.Id.ToString(),
            context, System.Text.Json.JsonSerializer.Serialize(new { Reason = reason }), cancellationToken);
        return InvitationRevocationResult.Revoked;
    }
}
