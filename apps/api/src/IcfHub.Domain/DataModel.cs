namespace IcfHub.Domain;

public sealed class IntegrationConnection : TenantRecord
{
    public required string Provider { get; init; }
    public required string Status { get; init; }
    public Guid ConnectedByUserId { get; init; }
    public DateTimeOffset? LastSyncAt { get; init; }
}

public sealed class IntegrationCredentialReference : TenantRecord
{
    public Guid IntegrationConnectionId { get; init; }
    public required string SecretReference { get; init; }
    public DateTimeOffset? RotatedAt { get; init; }
}

public sealed class IntegrationAccount : TenantRecord
{
    public Guid IntegrationConnectionId { get; init; }
    public Guid? UnitId { get; init; }
    public required string ExternalAccountId { get; init; }
    public required string DisplayName { get; init; }
}

public sealed class SyncJob : TenantRecord
{
    public Guid IntegrationConnectionId { get; init; }
    public required string IdempotencyKey { get; init; }
    public required string Status { get; init; }
    public int Attempts { get; init; }
    public DateTimeOffset? StartedAt { get; init; }
    public DateTimeOffset? FinishedAt { get; init; }
    public string? Failure { get; init; }
}

public sealed class SourceEvent : TenantRecord
{
    public Guid IntegrationConnectionId { get; init; }
    public Guid? SyncJobId { get; init; }
    public required string ExternalEventId { get; init; }
    public required string Kind { get; init; }
    public string? Payload { get; init; }
    public DateTimeOffset? OccurredAt { get; init; }
}

public sealed class SourceEntity : TenantRecord
{
    public Guid IntegrationAccountId { get; init; }
    public Guid? SourceEventId { get; init; }
    public required string EntityType { get; init; }
    public required string ExternalId { get; init; }
    public string? NormalizedData { get; init; }
}

public sealed class DataImportBatch : TenantRecord
{
    public Guid? UnitId { get; init; }
    public Guid? ClientFileId { get; init; }
    public Guid RequestedByUserId { get; init; }
    public required string Status { get; init; }
    public string? Mapping { get; init; }
    public DateTimeOffset? ConfirmedAt { get; init; }
}

public sealed class DataImportRow : TenantRecord
{
    public Guid DataImportBatchId { get; init; }
    public int RowNumber { get; init; }
    public required string Status { get; init; }
    public string? NormalizedData { get; init; }
    public string? Errors { get; init; }
}

public sealed class MetricDefinition : TenantRecord
{
    public Guid? DimensionId { get; init; }
    public string? DeclaredDimension { get; init; }
    public required string Code { get; init; }
    public required string Name { get; init; }
    public required string Unit { get; init; }
    public string? Description { get; init; }
    public string? FormulaReference { get; init; }
}

public sealed class MetricSnapshot : TenantRecord
{
    public Guid MetricDefinitionId { get; init; }
    public Guid? UnitId { get; init; }
    public Guid? SourceEntityId { get; init; }
    public Guid? DataImportRowId { get; init; }
    public Guid? EnteredByUserId { get; init; }
    public string? SourceLabel { get; init; }
    public decimal Value { get; init; }
    public DateOnly PeriodStart { get; init; }
    public DateOnly PeriodEnd { get; init; }
    public int Version { get; init; }
}
