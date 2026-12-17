namespace IcfHub.Domain;

public abstract class DomainRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}

public abstract class OrganizationRecord : DomainRecord
{
    public required Guid OrganizationId { get; init; }
}

public abstract class TenantRecord : DomainRecord
{
    public required Guid TenantId { get; init; }
}

public sealed class ManagementOrganization : DomainRecord
{
    public required string Slug { get; init; }
    public required string Name { get; init; }
}

public sealed class StaffRole : OrganizationRecord
{
    public required string Code { get; init; }
    public required string Name { get; init; }
}

public sealed class StaffMembership
{
    public required Guid OrganizationId { get; init; }
    public required Guid UserId { get; init; }
    public required Guid RoleId { get; set; }
    public required MembershipStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}
