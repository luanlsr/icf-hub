namespace IcfHub.Domain;

public sealed class OnboardingProgress : TenantRecord
{
    public Guid? UnitId { get; init; }
    public required string StepKey { get; init; }
    public required string Status { get; init; }
    public Guid? CompletedByUserId { get; init; }
    public DateTimeOffset? CompletedAt { get; init; }
}

public sealed class Diagnostic : TenantRecord
{
    public Guid? UnitId { get; init; }
    public Guid DiagnosticTemplateId { get; init; }
    public required string Status { get; init; }
    public DateOnly PeriodStart { get; init; }
    public DateOnly PeriodEnd { get; init; }
    public Guid StartedByUserId { get; init; }
}

public sealed class DiagnosticAnswer : TenantRecord
{
    public Guid DiagnosticId { get; init; }
    public Guid DiagnosticQuestionId { get; init; }
    public Guid? DiagnosticOptionId { get; init; }
    public string? Response { get; init; }
    public Guid AnsweredByUserId { get; init; }
}

public sealed class DiagnosticEvidence : TenantRecord
{
    public Guid DiagnosticId { get; init; }
    public Guid? DiagnosticAnswerId { get; init; }
    public Guid? ClientFileId { get; init; }
    public required string Description { get; init; }
    public string? SourceLabel { get; init; }
    public DateOnly? PeriodStart { get; init; }
    public DateOnly? PeriodEnd { get; init; }
    public string? AnswerFingerprint { get; init; }
    public Guid? PreviousEvidenceId { get; init; }
    public Guid SubmittedByUserId { get; init; }
}

public sealed class DiagnosticReview : TenantRecord
{
    public Guid DiagnosticId { get; init; }
    public Guid ReviewerUserId { get; init; }
    public required string Status { get; init; }
    public string? Notes { get; init; }
}

public sealed class DiagnosticRun : TenantRecord
{
    public Guid DiagnosticId { get; init; }
    public required string IdempotencyKey { get; init; }
    public required string Status { get; init; }
    public DateTimeOffset? StartedAt { get; init; }
    public DateTimeOffset? CompletedAt { get; init; }
    public string? Failure { get; init; }
}

public sealed class DimensionScore : TenantRecord
{
    public Guid DiagnosticRunId { get; init; }
    public Guid DimensionId { get; init; }
    public decimal? MaturityValue { get; init; }
    public required string DataSufficiency { get; init; }
    public required string Explanation { get; init; }
}

public sealed class Recommendation : TenantRecord
{
    public Guid DiagnosticRunId { get; init; }
    public Guid? DimensionId { get; init; }
    public required string Title { get; init; }
    public required string Explanation { get; init; }
    public required string Status { get; init; }
}

public sealed class CompletionRequest : TenantRecord
{
    public Guid DiagnosticId { get; init; }
    public Guid? DimensionId { get; init; }
    public Guid RequestedByUserId { get; init; }
    public required string Details { get; init; }
    public required string Status { get; init; }
}

public sealed class AiRun : TenantRecord
{
    public Guid? DiagnosticId { get; init; }
    public Guid RequestedByUserId { get; init; }
    public required string Status { get; init; }
    public string? SourceReferences { get; init; }
    public string? ModelReference { get; init; }
    public DateTimeOffset? CompletedAt { get; init; }
}

public sealed class AiDraft : TenantRecord
{
    public Guid AiRunId { get; init; }
    public required string Kind { get; init; }
    public string? Content { get; init; }
    public Guid? ReviewedByUserId { get; init; }
    public DateTimeOffset? ReviewedAt { get; init; }
    public string? Decision { get; init; }
}
