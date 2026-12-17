namespace IcfHub.Domain;

public sealed class Goal : TenantRecord
{
    public Guid? UnitId { get; init; }
    public Guid? DiagnosticId { get; init; }
    public Guid? MetricDefinitionId { get; init; }
    public Guid? DimensionId { get; init; }
    public required string Title { get; init; }
    public decimal? TargetValue { get; init; }
    public DateOnly PeriodStart { get; init; }
    public DateOnly? DueOn { get; init; }
    public Guid? ResponsibleUserId { get; init; }
    public required string Status { get; init; }
}

public sealed class GoalProgress : TenantRecord
{
    public Guid GoalId { get; init; }
    public Guid? MetricSnapshotId { get; init; }
    public decimal Value { get; init; }
    public DateOnly ObservedOn { get; init; }
    public Guid RecordedByUserId { get; init; }
}

public sealed class ActionPlan : TenantRecord
{
    public Guid? UnitId { get; init; }
    public Guid? DiagnosticId { get; init; }
    public Guid? GoalId { get; init; }
    public required string Title { get; init; }
    public required string Status { get; init; }
    public Guid? OwnerUserId { get; init; }
}

public sealed class ActionItem : TenantRecord
{
    public Guid ActionPlanId { get; init; }
    public Guid? DimensionId { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }
    public string? Priority { get; init; }
    public required string Status { get; init; }
    public Guid? AssigneeUserId { get; init; }
    public DateTimeOffset? DueAt { get; init; }
    public DateTimeOffset? CompletedAt { get; init; }
}

public sealed class ActionEvidence : TenantRecord
{
    public Guid ActionItemId { get; init; }
    public Guid? ClientFileId { get; init; }
    public required string Description { get; init; }
    public Guid SubmittedByUserId { get; init; }
}

public sealed class ActionChange : TenantRecord
{
    public Guid ActionItemId { get; init; }
    public Guid ActorUserId { get; init; }
    public required string ChangeType { get; init; }
    public string? Changes { get; init; }
}

public sealed class ClientComment : TenantRecord
{
    public Guid? ActionItemId { get; init; }
    public Guid? GoalId { get; init; }
    public Guid AuthorUserId { get; init; }
    public required string Body { get; init; }
}

public sealed class AlertRule : TenantRecord
{
    public required string Name { get; init; }
    public required string Status { get; init; }
    public string? Condition { get; init; }
}

public sealed class Alert : TenantRecord
{
    public Guid? AlertRuleId { get; init; }
    public Guid? ActionItemId { get; init; }
    public Guid? UnitId { get; init; }
    public required string Status { get; init; }
    public required string Severity { get; init; }
    public required string Title { get; init; }
    public DateTimeOffset? ResolvedAt { get; init; }
}

public sealed class SupportRequest : TenantRecord
{
    public Guid? UnitId { get; init; }
    public Guid? DiagnosticId { get; init; }
    public Guid? ImprovementPriorityId { get; init; }
    public Guid RequestedByUserId { get; init; }
    public required string Title { get; init; }
    public required string Status { get; init; }
    public string? Context { get; init; }
}

public sealed class SupportRequestMessage : TenantRecord
{
    public Guid SupportRequestId { get; init; }
    public Guid AuthorUserId { get; init; }
    public required string Body { get; init; }
}
