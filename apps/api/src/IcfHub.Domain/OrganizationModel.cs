namespace IcfHub.Domain;

public sealed class Team : OrganizationRecord
{
    public required string Name { get; init; }
    public required string Description { get; init; }
}

public sealed class TeamMember : OrganizationRecord
{
    public Guid TeamId { get; init; }
    public Guid UserId { get; init; }
}

public sealed class Consultant : OrganizationRecord
{
    public Guid UserId { get; init; }
    public required string DisplayName { get; init; }
    public required string Status { get; init; }
}

public sealed class ClientAccount : OrganizationRecord
{
    public Guid? TenantId { get; init; }
    public required string Name { get; init; }
    public required string Status { get; init; }
}

public sealed class ConsultantAssignment : OrganizationRecord
{
    public Guid ClientAccountId { get; init; }
    public Guid ConsultantId { get; init; }
    public Guid? TeamId { get; init; }
    public Guid AssignedByUserId { get; init; }
    public DateTimeOffset StartsAt { get; init; }
    public DateTimeOffset? EndsAt { get; init; }
    public required string Reason { get; init; }
}

public sealed class CapacityDeclaration : OrganizationRecord
{
    public Guid ConsultantId { get; init; }
    public int ClientLimit { get; init; }
    public DateOnly EffectiveFrom { get; init; }
    public Guid DeclaredByUserId { get; init; }
    public required string Note { get; init; }
}

public sealed class ConsultantMeeting : OrganizationRecord
{
    public Guid ClientAccountId { get; init; }
    public Guid? ConsultantId { get; init; }
    public required string Title { get; init; }
    public DateTimeOffset StartsAt { get; init; }
    public DateTimeOffset? EndsAt { get; init; }
    public required string Status { get; init; }
}

public sealed class MeetingNote : OrganizationRecord
{
    public Guid MeetingId { get; init; }
    public Guid AuthorUserId { get; init; }
    public required string Text { get; init; }
}

public sealed class InternalAuditEvent : OrganizationRecord
{
    public Guid ActorUserId { get; init; }
    public required string Action { get; init; }
    public required string ResourceType { get; init; }
    public Guid? ResourceId { get; init; }
    public string? TraceId { get; init; }
    public string? Changes { get; init; }
}
