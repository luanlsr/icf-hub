namespace IcfHub.Domain;

public sealed class ClientProfile : TenantRecord
{
    public Guid? SegmentId { get; init; }
    public string? Objective { get; init; }
    public string? OperationalContext { get; init; }
}

public sealed class ClientProduct : TenantRecord
{
    public Guid? UnitId { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public required string Status { get; init; }
}

public sealed class ClientEmployee : TenantRecord
{
    public Guid? UnitId { get; init; }
    public Guid? UserId { get; init; }
    public required string DisplayName { get; init; }
    public string? JobTitle { get; init; }
    public required string Status { get; init; }
}

public sealed class ImprovementPriority : TenantRecord
{
    public Guid? DiagnosticRunId { get; init; }
    public Guid? MetricSnapshotId { get; init; }
    public Guid? RecommendationId { get; init; }
    public Guid? DimensionId { get; init; }
    public Guid? UnitId { get; init; }
    public required string Title { get; init; }
    public required string Explanation { get; init; }
    public required string Status { get; init; }
}

public sealed class DataProcessingRecord : TenantRecord
{
    public required string Purpose { get; init; }
    public string? LegalBasis { get; init; }
    public required string DataClassification { get; init; }
    public required string ApprovalStatus { get; init; }
    public Guid? ApprovedByUserId { get; init; }
    public DateTimeOffset? ApprovedAt { get; init; }
}

public sealed class StaffCapability : DomainRecord
{
    public required string Code { get; init; }
    public required string Name { get; init; }
}

public sealed class StaffRoleCapability : OrganizationRecord
{
    public Guid StaffRoleId { get; init; }
    public Guid StaffCapabilityId { get; init; }
}

public sealed class PortfolioHealthRecord : OrganizationRecord
{
    public Guid ClientAccountId { get; init; }
    public Guid RecordedByUserId { get; init; }
    public required string Assessment { get; init; }
    public required string Rationale { get; init; }
    public DateOnly AssessedOn { get; init; }
}
