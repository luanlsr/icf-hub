using IcfHub.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IcfHub.Infrastructure;

internal static class BusinessDomainMapping
{
    public static void Configure(ModelBuilder model)
    {
        ConfigureOrganizationModel(model);
        ConfigureCommercialModel(model);
        ConfigureWorkModel(model);
        ConfigureAutomationModel(model);
        ConfigureMethodologyModel(model);
        ConfigureIntelligenceModel(model);
        ConfigureDataModel(model);
        ConfigureExecutionModel(model);
        ConfigureEngagementModel(model);
        ConfigureGovernanceModel(model);
        ConfigureBusinessStructure(model);
    }

    private static void ConfigureBusinessStructure(ModelBuilder model)
    {
        Client<ClientProfile>(model, "client_profiles", entity =>
        {
            entity.HasIndex(item => item.TenantId).IsUnique();
            entity.HasOne<Segment>().WithMany().HasForeignKey(item => item.SegmentId).OnDelete(DeleteBehavior.Restrict);
        });
        Client<ClientProduct>(model, "client_products", entity =>
        {
            entity.Property(item => item.Name).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(80);
            entity.HasOne<BusinessUnit>().WithMany().HasForeignKey(item => new { item.TenantId, item.UnitId })
                .HasPrincipalKey(item => new { item.TenantId, item.Id }).OnDelete(DeleteBehavior.Restrict);
        });
        Client<ClientEmployee>(model, "client_employees", entity =>
        {
            entity.Property(item => item.DisplayName).HasMaxLength(160);
            entity.Property(item => item.JobTitle).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(80);
            entity.HasOne<BusinessUnit>().WithMany().HasForeignKey(item => new { item.TenantId, item.UnitId })
                .HasPrincipalKey(item => new { item.TenantId, item.Id }).OnDelete(DeleteBehavior.Restrict);
        });
        Client<ImprovementPriority>(model, "improvement_priorities", entity =>
        {
            entity.Property(item => item.Title).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(80);
            entity.HasOne<DiagnosticRun>().WithMany().HasForeignKey(item => new { item.TenantId, item.DiagnosticRunId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<MetricSnapshot>().WithMany().HasForeignKey(item => new { item.TenantId, item.MetricSnapshotId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Recommendation>().WithMany().HasForeignKey(item => new { item.TenantId, item.RecommendationId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Dimension>().WithMany().HasForeignKey(item => item.DimensionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<BusinessUnit>().WithMany().HasForeignKey(item => new { item.TenantId, item.UnitId })
                .HasPrincipalKey(item => new { item.TenantId, item.Id }).OnDelete(DeleteBehavior.Restrict);
        });
        Client<DataProcessingRecord>(model, "data_processing_records", entity =>
        {
            entity.Property(item => item.DataClassification).HasMaxLength(80);
            entity.Property(item => item.ApprovalStatus).HasMaxLength(80);
        });
        Catalog<StaffCapability>(model, "staff_capabilities", entity =>
        {
            entity.Property(item => item.Code).HasMaxLength(100);
            entity.Property(item => item.Name).HasMaxLength(160);
            entity.HasIndex(item => item.Code).IsUnique();
        });
        Internal<StaffRoleCapability>(model, "staff_role_capabilities", entity =>
        {
            entity.HasOne<StaffRole>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.StaffRoleId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<StaffCapability>().WithMany().HasForeignKey(item => item.StaffCapabilityId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.OrganizationId, item.StaffRoleId, item.StaffCapabilityId }).IsUnique();
        });
        Internal<PortfolioHealthRecord>(model, "portfolio_health_records", entity =>
        {
            entity.Property(item => item.Assessment).HasMaxLength(120);
            entity.HasOne<ClientAccount>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ClientAccountId }).OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void Internal<T>(ModelBuilder model, string table, Action<EntityTypeBuilder<T>> configure) where T : OrganizationRecord
    {
        var entity = model.Entity<T>();
        entity.ToTable(table, "hub_management");
        entity.HasKey(item => new { item.OrganizationId, item.Id });
        entity.HasOne<ManagementOrganization>().WithMany()
            .HasForeignKey(item => item.OrganizationId).OnDelete(DeleteBehavior.Restrict);
        configure(entity);
    }

    private static void Client<T>(ModelBuilder model, string table, Action<EntityTypeBuilder<T>> configure) where T : TenantRecord
    {
        var entity = model.Entity<T>();
        entity.ToTable(table, "hub_client");
        entity.HasKey(item => new { item.TenantId, item.Id });
        entity.HasOne<Tenant>().WithMany().HasForeignKey(item => item.TenantId).OnDelete(DeleteBehavior.Restrict);
        configure(entity);
    }

    private static void Catalog<T>(ModelBuilder model, string table, Action<EntityTypeBuilder<T>> configure) where T : DomainRecord
    {
        var entity = model.Entity<T>();
        entity.ToTable(table, "hub_catalog");
        entity.HasKey(item => item.Id);
        configure(entity);
    }

    private static void ConfigureOrganizationModel(ModelBuilder model)
    {
        Internal<Team>(model, "teams", entity =>
        {
            entity.Property(item => item.Name).HasMaxLength(160);
            entity.HasIndex(item => new { item.OrganizationId, item.Name }).IsUnique();
        });

        Internal<TeamMember>(model, "team_members", entity =>
        {
            entity.HasOne<Team>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.TeamId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.OrganizationId, item.TeamId, item.UserId }).IsUnique();
        });

        Internal<Consultant>(model, "consultants", entity =>
        {
            entity.Property(item => item.DisplayName).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
            entity.HasIndex(item => new { item.OrganizationId, item.UserId }).IsUnique();
        });

        Internal<ClientAccount>(model, "client_accounts", entity =>
        {
            entity.HasOne<Tenant>().WithMany().HasForeignKey(item => item.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Name).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
            entity.HasIndex(item => new { item.OrganizationId, item.TenantId }).IsUnique();
        });

        Internal<ConsultantAssignment>(model, "consultant_assignments", entity =>
        {
            entity.HasOne<ClientAccount>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ClientAccountId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Consultant>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ConsultantId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Team>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.TeamId }).OnDelete(DeleteBehavior.Restrict);
        });

        Internal<CapacityDeclaration>(model, "capacity_declarations", entity =>
        {
            entity.HasOne<Consultant>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ConsultantId }).OnDelete(DeleteBehavior.Restrict);
        });

        Internal<ConsultantMeeting>(model, "consultant_meetings", entity =>
        {
            entity.HasOne<ClientAccount>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ClientAccountId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Consultant>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ConsultantId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Title).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Internal<MeetingNote>(model, "meeting_notes", entity =>
        {
            entity.HasOne<ConsultantMeeting>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.MeetingId }).OnDelete(DeleteBehavior.Restrict);
        });

        Internal<InternalAuditEvent>(model, "internal_audit_events", entity =>
        {
            entity.Property(item => item.Action).HasMaxLength(160);
            entity.Property(item => item.ResourceType).HasMaxLength(160);
            entity.Property(item => item.TraceId).HasMaxLength(160);
            entity.Property(item => item.Changes).HasColumnType("jsonb");
        });
    }

    private static void ConfigureCommercialModel(ModelBuilder model)
    {
        Internal<ProspectCompany>(model, "prospect_companies", entity =>
        {
            entity.Property(item => item.Name).HasMaxLength(160);
            entity.Property(item => item.Sector).HasMaxLength(160);
            entity.Property(item => item.Source).HasMaxLength(160);
        });

        Internal<Contact>(model, "contacts", entity =>
        {
            entity.HasOne<ProspectCompany>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ProspectCompanyId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientAccount>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ClientAccountId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Name).HasMaxLength(160);
            entity.Property(item => item.Email).HasMaxLength(320);
            entity.Property(item => item.Phone).HasMaxLength(160);
        });

        Internal<Lead>(model, "leads", entity =>
        {
            entity.HasOne<ProspectCompany>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ProspectCompanyId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Contact>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ContactId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Source).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Internal<Pipeline>(model, "pipelines", entity =>
        {
            entity.Property(item => item.Name).HasMaxLength(160);
        });

        Internal<PipelineStage>(model, "pipeline_stages", entity =>
        {
            entity.HasOne<Pipeline>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.PipelineId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Name).HasMaxLength(160);
            entity.Property(item => item.ClosingState).HasMaxLength(160);
        });

        Internal<Opportunity>(model, "opportunities", entity =>
        {
            entity.HasOne<Lead>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.LeadId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ProspectCompany>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ProspectCompanyId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Pipeline>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.PipelineId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<PipelineStage>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.PipelineStageId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Title).HasMaxLength(160);
            entity.Property(item => item.Amount).HasPrecision(24, 8);
            entity.Property(item => item.Currency).HasMaxLength(3);
        });

        Internal<OpportunityContact>(model, "opportunity_contacts", entity =>
        {
            entity.HasOne<Opportunity>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.OpportunityId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Contact>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ContactId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.OrganizationId, item.OpportunityId, item.ContactId }).IsUnique();
        });

        Internal<OpportunityStageChange>(model, "opportunity_stage_changes", entity =>
        {
            entity.HasOne<Opportunity>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.OpportunityId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<PipelineStage>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.FromStageId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<PipelineStage>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ToStageId }).OnDelete(DeleteBehavior.Restrict);
        });

        Internal<CommercialActivity>(model, "commercial_activities", entity =>
        {
            entity.HasOne<Lead>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.LeadId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Opportunity>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.OpportunityId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Kind).HasMaxLength(160);
            entity.Property(item => item.Subject).HasMaxLength(160);
        });

        Internal<Proposal>(model, "proposals", entity =>
        {
            entity.HasOne<Opportunity>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.OpportunityId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Title).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Internal<ProposalVersion>(model, "proposal_versions", entity =>
        {
            entity.HasOne<Proposal>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ProposalId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Amount).HasPrecision(24, 8);
            entity.Property(item => item.Currency).HasMaxLength(3);
            entity.HasOne<InternalFile>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.DocumentId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.OrganizationId, item.ProposalId, item.Version }).IsUnique();
        });

        Internal<OpportunityConversion>(model, "opportunity_conversions", entity =>
        {
            entity.HasOne<Opportunity>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.OpportunityId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientAccount>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ClientAccountId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Contract>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ContractId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientOnboarding>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.OnboardingId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.IdempotencyKey).HasMaxLength(160);
            entity.HasIndex(item => new { item.OrganizationId, item.OpportunityId }).IsUnique();
            entity.HasIndex(item => new { item.OrganizationId, item.IdempotencyKey }).IsUnique();
        });
    }

    private static void ConfigureWorkModel(ModelBuilder model)
    {
        Internal<ServiceOffering>(model, "service_offerings", entity =>
        {
            entity.Property(item => item.Name).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Internal<Contract>(model, "contracts", entity =>
        {
            entity.HasOne<ClientAccount>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ClientAccountId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Number).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
            entity.HasOne<InternalFile>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.DocumentId }).OnDelete(DeleteBehavior.Restrict);
        });

        Internal<ContractService>(model, "contract_services", entity =>
        {
            entity.HasOne<Contract>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ContractId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ServiceOffering>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ServiceOfferingId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.OrganizationId, item.ContractId, item.ServiceOfferingId }).IsUnique();
        });

        Internal<ClientOnboarding>(model, "client_onboardings", entity =>
        {
            entity.HasOne<ClientAccount>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ClientAccountId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Contract>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ContractId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Internal<ClientOnboardingStep>(model, "client_onboarding_steps", entity =>
        {
            entity.HasOne<ClientOnboarding>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.OnboardingId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Name).HasMaxLength(160);
            entity.HasIndex(item => new { item.OrganizationId, item.OnboardingId, item.Position }).IsUnique();
        });

        Internal<Project>(model, "projects", entity =>
        {
            entity.HasOne<ClientAccount>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ClientAccountId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Contract>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ContractId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Team>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.TeamId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Title).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Internal<Milestone>(model, "milestones", entity =>
        {
            entity.HasOne<Project>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ProjectId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Title).HasMaxLength(160);
        });

        Internal<WorkTask>(model, "work_tasks", entity =>
        {
            entity.HasOne<Project>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ProjectId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<WorkTask>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ParentTaskId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Milestone>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.MilestoneId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Title).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
            entity.Property(item => item.Priority).HasMaxLength(160);
        });

        Internal<WorkChecklistItem>(model, "work_checklist_items", entity =>
        {
            entity.HasOne<WorkTask>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.WorkTaskId }).OnDelete(DeleteBehavior.Restrict);
        });

        Internal<WorkTaskComment>(model, "work_task_comments", entity =>
        {
            entity.HasOne<WorkTask>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.WorkTaskId }).OnDelete(DeleteBehavior.Restrict);
        });

        Internal<WorkTaskChange>(model, "work_task_changes", entity =>
        {
            entity.HasOne<WorkTask>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.WorkTaskId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.ChangeType).HasMaxLength(160);
            entity.Property(item => item.Changes).HasColumnType("jsonb");
        });

        Internal<InternalFile>(model, "internal_files", entity =>
        {
            entity.Property(item => item.StorageKey).HasMaxLength(600);
            entity.Property(item => item.FileName).HasMaxLength(160);
            entity.Property(item => item.ContentType).HasMaxLength(160);
        });

        Internal<WorkTaskAttachment>(model, "work_task_attachments", entity =>
        {
            entity.HasOne<WorkTask>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.WorkTaskId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<InternalFile>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.InternalFileId }).OnDelete(DeleteBehavior.Restrict);
        });

        Internal<WorkSharing>(model, "work_shares", entity =>
        {
            entity.HasOne<WorkTask>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.WorkTaskId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Tenant>().WithMany().HasForeignKey(item => item.TenantId).OnDelete(DeleteBehavior.Restrict);
        });

        Internal<IntelligenceLink>(model, "intelligence_links", entity =>
        {
            entity.HasOne<WorkTask>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.WorkTaskId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Project>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ProjectId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Tenant>().WithMany().HasForeignKey(item => item.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<BusinessUnit>().WithMany().HasForeignKey(item => new { item.TenantId, item.UnitId }).HasPrincipalKey(item => new { item.TenantId, item.Id }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Diagnostic>().WithMany().HasForeignKey(item => new { item.TenantId, item.DiagnosticId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Dimension>().WithMany().HasForeignKey(item => item.DimensionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Goal>().WithMany().HasForeignKey(item => new { item.TenantId, item.GoalId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ActionPlan>().WithMany().HasForeignKey(item => new { item.TenantId, item.ActionPlanId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<MetricDefinition>().WithMany().HasForeignKey(item => new { item.TenantId, item.MetricDefinitionId }).OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureAutomationModel(ModelBuilder model)
    {
        Internal<WorkTemplate>(model, "work_templates", entity =>
        {
            entity.Property(item => item.Name).HasMaxLength(160);
            entity.Property(item => item.Kind).HasMaxLength(160);
        });

        Internal<WorkTemplateVersion>(model, "work_template_versions", entity =>
        {
            entity.HasOne<WorkTemplate>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.WorkTemplateId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Definition).HasColumnType("jsonb");
            entity.HasIndex(item => new { item.OrganizationId, item.WorkTemplateId, item.Version }).IsUnique();
        });

        Internal<Recurrence>(model, "recurrences", entity =>
        {
            entity.HasOne<WorkTemplateVersion>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.WorkTemplateVersionId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Timezone).HasMaxLength(160);
            entity.Property(item => item.Schedule).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Internal<RecurrenceOccurrence>(model, "recurrence_occurrences", entity =>
        {
            entity.HasOne<Recurrence>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.RecurrenceId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Project>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.ProjectId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<WorkTask>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.WorkTaskId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.OrganizationId, item.RecurrenceId, item.ScheduledAt }).IsUnique();
        });

        Internal<AutomationRule>(model, "automation_rules", entity =>
        {
            entity.Property(item => item.Name).HasMaxLength(160);
            entity.Property(item => item.Trigger).HasMaxLength(160);
            entity.Property(item => item.Conditions).HasColumnType("jsonb");
            entity.Property(item => item.Actions).HasColumnType("jsonb");
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Internal<AutomationExecution>(model, "automation_executions", entity =>
        {
            entity.HasOne<AutomationRule>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.AutomationRuleId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.IdempotencyKey).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
            entity.HasIndex(item => new { item.OrganizationId, item.AutomationRuleId, item.IdempotencyKey }).IsUnique();
        });

        Internal<MigrationBatch>(model, "migration_batches", entity =>
        {
            entity.Property(item => item.Source).HasMaxLength(160);
            entity.Property(item => item.EntityType).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
            entity.Property(item => item.Mapping).HasColumnType("jsonb");
        });

        Internal<MigrationRow>(model, "migration_rows", entity =>
        {
            entity.HasOne<MigrationBatch>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.MigrationBatchId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.ExternalId).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
            entity.Property(item => item.Errors).HasColumnType("jsonb");
            entity.HasIndex(item => new { item.OrganizationId, item.MigrationBatchId, item.RowNumber }).IsUnique();
        });

        Internal<ExternalReference>(model, "external_references", entity =>
        {
            entity.HasOne<MigrationBatch>().WithMany().HasForeignKey(item => new { item.OrganizationId, item.MigrationBatchId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Source).HasMaxLength(160);
            entity.Property(item => item.EntityType).HasMaxLength(160);
            entity.Property(item => item.ExternalId).HasMaxLength(160);
            entity.HasIndex(item => new { item.OrganizationId, item.Source, item.EntityType, item.ExternalId }).IsUnique();
        });
    }

    private static void ConfigureMethodologyModel(ModelBuilder model)
    {
        Catalog<Segment>(model, "segments", entity =>
        {
            entity.Property(item => item.Name).HasMaxLength(160);
            entity.HasIndex(item => item.Name).IsUnique();
        });

        Catalog<Dimension>(model, "dimensions", entity =>
        {
            entity.Property(item => item.Code).HasMaxLength(160);
            entity.Property(item => item.Name).HasMaxLength(160);
            entity.HasIndex(item => item.Code).IsUnique();
        });

        Catalog<MethodologyVersion>(model, "methodology_versions", entity =>
        {
            entity.Property(item => item.Code).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
            entity.HasIndex(item => item.Code).IsUnique();
        });

        Catalog<MethodologyDimension>(model, "methodology_dimensions", entity =>
        {
            entity.HasOne<MethodologyVersion>().WithMany().HasForeignKey(item => item.MethodologyVersionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Dimension>().WithMany().HasForeignKey(item => item.DimensionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.MethodologyVersionId, item.DimensionId }).IsUnique();
        });

        Catalog<DiagnosticTemplate>(model, "diagnostic_templates", entity =>
        {
            entity.HasOne<MethodologyVersion>().WithMany().HasForeignKey(item => item.MethodologyVersionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Segment>().WithMany().HasForeignKey(item => item.SegmentId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Name).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Catalog<DiagnosticQuestion>(model, "diagnostic_questions", entity =>
        {
            entity.HasOne<DiagnosticTemplate>().WithMany().HasForeignKey(item => item.DiagnosticTemplateId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Dimension>().WithMany().HasForeignKey(item => item.DimensionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.DiagnosticTemplateId, item.Position }).IsUnique();
        });

        Catalog<DiagnosticOption>(model, "diagnostic_options", entity =>
        {
            entity.HasOne<DiagnosticQuestion>().WithMany().HasForeignKey(item => item.DiagnosticQuestionId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.CriterionValue).HasPrecision(24, 8);
            entity.HasIndex(item => new { item.DiagnosticQuestionId, item.Position }).IsUnique();
        });

        Catalog<MethodologyCriterion>(model, "methodology_criteria", entity =>
        {
            entity.HasOne<MethodologyVersion>().WithMany().HasForeignKey(item => item.MethodologyVersionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Dimension>().WithMany().HasForeignKey(item => item.DimensionId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Code).HasMaxLength(160);
            entity.Property(item => item.Definition).HasColumnType("jsonb");
        });

        Catalog<XpRuleVersion>(model, "xp_rule_versions", entity =>
        {
            entity.Property(item => item.Code).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
            entity.Property(item => item.Criteria).HasColumnType("jsonb");
            entity.HasIndex(item => new { item.Code, item.Version }).IsUnique();
        });

        Catalog<XpLevel>(model, "xp_levels", entity =>
        {
            entity.Property(item => item.Name).HasMaxLength(160);
        });

        Catalog<Achievement>(model, "achievements", entity =>
        {
            entity.Property(item => item.Code).HasMaxLength(160);
            entity.Property(item => item.Name).HasMaxLength(160);
            entity.Property(item => item.Criteria).HasColumnType("jsonb");
            entity.HasIndex(item => item.Code).IsUnique();
        });

        Catalog<SubscriptionPlan>(model, "subscription_plans", entity =>
        {
            entity.Property(item => item.Code).HasMaxLength(160);
            entity.Property(item => item.Name).HasMaxLength(160);
            entity.HasIndex(item => item.Code).IsUnique();
        });

        Catalog<SubscriptionPlanVersion>(model, "subscription_plan_versions", entity =>
        {
            entity.HasOne<SubscriptionPlan>().WithMany().HasForeignKey(item => item.SubscriptionPlanId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Capabilities).HasColumnType("jsonb");
            entity.HasIndex(item => new { item.SubscriptionPlanId, item.Version }).IsUnique();
        });

        Catalog<FeatureFlag>(model, "feature_flags", entity =>
        {
            entity.Property(item => item.Key).HasMaxLength(160);
            entity.Property(item => item.Rules).HasColumnType("jsonb");
            entity.HasIndex(item => item.Key).IsUnique();
        });

        Catalog<SystemSetting>(model, "system_settings", entity =>
        {
            entity.Property(item => item.Key).HasMaxLength(160);
            entity.Property(item => item.Value).HasColumnType("jsonb");
            entity.HasIndex(item => item.Key).IsUnique();
        });
    }

    private static void ConfigureIntelligenceModel(ModelBuilder model)
    {
        Client<OnboardingProgress>(model, "onboarding_progress", entity =>
        {
            entity.HasOne<BusinessUnit>().WithMany().HasForeignKey(item => new { item.TenantId, item.UnitId }).HasPrincipalKey(item => new { item.TenantId, item.Id }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.StepKey).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Client<Diagnostic>(model, "diagnostics", entity =>
        {
            entity.HasOne<BusinessUnit>().WithMany().HasForeignKey(item => new { item.TenantId, item.UnitId }).HasPrincipalKey(item => new { item.TenantId, item.Id }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DiagnosticTemplate>().WithMany().HasForeignKey(item => item.DiagnosticTemplateId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Client<DiagnosticAnswer>(model, "diagnostic_answers", entity =>
        {
            entity.HasOne<Diagnostic>().WithMany().HasForeignKey(item => new { item.TenantId, item.DiagnosticId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DiagnosticQuestion>().WithMany().HasForeignKey(item => item.DiagnosticQuestionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DiagnosticOption>().WithMany().HasForeignKey(item => item.DiagnosticOptionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.TenantId, item.DiagnosticId, item.DiagnosticQuestionId }).IsUnique();
        });

        Client<DiagnosticEvidence>(model, "diagnostic_evidence", entity =>
        {
            entity.HasOne<Diagnostic>().WithMany().HasForeignKey(item => new { item.TenantId, item.DiagnosticId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DiagnosticAnswer>().WithMany().HasForeignKey(item => new { item.TenantId, item.DiagnosticAnswerId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientFile>().WithMany().HasForeignKey(item => new { item.TenantId, item.ClientFileId }).OnDelete(DeleteBehavior.Restrict);
        });

        Client<DiagnosticReview>(model, "diagnostic_reviews", entity =>
        {
            entity.HasOne<Diagnostic>().WithMany().HasForeignKey(item => new { item.TenantId, item.DiagnosticId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Client<DiagnosticRun>(model, "diagnostic_runs", entity =>
        {
            entity.HasOne<Diagnostic>().WithMany().HasForeignKey(item => new { item.TenantId, item.DiagnosticId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.IdempotencyKey).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
            entity.HasIndex(item => new { item.TenantId, item.DiagnosticId, item.IdempotencyKey }).IsUnique();
        });

        Client<DimensionScore>(model, "dimension_scores", entity =>
        {
            entity.HasOne<DiagnosticRun>().WithMany().HasForeignKey(item => new { item.TenantId, item.DiagnosticRunId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Dimension>().WithMany().HasForeignKey(item => item.DimensionId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.MaturityValue).HasPrecision(24, 8);
            entity.Property(item => item.DataSufficiency).HasMaxLength(160);
            entity.HasIndex(item => new { item.TenantId, item.DiagnosticRunId, item.DimensionId }).IsUnique();
        });

        Client<Recommendation>(model, "recommendations", entity =>
        {
            entity.HasOne<DiagnosticRun>().WithMany().HasForeignKey(item => new { item.TenantId, item.DiagnosticRunId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Dimension>().WithMany().HasForeignKey(item => item.DimensionId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Title).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Client<CompletionRequest>(model, "completion_requests", entity =>
        {
            entity.HasOne<Diagnostic>().WithMany().HasForeignKey(item => new { item.TenantId, item.DiagnosticId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Dimension>().WithMany().HasForeignKey(item => item.DimensionId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Client<AiRun>(model, "ai_runs", entity =>
        {
            entity.HasOne<Diagnostic>().WithMany().HasForeignKey(item => new { item.TenantId, item.DiagnosticId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Status).HasMaxLength(160);
            entity.Property(item => item.SourceReferences).HasColumnType("jsonb");
            entity.Property(item => item.ModelReference).HasMaxLength(160);
        });

        Client<AiDraft>(model, "ai_drafts", entity =>
        {
            entity.HasOne<AiRun>().WithMany().HasForeignKey(item => new { item.TenantId, item.AiRunId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Kind).HasMaxLength(160);
            entity.Property(item => item.Content).HasColumnType("jsonb");
            entity.Property(item => item.Decision).HasMaxLength(160);
        });
    }

    private static void ConfigureDataModel(ModelBuilder model)
    {
        Client<IntegrationConnection>(model, "integration_connections", entity =>
        {
            entity.Property(item => item.Provider).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Client<IntegrationCredentialReference>(model, "integration_credential_references", entity =>
        {
            entity.HasOne<IntegrationConnection>().WithMany().HasForeignKey(item => new { item.TenantId, item.IntegrationConnectionId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.SecretReference).HasMaxLength(600);
        });

        Client<IntegrationAccount>(model, "integration_accounts", entity =>
        {
            entity.HasOne<IntegrationConnection>().WithMany().HasForeignKey(item => new { item.TenantId, item.IntegrationConnectionId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<BusinessUnit>().WithMany().HasForeignKey(item => new { item.TenantId, item.UnitId }).HasPrincipalKey(item => new { item.TenantId, item.Id }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.ExternalAccountId).HasMaxLength(160);
            entity.Property(item => item.DisplayName).HasMaxLength(160);
            entity.HasIndex(item => new { item.TenantId, item.IntegrationConnectionId, item.ExternalAccountId }).IsUnique();
        });

        Client<SyncJob>(model, "sync_jobs", entity =>
        {
            entity.HasOne<IntegrationConnection>().WithMany().HasForeignKey(item => new { item.TenantId, item.IntegrationConnectionId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.IdempotencyKey).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
            entity.HasIndex(item => new { item.TenantId, item.IntegrationConnectionId, item.IdempotencyKey }).IsUnique();
        });

        Client<SourceEvent>(model, "source_events", entity =>
        {
            entity.HasOne<IntegrationConnection>().WithMany().HasForeignKey(item => new { item.TenantId, item.IntegrationConnectionId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<SyncJob>().WithMany().HasForeignKey(item => new { item.TenantId, item.SyncJobId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.ExternalEventId).HasMaxLength(160);
            entity.Property(item => item.Kind).HasMaxLength(160);
            entity.Property(item => item.Payload).HasColumnType("jsonb");
            entity.HasIndex(item => new { item.TenantId, item.IntegrationConnectionId, item.ExternalEventId }).IsUnique();
        });

        Client<SourceEntity>(model, "source_entities", entity =>
        {
            entity.HasOne<IntegrationAccount>().WithMany().HasForeignKey(item => new { item.TenantId, item.IntegrationAccountId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<SourceEvent>().WithMany().HasForeignKey(item => new { item.TenantId, item.SourceEventId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.EntityType).HasMaxLength(160);
            entity.Property(item => item.ExternalId).HasMaxLength(160);
            entity.Property(item => item.NormalizedData).HasColumnType("jsonb");
            entity.HasIndex(item => new { item.TenantId, item.IntegrationAccountId, item.EntityType, item.ExternalId }).IsUnique();
        });

        Client<DataImportBatch>(model, "data_import_batches", entity =>
        {
            entity.HasOne<BusinessUnit>().WithMany().HasForeignKey(item => new { item.TenantId, item.UnitId }).HasPrincipalKey(item => new { item.TenantId, item.Id }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientFile>().WithMany().HasForeignKey(item => new { item.TenantId, item.ClientFileId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Status).HasMaxLength(160);
            entity.Property(item => item.Mapping).HasColumnType("jsonb");
        });

        Client<DataImportRow>(model, "data_import_rows", entity =>
        {
            entity.HasOne<DataImportBatch>().WithMany().HasForeignKey(item => new { item.TenantId, item.DataImportBatchId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Status).HasMaxLength(160);
            entity.Property(item => item.NormalizedData).HasColumnType("jsonb");
            entity.Property(item => item.Errors).HasColumnType("jsonb");
            entity.HasIndex(item => new { item.TenantId, item.DataImportBatchId, item.RowNumber }).IsUnique();
        });

        Client<MetricDefinition>(model, "metric_definitions", entity =>
        {
            entity.Property(item => item.DeclaredDimension).HasMaxLength(160);
            entity.HasOne<Dimension>().WithMany().HasForeignKey(item => item.DimensionId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Code).HasMaxLength(160);
            entity.Property(item => item.Name).HasMaxLength(160);
            entity.Property(item => item.Unit).HasMaxLength(160);
            entity.Property(item => item.FormulaReference).HasMaxLength(160);
            entity.HasIndex(item => new { item.TenantId, item.Code }).IsUnique();
        });

        Client<MetricSnapshot>(model, "metric_snapshots", entity =>
        {
            entity.Property(item => item.SourceLabel).HasMaxLength(160);
            entity.HasOne<MetricDefinition>().WithMany().HasForeignKey(item => new { item.TenantId, item.MetricDefinitionId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<BusinessUnit>().WithMany().HasForeignKey(item => new { item.TenantId, item.UnitId }).HasPrincipalKey(item => new { item.TenantId, item.Id }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<SourceEntity>().WithMany().HasForeignKey(item => new { item.TenantId, item.SourceEntityId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DataImportRow>().WithMany().HasForeignKey(item => new { item.TenantId, item.DataImportRowId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Value).HasPrecision(24, 8);
        });
    }

    private static void ConfigureExecutionModel(ModelBuilder model)
    {
        Client<Goal>(model, "goals", entity =>
        {
            entity.HasOne<Diagnostic>().WithMany().HasForeignKey(item => new { item.TenantId, item.DiagnosticId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<BusinessUnit>().WithMany().HasForeignKey(item => new { item.TenantId, item.UnitId }).HasPrincipalKey(item => new { item.TenantId, item.Id }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<MetricDefinition>().WithMany().HasForeignKey(item => new { item.TenantId, item.MetricDefinitionId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Dimension>().WithMany().HasForeignKey(item => item.DimensionId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Title).HasMaxLength(160);
            entity.Property(item => item.TargetValue).HasPrecision(24, 8);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Client<GoalProgress>(model, "goal_progress", entity =>
        {
            entity.HasOne<Goal>().WithMany().HasForeignKey(item => new { item.TenantId, item.GoalId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<MetricSnapshot>().WithMany().HasForeignKey(item => new { item.TenantId, item.MetricSnapshotId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Value).HasPrecision(24, 8);
        });

        Client<ActionPlan>(model, "action_plans", entity =>
        {
            entity.HasOne<BusinessUnit>().WithMany().HasForeignKey(item => new { item.TenantId, item.UnitId }).HasPrincipalKey(item => new { item.TenantId, item.Id }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Diagnostic>().WithMany().HasForeignKey(item => new { item.TenantId, item.DiagnosticId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Goal>().WithMany().HasForeignKey(item => new { item.TenantId, item.GoalId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Title).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Client<ActionItem>(model, "action_items", entity =>
        {
            entity.HasOne<Dimension>().WithMany().HasForeignKey(item => item.DimensionId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Priority).HasMaxLength(80);
            entity.HasOne<ActionPlan>().WithMany().HasForeignKey(item => new { item.TenantId, item.ActionPlanId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Title).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Client<ActionEvidence>(model, "action_evidence", entity =>
        {
            entity.HasOne<ActionItem>().WithMany().HasForeignKey(item => new { item.TenantId, item.ActionItemId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientFile>().WithMany().HasForeignKey(item => new { item.TenantId, item.ClientFileId }).OnDelete(DeleteBehavior.Restrict);
        });

        Client<ActionChange>(model, "action_changes", entity =>
        {
            entity.HasOne<ActionItem>().WithMany().HasForeignKey(item => new { item.TenantId, item.ActionItemId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.ChangeType).HasMaxLength(160);
            entity.Property(item => item.Changes).HasColumnType("jsonb");
        });

        Client<ClientComment>(model, "client_comments", entity =>
        {
            entity.HasOne<ActionItem>().WithMany().HasForeignKey(item => new { item.TenantId, item.ActionItemId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Goal>().WithMany().HasForeignKey(item => new { item.TenantId, item.GoalId }).OnDelete(DeleteBehavior.Restrict);
        });

        Client<AlertRule>(model, "alert_rules", entity =>
        {
            entity.Property(item => item.Name).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
            entity.Property(item => item.Condition).HasColumnType("jsonb");
        });

        Client<Alert>(model, "alerts", entity =>
        {
            entity.HasOne<AlertRule>().WithMany().HasForeignKey(item => new { item.TenantId, item.AlertRuleId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ActionItem>().WithMany().HasForeignKey(item => new { item.TenantId, item.ActionItemId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<BusinessUnit>().WithMany().HasForeignKey(item => new { item.TenantId, item.UnitId }).HasPrincipalKey(item => new { item.TenantId, item.Id }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Status).HasMaxLength(160);
            entity.Property(item => item.Severity).HasMaxLength(160);
            entity.Property(item => item.Title).HasMaxLength(160);
        });

        Client<SupportRequest>(model, "support_requests", entity =>
        {
            entity.HasOne<Diagnostic>().WithMany().HasForeignKey(item => new { item.TenantId, item.DiagnosticId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ImprovementPriority>().WithMany().HasForeignKey(item => new { item.TenantId, item.ImprovementPriorityId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<BusinessUnit>().WithMany().HasForeignKey(item => new { item.TenantId, item.UnitId }).HasPrincipalKey(item => new { item.TenantId, item.Id }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Title).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Client<SupportRequestMessage>(model, "support_request_messages", entity =>
        {
            entity.HasOne<SupportRequest>().WithMany().HasForeignKey(item => new { item.TenantId, item.SupportRequestId }).OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureEngagementModel(ModelBuilder model)
    {
        Client<Mission>(model, "missions", entity =>
        {
            entity.Property(item => item.Name).HasMaxLength(160);
            entity.HasOne<ActionItem>().WithMany().HasForeignKey(item => new { item.TenantId, item.ActionItemId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Criterion).HasColumnType("jsonb");
        });

        Client<MissionAssignment>(model, "mission_assignments", entity =>
        {
            entity.HasOne<Mission>().WithMany().HasForeignKey(item => new { item.TenantId, item.MissionId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Client<MissionProgress>(model, "mission_progress", entity =>
        {
            entity.HasOne<MissionAssignment>().WithMany().HasForeignKey(item => new { item.TenantId, item.MissionAssignmentId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientFile>().WithMany().HasForeignKey(item => new { item.TenantId, item.ClientFileId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Client<XpEvent>(model, "xp_events", entity =>
        {
            entity.HasOne<XpRuleVersion>().WithMany().HasForeignKey(item => item.XpRuleVersionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<MissionAssignment>().WithMany().HasForeignKey(item => new { item.TenantId, item.MissionAssignmentId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.IdempotencyKey).HasMaxLength(160);
            entity.HasIndex(item => new { item.TenantId, item.IdempotencyKey }).IsUnique();
        });

        Client<UserAchievement>(model, "user_achievements", entity =>
        {
            entity.HasOne<Achievement>().WithMany().HasForeignKey(item => item.AchievementId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.TenantId, item.UserId, item.AchievementId }).IsUnique();
        });

        Client<UserStreak>(model, "user_streaks", entity =>
        {
            entity.Property(item => item.Kind).HasMaxLength(160);
            entity.HasIndex(item => new { item.TenantId, item.UserId, item.Kind }).IsUnique();
        });

        Client<TenantSubscription>(model, "tenant_subscriptions", entity =>
        {
            entity.HasOne<SubscriptionPlanVersion>().WithMany().HasForeignKey(item => item.SubscriptionPlanVersionId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Client<SubscriptionRequest>(model, "subscription_requests", entity =>
        {
            entity.HasOne<TenantSubscription>().WithMany().HasForeignKey(item => new { item.TenantId, item.TenantSubscriptionId }).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<SubscriptionPlanVersion>().WithMany().HasForeignKey(item => item.RequestedPlanVersionId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Kind).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
        });
    }

    private static void ConfigureGovernanceModel(ModelBuilder model)
    {
        Client<ClientFile>(model, "client_files", entity =>
        {
            entity.HasOne<BusinessUnit>().WithMany().HasForeignKey(item => new { item.TenantId, item.UnitId }).HasPrincipalKey(item => new { item.TenantId, item.Id }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.StorageKey).HasMaxLength(600);
            entity.Property(item => item.FileName).HasMaxLength(160);
            entity.Property(item => item.ContentType).HasMaxLength(160);
        });

        Client<Notification>(model, "notifications", entity =>
        {
            entity.Property(item => item.Title).HasMaxLength(160);
        });

        Client<NotificationDelivery>(model, "notification_deliveries", entity =>
        {
            entity.HasOne<Notification>().WithMany().HasForeignKey(item => new { item.TenantId, item.NotificationId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Channel).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Client<PrivacyRequest>(model, "privacy_requests", entity =>
        {
            entity.Property(item => item.Kind).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
        });

        Client<RetentionPolicy>(model, "retention_policies", entity =>
        {
            entity.Property(item => item.Name).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
            entity.Property(item => item.Rules).HasColumnType("jsonb");
            entity.HasIndex(item => new { item.TenantId, item.Name, item.Version }).IsUnique();
        });

        Client<RetentionRun>(model, "retention_runs", entity =>
        {
            entity.HasOne<RetentionPolicy>().WithMany().HasForeignKey(item => new { item.TenantId, item.RetentionPolicyId }).OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.Status).HasMaxLength(160);
            entity.Property(item => item.Preview).HasColumnType("jsonb");
        });

        Client<SecurityIncident>(model, "security_incidents", entity =>
        {
            entity.Property(item => item.Title).HasMaxLength(160);
            entity.Property(item => item.Status).HasMaxLength(160);
        });
    }
}
