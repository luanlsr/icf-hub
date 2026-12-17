namespace IcfHub.Domain;

public sealed class ClientFile : TenantRecord
{
    public Guid? UnitId { get; init; }
    public required string StorageKey { get; init; }
    public required string FileName { get; init; }
    public required string ContentType { get; init; }
    public long SizeBytes { get; init; }
    public Guid UploadedByUserId { get; init; }
}

public sealed class Notification : TenantRecord
{
    public Guid RecipientUserId { get; init; }
    public required string Title { get; init; }
    public required string Body { get; init; }
    public DateTimeOffset? ReadAt { get; init; }
}

public sealed class NotificationDelivery : TenantRecord
{
    public Guid NotificationId { get; init; }
    public required string Channel { get; init; }
    public required string Status { get; init; }
    public int Attempts { get; init; }
    public DateTimeOffset? DeliveredAt { get; init; }
    public string? Failure { get; init; }
}

public sealed class PrivacyRequest : TenantRecord
{
    public Guid RequesterUserId { get; init; }
    public required string Kind { get; init; }
    public required string Status { get; init; }
    public required string Details { get; init; }
    public Guid? ReviewedByUserId { get; init; }
    public DateTimeOffset? ResolvedAt { get; init; }
}

public sealed class RetentionPolicy : TenantRecord
{
    public required string Name { get; init; }
    public int Version { get; init; }
    public required string Status { get; init; }
    public string? Rules { get; init; }
    public DateTimeOffset? EffectiveAt { get; init; }
}

public sealed class RetentionRun : TenantRecord
{
    public Guid RetentionPolicyId { get; init; }
    public required string Status { get; init; }
    public string? Preview { get; init; }
    public Guid? ApprovedByUserId { get; init; }
    public DateTimeOffset? ExecutedAt { get; init; }
}

public sealed class SecurityIncident : TenantRecord
{
    public Guid ReportedByUserId { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required string Status { get; init; }
    public DateTimeOffset? ResolvedAt { get; init; }
}
