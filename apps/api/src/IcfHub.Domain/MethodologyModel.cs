namespace IcfHub.Domain;

public sealed class Segment : DomainRecord
{
    public required string Name { get; init; }
    public string? Description { get; init; }
}

public sealed class Dimension : DomainRecord
{
    public required string Code { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
}

public sealed class MethodologyVersion : DomainRecord
{
    public required string Code { get; init; }
    public required string Status { get; init; }
    public DateTimeOffset? PublishedAt { get; init; }
    public Guid? PublishedByUserId { get; init; }
}

public sealed class MethodologyDimension : DomainRecord
{
    public Guid MethodologyVersionId { get; init; }
    public Guid DimensionId { get; init; }
    public int Position { get; init; }
}

public sealed class DiagnosticTemplate : DomainRecord
{
    public Guid MethodologyVersionId { get; init; }
    public Guid? SegmentId { get; init; }
    public required string Name { get; init; }
    public int Version { get; init; }
    public required string Status { get; init; }
}

public sealed class DiagnosticQuestion : DomainRecord
{
    public Guid DiagnosticTemplateId { get; init; }
    public Guid DimensionId { get; init; }
    public required string Prompt { get; init; }
    public int Position { get; init; }
    public bool EvidenceRequired { get; init; }
}

public sealed class DiagnosticOption : DomainRecord
{
    public Guid DiagnosticQuestionId { get; init; }
    public required string Text { get; init; }
    public int Position { get; init; }
    public decimal? CriterionValue { get; init; }
}

public sealed class MethodologyCriterion : DomainRecord
{
    public Guid MethodologyVersionId { get; init; }
    public Guid? DimensionId { get; init; }
    public required string Code { get; init; }
    public string? Definition { get; init; }
}

public sealed class XpRuleVersion : DomainRecord
{
    public required string Code { get; init; }
    public int Version { get; init; }
    public required string Status { get; init; }
    public int? Points { get; init; }
    public string? Criteria { get; init; }
    public DateTimeOffset? PublishedAt { get; init; }
}

public sealed class XpLevel : DomainRecord
{
    public required string Name { get; init; }
    public int Position { get; init; }
    public long? MinimumXp { get; init; }
}

public sealed class Achievement : DomainRecord
{
    public required string Code { get; init; }
    public required string Name { get; init; }
    public string? Criteria { get; init; }
}

public sealed class SubscriptionPlan : DomainRecord
{
    public required string Code { get; init; }
    public required string Name { get; init; }
}

public sealed class SubscriptionPlanVersion : DomainRecord
{
    public Guid SubscriptionPlanId { get; init; }
    public int Version { get; init; }
    public string? Capabilities { get; init; }
    public DateTimeOffset? PublishedAt { get; init; }
}

public sealed class FeatureFlag : DomainRecord
{
    public required string Key { get; init; }
    public bool Enabled { get; init; }
    public string? Rules { get; init; }
}

public sealed class SystemSetting : DomainRecord
{
    public required string Key { get; init; }
    public string? Value { get; init; }
}
