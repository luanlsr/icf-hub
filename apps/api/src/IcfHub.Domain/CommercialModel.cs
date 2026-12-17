namespace IcfHub.Domain;

public sealed class ProspectCompany : OrganizationRecord
{
    public required string Name { get; init; }
    public string? Sector { get; init; }
    public string? Source { get; init; }
    public Guid? OwnerUserId { get; init; }
}

public sealed class Contact : OrganizationRecord
{
    public Guid? ProspectCompanyId { get; init; }
    public Guid? ClientAccountId { get; init; }
    public required string Name { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
}

public sealed class Lead : OrganizationRecord
{
    public Guid ProspectCompanyId { get; init; }
    public Guid? ContactId { get; init; }
    public required string Source { get; init; }
    public Guid? OwnerUserId { get; init; }
    public required string Status { get; init; }
}

public sealed class Pipeline : OrganizationRecord
{
    public required string Name { get; init; }
    public string? Description { get; init; }
}

public sealed class PipelineStage : OrganizationRecord
{
    public Guid PipelineId { get; init; }
    public required string Name { get; init; }
    public int Position { get; init; }
    public string? ClosingState { get; init; }
}

public sealed class Opportunity : OrganizationRecord
{
    public Guid? LeadId { get; init; }
    public Guid ProspectCompanyId { get; init; }
    public Guid PipelineId { get; init; }
    public Guid PipelineStageId { get; init; }
    public Guid? OwnerUserId { get; init; }
    public required string Title { get; init; }
    public decimal? Amount { get; init; }
    public string? Currency { get; init; }
    public DateOnly? ExpectedCloseOn { get; init; }
    public DateTimeOffset? ClosedAt { get; init; }
    public string? LossReason { get; init; }
}

public sealed class OpportunityContact : OrganizationRecord
{
    public Guid OpportunityId { get; init; }
    public Guid ContactId { get; init; }
}

public sealed class OpportunityStageChange : OrganizationRecord
{
    public Guid OpportunityId { get; init; }
    public Guid? FromStageId { get; init; }
    public Guid ToStageId { get; init; }
    public Guid ActorUserId { get; init; }
    public string? Reason { get; init; }
}

public sealed class CommercialActivity : OrganizationRecord
{
    public Guid? LeadId { get; init; }
    public Guid? OpportunityId { get; init; }
    public Guid ResponsibleUserId { get; init; }
    public required string Kind { get; init; }
    public required string Subject { get; init; }
    public string? Notes { get; init; }
    public DateTimeOffset? DueAt { get; init; }
    public DateTimeOffset? CompletedAt { get; init; }
}

public sealed class Proposal : OrganizationRecord
{
    public Guid OpportunityId { get; init; }
    public required string Title { get; init; }
    public required string Status { get; init; }
}

public sealed class ProposalVersion : OrganizationRecord
{
    public Guid ProposalId { get; init; }
    public int Version { get; init; }
    public decimal Amount { get; init; }
    public required string Currency { get; init; }
    public Guid? DocumentId { get; init; }
    public Guid AuthorUserId { get; init; }
    public string? Terms { get; init; }
}

public sealed class OpportunityConversion : OrganizationRecord
{
    public Guid OpportunityId { get; init; }
    public Guid ClientAccountId { get; init; }
    public Guid? ContractId { get; init; }
    public Guid? OnboardingId { get; init; }
    public Guid ActorUserId { get; init; }
    public required string IdempotencyKey { get; init; }
}
