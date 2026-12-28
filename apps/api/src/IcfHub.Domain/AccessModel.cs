namespace IcfHub.Domain;

public enum MembershipRole
{
    Owner,
    Administrator,
    Manager,
    Analyst,
    Viewer,
    Support
}

public enum MembershipStatus
{
    Active,
    Suspended,
    Revoked
}

public sealed class Tenant
{
    private Tenant() { }

    public Tenant(Guid id, string name, string sector)
    {
        Id = id;
        Name = name;
        Sector = sector;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Sector { get; private set; } = string.Empty;
    public string? Objective { get; private set; }
    public int? EmployeeCount { get; private set; }
    public int? ProductCount { get; private set; }
    public int OnboardingStep { get; private set; }
    public int SetupRevision { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public ICollection<BusinessUnit> Units { get; private set; } = new List<BusinessUnit>();
    public ICollection<Membership> Memberships { get; private set; } = new List<Membership>();

    public void Configure(string name, string sector, string? objective, int? employeeCount, int? productCount)
    {
        Name = name;
        Sector = sector;
        Objective = objective;
        EmployeeCount = employeeCount;
        ProductCount = productCount;
        OnboardingStep = Math.Max(1, OnboardingStep);
        SetupRevision++;
    }

    public bool AdvanceOnboarding()
    {
        if (OnboardingStep is not (1 or 2)) return false;
        OnboardingStep++;
        SetupRevision++;
        return true;
    }
}

public sealed class UserAccount
{
    private UserAccount() { }

    public UserAccount(Guid id, string email, string displayName)
    {
        Id = id;
        Email = email;
        DisplayName = displayName;
    }

    public Guid Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string DisplayName { get; private set; } = string.Empty;
}

public sealed class Membership
{
    private Membership() { }

    public Membership(Guid tenantId, Guid userId, MembershipRole role, MembershipStatus status = MembershipStatus.Active)
    {
        TenantId = tenantId;
        UserId = userId;
        Role = role;
        Status = status;
    }

    public Guid TenantId { get; private set; }
    public Guid UserId { get; private set; }
    public MembershipRole Role { get; private set; }
    public MembershipStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public ICollection<MembershipUnit> UnitScopes { get; private set; } = new List<MembershipUnit>();

    public void Suspend() => Status = MembershipStatus.Suspended;
    public void Activate() => Status = MembershipStatus.Active;
    public void Revoke() => Status = MembershipStatus.Revoked;
}

public sealed class BusinessUnit
{
    private BusinessUnit() { }

    public BusinessUnit(Guid id, Guid tenantId, string name, string location, string owner)
    {
        Id = id;
        TenantId = tenantId;
        Name = name;
        Location = location;
        Owner = owner;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Location { get; private set; } = string.Empty;
    public string Owner { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    public void Configure(string name, string location, string owner)
    {
        Name = name;
        Location = location;
        Owner = owner;
    }
}

public sealed class MembershipUnit
{
    private MembershipUnit() { }

    public MembershipUnit(Guid tenantId, Guid userId, Guid unitId)
    {
        TenantId = tenantId;
        UserId = userId;
        UnitId = unitId;
    }

    public Guid TenantId { get; private set; }
    public Guid UserId { get; private set; }
    public Guid UnitId { get; private set; }
}

public sealed class AccessInvitation
{
    private AccessInvitation() { }

    public AccessInvitation(Guid id, Guid tenantId, string email, MembershipRole role, DateTimeOffset expiresAt)
    {
        Id = id;
        TenantId = tenantId;
        Email = email;
        Role = role;
        ExpiresAt = expiresAt;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public MembershipRole Role { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public ICollection<InvitationUnitScope> UnitScopes { get; private set; } = new List<InvitationUnitScope>();
    public Guid? AcceptedByUserId { get; private set; }
    public DateTimeOffset? AcceptedAt { get; private set; }
    public Guid? RevokedByUserId { get; private set; }
    public DateTimeOffset? RevokedAt { get; private set; }
    public string? RevocationReason { get; private set; }
    public void Accept(Guid userId, DateTimeOffset now)
    {
        if (AcceptedAt.HasValue) throw new InvalidOperationException("O convite já foi aceito.");
        AcceptedByUserId = userId;
        AcceptedAt = now;
    }

    public void Revoke(Guid userId, string reason, DateTimeOffset now)
    {
        if (AcceptedAt.HasValue) throw new InvalidOperationException("Um convite aceito não pode ser revogado.");
        if (RevokedAt.HasValue) throw new InvalidOperationException("O convite já foi revogado.");
        RevokedByUserId = userId;
        RevokedAt = now;
        RevocationReason = reason;
    }
}

public sealed class InvitationUnitScope
{
    private InvitationUnitScope() { }

    public InvitationUnitScope(Guid invitationId, Guid tenantId, Guid unitId)
    {
        InvitationId = invitationId;
        TenantId = tenantId;
        UnitId = unitId;
    }

    public Guid InvitationId { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid UnitId { get; private set; }
}

public sealed class SupportAccessGrant
{
    private SupportAccessGrant() { }

    public SupportAccessGrant(Guid id, Guid tenantId, Guid grantedByUserId, string reason, string scope, DateTimeOffset expiresAt)
    {
        Id = id;
        TenantId = tenantId;
        GrantedByUserId = grantedByUserId;
        Reason = reason;
        Scope = scope;
        ExpiresAt = expiresAt;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid GrantedByUserId { get; private set; }
    public string Reason { get; private set; } = string.Empty;
    public string Scope { get; private set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? RevokedAt { get; private set; }

    public void Revoke() => RevokedAt = DateTimeOffset.UtcNow;
    public bool IsActive(DateTimeOffset now) => RevokedAt is null && ExpiresAt > now;
}

public sealed class AuditEntry
{
    private AuditEntry() { }

    public AuditEntry(Guid id, Guid tenantId, Guid actorUserId, string action, string resourceType, string? resourceId,
        string? ipAddress, string? userAgent, string? traceId, string? metadataJson)
    {
        Id = id;
        TenantId = tenantId;
        ActorUserId = actorUserId;
        Action = action;
        ResourceType = resourceType;
        ResourceId = resourceId;
        IpAddress = ipAddress;
        UserAgent = userAgent;
        TraceId = traceId;
        MetadataJson = metadataJson;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid ActorUserId { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public string ResourceType { get; private set; } = string.Empty;
    public string? ResourceId { get; private set; }
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }
    public string? TraceId { get; private set; }
    public string? MetadataJson { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
}

public static class AccessPolicy
{
    public static bool CanManageTenant(Membership membership) =>
        membership.Status == MembershipStatus.Active &&
        membership.Role is MembershipRole.Owner or MembershipRole.Administrator;

    public static bool CanManageMembers(Membership membership) => CanManageTenant(membership);

    public static bool CanAccessUnit(Membership membership, Guid unitId)
    {
        if (membership.Status != MembershipStatus.Active) return false;
        if (membership.Role is MembershipRole.Owner or MembershipRole.Administrator or MembershipRole.Manager) return true;
        return membership.UnitScopes.Any(scope => scope.UnitId == unitId);
    }
}
