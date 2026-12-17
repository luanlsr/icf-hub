namespace IcfHub.Domain;

public sealed class Mission : TenantRecord
{
    public required string Name { get; init; }
    public required string Description { get; init; }
    public Guid? ActionItemId { get; init; }
    public string? Criterion { get; init; }
}

public sealed class MissionAssignment : TenantRecord
{
    public Guid MissionId { get; init; }
    public Guid AssigneeUserId { get; init; }
    public Guid? AssignedByUserId { get; init; }
    public DateTimeOffset? DueAt { get; init; }
    public required string Status { get; init; }
}

public sealed class MissionProgress : TenantRecord
{
    public Guid MissionAssignmentId { get; init; }
    public Guid? ClientFileId { get; init; }
    public Guid SubmittedByUserId { get; init; }
    public Guid? ReviewedByUserId { get; init; }
    public required string Status { get; init; }
    public string? Notes { get; init; }
}

public sealed class XpEvent : TenantRecord
{
    public Guid XpRuleVersionId { get; init; }
    public Guid? MissionAssignmentId { get; init; }
    public Guid UserId { get; init; }
    public int Points { get; init; }
    public required string IdempotencyKey { get; init; }
}

public sealed class UserAchievement : TenantRecord
{
    public Guid AchievementId { get; init; }
    public Guid UserId { get; init; }
    public DateTimeOffset AwardedAt { get; init; }
}

public sealed class UserStreak : TenantRecord
{
    public Guid UserId { get; init; }
    public required string Kind { get; init; }
    public int CurrentCount { get; init; }
    public DateOnly? LastActivityOn { get; init; }
}

public sealed class TenantSubscription : TenantRecord
{
    public Guid SubscriptionPlanVersionId { get; init; }
    public required string Status { get; init; }
    public DateTimeOffset StartsAt { get; init; }
    public DateTimeOffset? EndsAt { get; init; }
}

public sealed class SubscriptionRequest : TenantRecord
{
    public Guid? TenantSubscriptionId { get; init; }
    public Guid? RequestedPlanVersionId { get; init; }
    public Guid RequestedByUserId { get; init; }
    public required string Kind { get; init; }
    public required string Status { get; init; }
    public Guid? ReviewedByUserId { get; init; }
    public DateTimeOffset? ReviewedAt { get; init; }
}
