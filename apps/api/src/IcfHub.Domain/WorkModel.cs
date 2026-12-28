namespace IcfHub.Domain;

public sealed class ServiceOffering : OrganizationRecord
{
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required string Status { get; init; }
}

public sealed class Contract : OrganizationRecord
{
    public int Revision { get; set; } = 1;
    public Guid ClientAccountId { get; init; }
    public required string Number { get; init; }
    public required string Status { get; init; }
    public DateOnly? StartsOn { get; init; }
    public DateOnly? EndsOn { get; init; }
    public Guid? DocumentId { get; init; }
}

public sealed class ContractService : OrganizationRecord
{
    public Guid ContractId { get; init; }
    public Guid ServiceOfferingId { get; init; }
}

public sealed class ClientOnboarding : OrganizationRecord
{
    public Guid ClientAccountId { get; init; }
    public Guid? ContractId { get; init; }
    public Guid? ResponsibleUserId { get; init; }
    public required string Status { get; init; }
    public DateTimeOffset? CompletedAt { get; init; }
}

public sealed class ClientOnboardingStep : OrganizationRecord
{
    public Guid OnboardingId { get; init; }
    public required string Name { get; init; }
    public int Position { get; init; }
    public Guid? ResponsibleUserId { get; init; }
    public DateTimeOffset? DueAt { get; init; }
    public DateTimeOffset? CompletedAt { get; init; }
}

public sealed class Project : OrganizationRecord
{
    public int Revision { get; set; } = 1;
    public Guid? ClientAccountId { get; init; }
    public Guid? ContractId { get; init; }
    public Guid? TeamId { get; init; }
    public required string Title { get; init; }
    public Guid? OwnerUserId { get; init; }
    public required string Status { get; init; }
    public DateOnly? StartsOn { get; init; }
    public DateOnly? DueOn { get; init; }
}

public sealed class Milestone : OrganizationRecord
{
    public Guid ProjectId { get; init; }
    public required string Title { get; init; }
    public DateOnly? DueOn { get; init; }
    public DateTimeOffset? CompletedAt { get; init; }
}

public sealed class WorkTask : OrganizationRecord
{
    public int Revision { get; set; } = 1;
    public Guid? ProjectId { get; init; }
    public Guid? ParentTaskId { get; init; }
    public Guid? MilestoneId { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }
    public required string Status { get; init; }
    public string? Priority { get; init; }
    public Guid? AssigneeUserId { get; init; }
    public DateTimeOffset? DueAt { get; init; }
    public DateTimeOffset? CompletedAt { get; init; }
}

public sealed class WorkChecklistItem : OrganizationRecord
{
    public Guid WorkTaskId { get; init; }
    public required string Text { get; init; }
    public int Position { get; init; }
    public DateTimeOffset? CompletedAt { get; init; }
    public Guid? CompletedByUserId { get; init; }
}

public sealed class WorkTaskComment : OrganizationRecord
{
    public Guid WorkTaskId { get; init; }
    public Guid AuthorUserId { get; init; }
    public required string Body { get; init; }
}

public sealed class WorkTaskChange : OrganizationRecord
{
    public Guid WorkTaskId { get; init; }
    public Guid ActorUserId { get; init; }
    public required string ChangeType { get; init; }
    public string? Changes { get; init; }
}

public sealed class InternalFile : OrganizationRecord
{
    public required string StorageKey { get; init; }
    public required string FileName { get; init; }
    public required string ContentType { get; init; }
    public long SizeBytes { get; init; }
    public Guid UploadedByUserId { get; init; }
}

public sealed class WorkTaskAttachment : OrganizationRecord
{
    public Guid WorkTaskId { get; init; }
    public Guid InternalFileId { get; init; }
    public string? Description { get; init; }
}

public sealed class WorkSharing : OrganizationRecord
{
    public Guid WorkTaskId { get; init; }
    public Guid TenantId { get; init; }
    public Guid SharedByUserId { get; init; }
    public required string Content { get; init; }
    public DateTimeOffset? RevokedAt { get; set; }
}

public sealed class IntelligenceLink : OrganizationRecord
{
    public Guid? WorkTaskId { get; init; }
    public Guid? ProjectId { get; init; }
    public Guid TenantId { get; init; }
    public Guid? UnitId { get; init; }
    public Guid? DiagnosticId { get; init; }
    public Guid? DimensionId { get; init; }
    public Guid? GoalId { get; init; }
    public Guid? ActionPlanId { get; init; }
    public Guid? MetricDefinitionId { get; init; }
    public Guid LinkedByUserId { get; init; }
}
