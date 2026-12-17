namespace IcfHub.Domain;

public sealed class WorkTemplate : OrganizationRecord
{
    public required string Name { get; init; }
    public required string Kind { get; init; }
}

public sealed class WorkTemplateVersion : OrganizationRecord
{
    public Guid WorkTemplateId { get; init; }
    public int Version { get; init; }
    public string? Definition { get; init; }
    public Guid CreatedByUserId { get; init; }
}

public sealed class Recurrence : OrganizationRecord
{
    public Guid WorkTemplateVersionId { get; init; }
    public required string Timezone { get; init; }
    public required string Schedule { get; init; }
    public DateTimeOffset StartsAt { get; init; }
    public DateTimeOffset? EndsAt { get; init; }
    public required string Status { get; init; }
}

public sealed class RecurrenceOccurrence : OrganizationRecord
{
    public Guid RecurrenceId { get; init; }
    public DateTimeOffset ScheduledAt { get; init; }
    public Guid? ProjectId { get; init; }
    public Guid? WorkTaskId { get; init; }
}

public sealed class AutomationRule : OrganizationRecord
{
    public required string Name { get; init; }
    public int Version { get; init; }
    public required string Trigger { get; init; }
    public string? Conditions { get; init; }
    public string? Actions { get; init; }
    public required string Status { get; init; }
    public Guid? ApprovedByUserId { get; init; }
    public DateTimeOffset? ApprovedAt { get; init; }
}

public sealed class AutomationExecution : OrganizationRecord
{
    public Guid AutomationRuleId { get; init; }
    public required string IdempotencyKey { get; init; }
    public required string Status { get; init; }
    public int Attempts { get; init; }
    public DateTimeOffset? StartedAt { get; init; }
    public DateTimeOffset? FinishedAt { get; init; }
    public string? Failure { get; init; }
}

public sealed class MigrationBatch : OrganizationRecord
{
    public required string Source { get; init; }
    public required string EntityType { get; init; }
    public required string Status { get; init; }
    public string? Mapping { get; init; }
    public Guid? ApprovedByUserId { get; init; }
    public DateTimeOffset? AppliedAt { get; init; }
    public DateTimeOffset? RevertedAt { get; init; }
}

public sealed class MigrationRow : OrganizationRecord
{
    public Guid MigrationBatchId { get; init; }
    public int RowNumber { get; init; }
    public string? ExternalId { get; init; }
    public required string Status { get; init; }
    public string? Errors { get; init; }
    public Guid? LocalId { get; init; }
}

public sealed class ExternalReference : OrganizationRecord
{
    public Guid? MigrationBatchId { get; init; }
    public required string Source { get; init; }
    public required string EntityType { get; init; }
    public required string ExternalId { get; init; }
    public Guid LocalId { get; init; }
}
