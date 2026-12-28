using IcfHub.Api;
using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace IcfHub.Api.Tests;

[CollectionDefinition("Postgres", DisableParallelization = true)]
public sealed class PostgresCollection : ICollectionFixture<PostgresFixture> { }

public sealed class PostgresFactAttribute : FactAttribute
{
    public PostgresFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ICFHUB_TEST_POSTGRES")))
            Skip = "Configure ICFHUB_TEST_POSTGRES para o PostgreSQL isolado de testes.";
    }
}

public sealed class PostgresFixture : IAsyncLifetime
{
    public Guid TenantA { get; } = Guid.NewGuid();
    public Guid TenantB { get; } = Guid.NewGuid();
    public Guid UserA { get; } = Guid.NewGuid();
    public Guid UserB { get; } = Guid.NewGuid();
    public Guid UnitA { get; } = Guid.NewGuid();
    public Guid UnitB { get; } = Guid.NewGuid();
    private string adminConnection = string.Empty;
    public NpgsqlDataSource Runtime { get; private set; } = null!;
    internal string RuntimeConnectionString { get; private set; } = string.Empty;

    public AppDbContext Admin() => new(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(adminConnection).Options);
    public AppDbContext App() => new(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(Runtime).Options);

    public async Task InitializeAsync()
    {
        var supplied = Environment.GetEnvironmentVariable("ICFHUB_TEST_POSTGRES");
        if (string.IsNullOrWhiteSpace(supplied)) return;
        var builder = new NpgsqlConnectionStringBuilder(supplied);
        if (builder.Database != "icfhub_security_tests" || builder.Username != "icfhub_test_admin")
            throw new InvalidOperationException("Testes só podem modificar icfhub_security_tests com icfhub_test_admin.");
        adminConnection = builder.ConnectionString;
        await using var db = Admin();
        await db.Database.MigrateAsync();
        await using var accounts = new AccountDbContext(new DbContextOptionsBuilder<AccountDbContext>()
            .UseNpgsql(adminConnection, options => options.MigrationsHistoryTable("__EFMigrationsHistory", "identity")).Options);
        await accounts.Database.MigrateAsync();
        await db.Database.ExecuteSqlRawAsync("""
            DO $test$ BEGIN
              IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'icfhub_test_runtime') THEN
                CREATE ROLE icfhub_test_runtime LOGIN PASSWORD 'local-runtime-test-only' NOSUPERUSER NOBYPASSRLS;
              END IF;
            END $test$;
            GRANT CONNECT ON DATABASE icfhub_security_tests TO icfhub_test_runtime;
            GRANT USAGE ON SCHEMA public TO icfhub_test_runtime;
            GRANT SELECT, INSERT, UPDATE, DELETE ON tenants, users, memberships, business_units,
              membership_units, access_invitations, invitation_unit_scopes, support_access_grants TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON audit_entries TO icfhub_test_runtime;
            GRANT USAGE ON SCHEMA hub_client TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.metric_definitions, hub_client.metric_snapshots TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.data_import_batches, hub_client.data_import_rows TO icfhub_test_runtime;
            GRANT UPDATE ("Status") ON hub_client.data_import_batches TO icfhub_test_runtime;
            GRANT SELECT, INSERT, UPDATE ON hub_client.metric_import_payloads TO icfhub_test_runtime;
            GRANT SELECT, INSERT, UPDATE ON hub_client.metric_import_jobs TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.diagnostics, hub_client.diagnostic_answers TO icfhub_test_runtime;
            GRANT UPDATE ("Status") ON hub_client.diagnostics TO icfhub_test_runtime;
            GRANT UPDATE ("DiagnosticOptionId", "Response", "AnsweredByUserId") ON hub_client.diagnostic_answers TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.diagnostic_evidence TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.diagnostic_runs, hub_client.dimension_scores TO icfhub_test_runtime;
            GRANT UPDATE ("Status", "StartedAt", "CompletedAt", "Failure") ON hub_client.diagnostic_runs TO icfhub_test_runtime;
            GRANT SELECT, INSERT, UPDATE ON hub_client.diagnostic_jobs TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.diagnostic_review_versions TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.diagnostic_priorities TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.support_requests, hub_client.action_plans, hub_client.action_items, hub_client.diagnostic_guidance_followups TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.goals, hub_client.diagnostic_goal_links TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.plan_execution_context TO icfhub_test_runtime;
            GRANT UPDATE ("GoalId", "Status", "Title") ON hub_client.action_plans TO icfhub_test_runtime;
            GRANT UPDATE ("Title", "Description", "DimensionId", "AssigneeUserId", "DueAt", "Status", "Priority") ON hub_client.action_items TO icfhub_test_runtime;
            GRANT UPDATE ("CompletedAt") ON hub_client.action_items TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.action_evidence, hub_client.action_changes TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.notifications, hub_client.notification_deliveries, hub_client.notification_action_links TO icfhub_test_runtime;
            GRANT UPDATE ("ReadAt") ON hub_client.notifications TO icfhub_test_runtime;
            GRANT UPDATE ("Status", "Attempts", "DeliveredAt", "Failure") ON hub_client.notification_deliveries TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_management.client_accounts TO icfhub_test_runtime;
            GRANT UPDATE ("Status") ON hub_management.client_accounts TO icfhub_test_runtime;
            GRANT SELECT ON hub_management.consultants, hub_management.consultant_assignments,
              hub_management.capacity_declarations, hub_management.portfolio_health_records TO icfhub_test_runtime;
            GRANT INSERT ON hub_management.consultant_assignments, hub_management.consultative_notes TO icfhub_test_runtime;
            GRANT UPDATE ("EndsAt") ON hub_management.consultant_assignments TO icfhub_test_runtime;
            GRANT SELECT ON hub_management.consultative_notes TO icfhub_test_runtime;
            GRANT EXECUTE ON FUNCTION hub_management.portfolio_manager(uuid), hub_management.portfolio_consultant(uuid) TO icfhub_test_runtime;
            GRANT INSERT ON hub_management.capacity_declarations, hub_management.support_events TO icfhub_test_runtime;
            GRANT INSERT ON hub_management.portfolio_health_records TO icfhub_test_runtime;
            GRANT SELECT ON hub_management.support_events TO icfhub_test_runtime;
            GRANT SELECT ("TenantId", "Provider", "Status") ON hub_client.integration_connections TO icfhub_test_runtime;
            GRANT UPDATE ("Status") ON hub_client.support_requests TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_catalog.subscription_plans, hub_catalog.subscription_plan_versions,
              hub_catalog.xp_rule_versions, hub_catalog.achievements TO icfhub_test_runtime;
            GRANT EXECUTE ON FUNCTION hub_management.catalog_admin() TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_management.catalog_publications TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.missions, hub_client.mission_assignments, hub_client.mission_progress,
              hub_client.xp_events, hub_client.user_achievements, hub_client.tenant_subscriptions, hub_client.subscription_requests TO icfhub_test_runtime;
            GRANT UPDATE ("Status", "ReviewedByUserId", "ReviewedAt") ON hub_client.subscription_requests TO icfhub_test_runtime;
            GRANT UPDATE ("EndsAt", "Status") ON hub_client.tenant_subscriptions TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.subscription_request_context TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.ai_runs, hub_client.ai_drafts, hub_client.coach_jobs, hub_client.coach_results,
              hub_client.coach_reviews, hub_client.coach_applications TO icfhub_test_runtime;
            GRANT UPDATE ("Status", "CompletedAt") ON hub_client.ai_runs TO icfhub_test_runtime;
            GRANT UPDATE ("Content", "ReviewedByUserId", "ReviewedAt", "Decision") ON hub_client.ai_drafts TO icfhub_test_runtime;
            GRANT UPDATE ("status", "attempts", "lease_token", "lease_until") ON hub_client.coach_jobs TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.privacy_cases, hub_client.privacy_retention,
              hub_client.privacy_disposals, hub_client.privacy_incidents TO icfhub_test_runtime;
            GRANT UPDATE (status, reviewer_id, review_reason, reviewed_at, result, outcome, completed_at)
              ON hub_client.privacy_cases TO icfhub_test_runtime;
            GRANT UPDATE (status, updated_at) ON hub_client.privacy_incidents TO icfhub_test_runtime;
            GRANT EXECUTE ON FUNCTION hub_management.crm_can(uuid,text) TO icfhub_test_runtime;
            GRANT SELECT ON hub_catalog.staff_capabilities, hub_management.staff_role_capabilities TO icfhub_test_runtime;
            GRANT INSERT, DELETE ON hub_management.staff_role_capabilities TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_management.prospect_companies, hub_management.contacts, hub_management.leads,
              hub_management.pipelines, hub_management.pipeline_stages, hub_management.opportunities,
              hub_management.opportunity_stage_changes, hub_management.opportunity_contacts, hub_management.proposals,
              hub_management.proposal_versions, hub_management.commercial_activities, hub_management.opportunity_conversions,
              hub_management.crm_events, hub_management.contracts, hub_management.client_onboardings TO icfhub_test_runtime;
            GRANT UPDATE ("PipelineStageId","OwnerUserId","Amount","Currency","ExpectedCloseOn","ClosedAt","LossReason")
              ON hub_management.opportunities TO icfhub_test_runtime;
            GRANT UPDATE ("Position") ON hub_management.pipeline_stages TO icfhub_test_runtime;
            GRANT UPDATE ("CompletedAt") ON hub_management.commercial_activities TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_management.crm_retired_stages, hub_management.crm_files, hub_management.internal_files TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.privacy_denials, hub_management.crm_link_intents TO icfhub_test_runtime;
            GRANT SELECT, INSERT, UPDATE ON hub_client.privacy_unit_owner_clock TO icfhub_test_runtime;
            GRANT UPDATE (consumed_at,tenant_id) ON hub_management.crm_link_intents TO icfhub_test_runtime;
            GRANT UPDATE ("TenantId") ON hub_management.client_accounts TO icfhub_test_runtime;
            GRANT EXECUTE ON FUNCTION hub_management.work_can(uuid,text), hub_management.work_staff(uuid,uuid),
              hub_management.work_linked(uuid,uuid), hub_management.work_scope(uuid,uuid), hub_management.work_project_scope(uuid,uuid),
              hub_management.work_task_scope(uuid,uuid), hub_management.work_file_scope(uuid,uuid) TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_management.service_offerings, hub_management.contract_services, hub_management.client_onboarding_steps,
              hub_management.teams, hub_management.team_members, hub_management.projects, hub_management.milestones,
              hub_management.work_tasks, hub_management.work_checklist_items, hub_management.work_task_comments,
              hub_management.work_task_changes, hub_management.work_task_attachments, hub_management.work_shares,
              hub_management.work_events, hub_management.work_files TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_management.work_intelligence_links TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.metric_interpretations TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.metric_alert_rules TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.commercial_observations TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.xp_verifications TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_client.diagnostic_assessments, hub_client.diagnostic_publications TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_management.connection_decisions TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_catalog.commercial_offers TO icfhub_test_runtime;
            GRANT UPDATE (revoked_at,revoked_by) ON hub_management.work_intelligence_links TO icfhub_test_runtime;
            GRANT SELECT, INSERT ON hub_management.work_blueprints, hub_management.work_schedules,
              hub_management.work_occurrences, hub_management.work_rules, hub_management.work_rule_runs,
              hub_management.work_blueprint_instances, hub_management.work_import_batches, hub_management.work_import_rows,
              hub_management.work_external_refs, hub_management.work_transition TO icfhub_test_runtime;
            GRANT UPDATE (next_date,status) ON hub_management.work_schedules TO icfhub_test_runtime;
            GRANT UPDATE (status,approved_by,approved_at) ON hub_management.work_rules TO icfhub_test_runtime;
            GRANT UPDATE (status,approved_by,applied_at,reverted_at) ON hub_management.work_import_batches TO icfhub_test_runtime;
            GRANT UPDATE (status,error,local_id) ON hub_management.work_import_rows TO icfhub_test_runtime;
            GRANT UPDATE (reverted_at) ON hub_management.work_external_refs TO icfhub_test_runtime;
            GRANT EXECUTE ON FUNCTION hub_management.work_import_owned(uuid,text,uuid) TO icfhub_test_runtime;
            GRANT EXECUTE ON FUNCTION hub_management.work_rule_authorized(uuid,uuid) TO icfhub_test_runtime;
            GRANT DELETE ON hub_management.client_accounts, hub_management.contacts, hub_management.opportunities,
              hub_management.work_tasks, hub_management.work_task_attachments, hub_management.work_task_comments TO icfhub_test_runtime;
            GRANT UPDATE ("Title","Status","OwnerUserId","DueOn","Revision") ON hub_management.projects TO icfhub_test_runtime;
            GRANT UPDATE ("Title","Description","Status","Priority","AssigneeUserId","DueAt","Revision","CompletedAt") ON hub_management.work_tasks TO icfhub_test_runtime;
            GRANT UPDATE ("CompletedAt","CompletedByUserId") ON hub_management.work_checklist_items TO icfhub_test_runtime;
            GRANT UPDATE ("RevokedAt") ON hub_management.work_shares TO icfhub_test_runtime;
            GRANT UPDATE ("CompletedAt") ON hub_management.milestones TO icfhub_test_runtime;
            GRANT DELETE ON hub_management.team_members TO icfhub_test_runtime;
            GRANT UPDATE ("Status","Number","StartsOn","EndsOn","DocumentId","Revision") ON hub_management.contracts TO icfhub_test_runtime;
            GRANT UPDATE ("Name") ON hub_management.client_accounts TO icfhub_test_runtime;
            GRANT USAGE ON SCHEMA hub_catalog TO icfhub_test_runtime;
            GRANT SELECT ON hub_catalog.dimensions, hub_catalog.methodology_versions, hub_catalog.diagnostic_templates,
              hub_catalog.diagnostic_questions, hub_catalog.diagnostic_options TO icfhub_test_runtime;
            GRANT SELECT ON hub_catalog.methodology_dimensions TO icfhub_test_runtime;
            GRANT USAGE ON SCHEMA identity TO icfhub_test_runtime;
            GRANT USAGE ON SCHEMA hub_management TO icfhub_test_runtime;
            GRANT SELECT ON hub_management.organizations, hub_management.staff_roles,
              hub_management.staff_memberships TO icfhub_test_runtime;
            GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA identity TO icfhub_test_runtime;
            GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA identity TO icfhub_test_runtime;
            """);
        var tenantA = new Tenant(TenantA, "Empresa A fictícia", "Varejo");
        var tenantB = new Tenant(TenantB, "Empresa B fictícia", "Serviços");
        var member = new Membership(TenantA, UserA, MembershipRole.Viewer);
        member.UnitScopes.Add(new MembershipUnit(TenantA, UserA, UnitA));
        tenantA.Memberships.Add(member);
        tenantB.Memberships.Add(new Membership(TenantB, UserB, MembershipRole.Owner));
        tenantA.Units.Add(new BusinessUnit(UnitA, TenantA, "Matriz A", "Fictícia", "Responsável A"));
        tenantB.Units.Add(new BusinessUnit(UnitB, TenantB, "Matriz B", "Fictícia", "Responsável B"));
        db.Tenants.AddRange(tenantA, tenantB);
        db.Users.AddRange(new UserAccount(UserA, $"{UserA}@example.test", "Usuário A"), new UserAccount(UserB, $"{UserB}@example.test", "Usuário B"));
        foreach (var pair in new[] { (TenantA, UserA, UnitA), (TenantB, UserB, UnitB) })
        {
            var invitation = new AccessInvitation(Guid.NewGuid(), pair.Item1, "convite@example.test", MembershipRole.Viewer, DateTimeOffset.UtcNow.AddDays(1));
            invitation.UnitScopes.Add(new InvitationUnitScope(invitation.Id, pair.Item1, pair.Item3));
            db.AccessInvitations.Add(invitation);
            db.SupportAccessGrants.Add(new SupportAccessGrant(Guid.NewGuid(), pair.Item1, pair.Item2, "Teste fictício", "Diagnóstico", DateTimeOffset.UtcNow.AddHours(1)));
            db.AuditEntries.Add(new AuditEntry(Guid.NewGuid(), pair.Item1, pair.Item2, "test.seed", "tenant", pair.Item1.ToString(), null, null, null, null));
        }
        await db.SaveChangesAsync();
        builder.Username = "icfhub_test_runtime";
        builder.Password = "local-runtime-test-only";
        builder.MaxPoolSize = 1;
        // Test the transaction boundary even without the pool's normal reset safeguard.
        builder.NoResetOnClose = true;
        RuntimeConnectionString = builder.ConnectionString;
        Runtime = NpgsqlDataSource.Create(RuntimeConnectionString);
    }

    public async Task DisposeAsync()
    {
        if (Runtime is not null) await Runtime.DisposeAsync();
    }
}

[Trait("Category", "PostgresIntegration")]
[Collection("Postgres")]
public sealed class PostgresIsolationTests(PostgresFixture fixture)
{
    [PostgresFact]
    public async Task Import_payloads_are_isolated_by_tenant()
    {
        var batch = new DataImportBatch { TenantId = fixture.TenantB, RequestedByUserId = fixture.UserB, Status = "validating", Mapping = "{}" };
        await using (var admin = fixture.Admin())
        {
            admin.Add(batch);
            await admin.SaveChangesAsync();
            await admin.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO hub_client.metric_import_payloads (tenant_id, batch_id, format, content)
                VALUES ({fixture.TenantB}, {batch.Id}, 'csv', {new byte[] { 1, 2, 3 }})
                """);
        }
        await using var db = fixture.App();
        await using var scope = new PostgresRequestDataScope(db);
        await scope.BeginAsync(fixture.TenantA, fixture.UserA, default);
        var visible = await db.Database.SqlQuery<Guid>($"""
            SELECT batch_id AS "Value" FROM hub_client.metric_import_payloads WHERE batch_id = {batch.Id}
            """).ToListAsync();
        Assert.Empty(visible);
    }

    [PostgresFact]
    public async Task Import_queue_recovers_expired_leases_and_limits_attempts()
    {
        var batch = new DataImportBatch { TenantId = fixture.TenantB, RequestedByUserId = fixture.UserB, Status = "ready", Mapping = "{}" };
        var jobId = Guid.NewGuid();
        await using (var admin = fixture.Admin())
        {
            admin.Add(batch);
            await admin.SaveChangesAsync();
            await admin.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO hub_client.metric_import_jobs (id, tenant_id, batch_id, actor_id, status, attempts, lease_token, lease_until)
                VALUES ({jobId}, {fixture.TenantB}, {batch.Id}, {fixture.UserB}, 'running', 1, {Guid.NewGuid()}, now() - interval '1 minute')
                """);
        }
        await using (var db = fixture.App())
        await using (var scope = new PostgresRequestDataScope(db))
        {
            await scope.BeginAsync(fixture.TenantA, fixture.UserA, default);
            var visible = await db.Database.SqlQuery<Guid>($"SELECT id AS \"Value\" FROM hub_client.metric_import_jobs WHERE id = {jobId}").ToListAsync();
            Assert.Empty(visible);
        }
        await using (var db = fixture.App())
        {
            var claim = await MetricImportQueue.ClaimAsync(db, default, jobId);
            Assert.NotNull(claim);
            Assert.Equal(jobId, claim.JobId);
            Assert.Equal(2, claim.Attempts);
        }
        await using (var admin = fixture.Admin())
            await admin.Database.ExecuteSqlInterpolatedAsync($"UPDATE hub_client.metric_import_jobs SET attempts = 3, lease_until = now() - interval '1 minute' WHERE id = {jobId}");
        await using (var db = fixture.App())
        {
            var exhausted = await MetricImportQueue.ClaimAsync(db, default, jobId);
            Assert.NotNull(exhausted);
            Assert.Equal("failed", exhausted.Status);
            Assert.Equal(3, exhausted.Attempts);
        }
    }

    [PostgresFact]
    public async Task Metric_tables_enforce_tenant_isolation_at_the_database()
    {
        await using (var admin = fixture.Admin())
        {
            admin.Add(new MetricDefinition { TenantId = fixture.TenantA, Code = Guid.NewGuid().ToString(), Name = "Métrica A", Unit = "un" });
            admin.Add(new MetricDefinition { TenantId = fixture.TenantB, Code = Guid.NewGuid().ToString(), Name = "Métrica B", Unit = "un" });
            await admin.SaveChangesAsync();
        }
        await using var db = fixture.App();
        await using var scope = new PostgresRequestDataScope(db);
        await scope.BeginAsync(fixture.TenantA, fixture.UserA, default);
        var visible = await db.Set<MetricDefinition>().AsNoTracking().ToListAsync();
        Assert.Contains(visible, item => item.TenantId == fixture.TenantA);
        Assert.DoesNotContain(visible, item => item.TenantId == fixture.TenantB);
        db.Add(new MetricDefinition { TenantId = fixture.TenantB, Code = Guid.NewGuid().ToString(), Name = "Inválida", Unit = "un" });
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        Assert.Equal(PostgresErrorCodes.InsufficientPrivilege, Assert.IsType<PostgresException>(error.InnerException).SqlState);
    }

    [PostgresFact]
    public async Task Supabase_runtime_provisioning_is_repeatable_and_preserves_least_privilege()
    {
        await using var admin = fixture.Admin();
        var sql = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "supabase-provision-runtime.sql"));
        await admin.Database.ExecuteSqlRawAsync(sql);
        await admin.Database.ExecuteSqlRawAsync(sql);
        await admin.Database.OpenConnectionAsync();
        await using var command = admin.Database.GetDbConnection().CreateCommand();
        command.CommandText = """
            SELECT count(*) FROM pg_roles WHERE rolname = 'icfhub_runtime'
              AND NOT rolsuper AND NOT rolbypassrls AND NOT rolcreatedb AND NOT rolcreaterole
              AND NOT rolreplication AND NOT rolinherit
              AND has_table_privilege('icfhub_runtime', 'tenants', 'SELECT')
              AND has_table_privilege('icfhub_runtime', 'audit_entries', 'INSERT')
              AND NOT has_table_privilege('icfhub_runtime', 'audit_entries', 'DELETE')
              AND NOT has_table_privilege('icfhub_runtime', 'audit_entries', 'UPDATE')
              AND has_table_privilege('icfhub_runtime', 'hub_management.staff_memberships', 'SELECT')
              AND NOT has_table_privilege('icfhub_runtime', 'hub_management.staff_memberships', 'INSERT')
              AND has_table_privilege('icfhub_runtime', 'hub_management.opportunities', 'SELECT')
              AND has_table_privilege('icfhub_runtime', 'hub_management.opportunities', 'DELETE')
              AND EXISTS (SELECT 1 FROM pg_policies WHERE schemaname='hub_management'
                AND tablename='opportunities' AND policyname='import_delete' AND cmd='DELETE'
                AND qual LIKE '%work_import_owned%')
              AND has_table_privilege('icfhub_runtime', 'hub_client.metric_definitions', 'SELECT')
              AND has_table_privilege('icfhub_runtime', 'hub_client.metric_snapshots', 'INSERT')
              AND NOT has_table_privilege('icfhub_runtime', 'hub_client.metric_snapshots', 'UPDATE')
              AND has_table_privilege('icfhub_runtime', 'hub_client.goals', 'SELECT')
              AND has_table_privilege('icfhub_runtime', 'hub_client.goals', 'INSERT')
              AND NOT has_table_privilege('icfhub_runtime', 'hub_client.goals', 'UPDATE')
              AND NOT has_table_privilege('icfhub_runtime', 'hub_client.goals', 'DELETE')
              AND NOT has_table_privilege('icfhub_runtime', 'tenants', 'TRUNCATE');
            """;
        Assert.Equal(1L, await command.ExecuteScalarAsync());
    }

    [PostgresFact]
    public async Task Business_tables_force_rls_and_client_references_keep_the_tenant()
    {
        await using var db = fixture.Admin();
        var tables = await db.Database.SqlQueryRaw<long>("""
            SELECT count(*) AS "Value" FROM pg_class c
            JOIN pg_namespace n ON n.oid = c.relnamespace
            WHERE n.nspname IN ('hub_client', 'hub_management', 'hub_catalog') AND c.relkind = 'r'
            """).SingleAsync();
        var unsecured = await db.Database.SqlQueryRaw<long>("""
            SELECT count(*) AS "Value" FROM pg_class c
            JOIN pg_namespace n ON n.oid = c.relnamespace
            WHERE n.nspname IN ('hub_client', 'hub_management', 'hub_catalog') AND c.relkind = 'r'
              AND NOT (c.relrowsecurity AND c.relforcerowsecurity)
            """).SingleAsync();
        Assert.True(tables > 0);
        Assert.Equal(0L, unsecured);

        db.Set<Goal>().Add(new Goal
        {
            TenantId = fixture.TenantA, UnitId = fixture.UnitB, Title = "Meta fictícia",
            Status = "Teste", PeriodStart = new DateOnly(2026, 1, 1)
        });
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        Assert.Equal(PostgresErrorCodes.ForeignKeyViolation, Assert.IsType<PostgresException>(error.InnerException).SqlState);
    }

    [PostgresFact]
    public async Task Request_scope_rejects_administrative_database_credentials()
    {
        await using var db = fixture.Admin();
        await using var scope = new PostgresRequestDataScope(db);
        var error = await Assert.ThrowsAsync<PostgresException>(() => scope.BeginAsync(fixture.TenantA, fixture.UserA, default));
        Assert.Equal(PostgresErrorCodes.InsufficientPrivilege, error.SqlState);
    }

    [PostgresFact]
    public async Task Runtime_is_neither_superuser_nor_owner_and_rls_is_forced_on_all_tables()
    {
        await using var connection = await fixture.Runtime.OpenConnectionAsync();
        await using var command = new NpgsqlCommand("""
            SELECT count(*) FROM pg_roles WHERE rolname = current_user AND NOT rolsuper AND NOT rolbypassrls;
            """, connection);
        Assert.Equal(1L, await command.ExecuteScalarAsync());
        command.CommandText = """
            SELECT count(*) FROM pg_class WHERE relname IN ('tenants','users','memberships','business_units',
              'membership_units','access_invitations','invitation_unit_scopes','support_access_grants','audit_entries')
              AND relrowsecurity AND relforcerowsecurity AND relowner <> (SELECT oid FROM pg_roles WHERE rolname = current_user);
            """;
        Assert.Equal(9L, await command.ExecuteScalarAsync());
    }

    [PostgresFact]
    public async Task Missing_context_denies_all_tenant_and_identity_reads()
    {
        await using var db = fixture.App();
        Assert.Empty(await db.Tenants.ToListAsync());
        Assert.Empty(await db.Users.ToListAsync());
        Assert.Empty(await db.BusinessUnits.ToListAsync());
    }

    [PostgresFact]
    public async Task Tenant_scope_hides_other_tenant_in_every_table_and_preserves_unit_scope()
    {
        await using var db = fixture.App();
        await using var scope = new PostgresRequestDataScope(db);
        await scope.BeginAsync(fixture.TenantA, fixture.UserA, default);
        Assert.Contains(await db.Tenants.ToListAsync(), item => item.Id == fixture.TenantA);
        Assert.DoesNotContain(await db.Tenants.ToListAsync(), item => item.Id == fixture.TenantB);
        Assert.All(await db.BusinessUnits.ToListAsync(), item => Assert.Equal(fixture.TenantA, item.TenantId));
        Assert.All(await db.Memberships.ToListAsync(), item => Assert.Equal(fixture.TenantA, item.TenantId));
        Assert.All(await db.MembershipUnits.ToListAsync(), item => Assert.Equal(fixture.TenantA, item.TenantId));
        Assert.All(await db.AccessInvitations.ToListAsync(), item => Assert.Equal(fixture.TenantA, item.TenantId));
        Assert.All(await db.InvitationUnitScopes.ToListAsync(), item => Assert.Equal(fixture.TenantA, item.TenantId));
        Assert.All(await db.SupportAccessGrants.ToListAsync(), item => Assert.Equal(fixture.TenantA, item.TenantId));
        Assert.All(await db.AuditEntries.ToListAsync(), item => Assert.Equal(fixture.TenantA, item.TenantId));
        Assert.Single(await db.Users.ToListAsync(), item => item.Id == fixture.UserA);
        var membership = await new AccessService(new EfAccessRepository(db)).RequireMembershipAsync(fixture.TenantA, fixture.UserA, default);
        Assert.True(AccessPolicy.CanAccessUnit(membership, fixture.UnitA));
        Assert.False(AccessPolicy.CanAccessUnit(membership, fixture.UnitB));
    }

    [PostgresFact]
    public async Task Rls_rejects_foreign_tenant_insert()
    {
        await using var db = fixture.App();
        await using var scope = new PostgresRequestDataScope(db);
        await scope.BeginAsync(fixture.TenantA, fixture.UserA, default);
        db.BusinessUnits.Add(new BusinessUnit(Guid.NewGuid(), fixture.TenantB, "Intrusão fictícia", "Teste", "Teste"));
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        Assert.Equal(PostgresErrorCodes.InsufficientPrivilege, Assert.IsType<PostgresException>(error.InnerException).SqlState);
    }

    [PostgresFact]
    public async Task Database_rejects_unit_reference_from_another_tenant()
    {
        await using var db = fixture.App();
        await using var scope = new PostgresRequestDataScope(db);
        await scope.BeginAsync(fixture.TenantA, fixture.UserA, default);
        db.MembershipUnits.Add(new MembershipUnit(fixture.TenantA, fixture.UserA, fixture.UnitB));
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        Assert.Equal(PostgresErrorCodes.ForeignKeyViolation, Assert.IsType<PostgresException>(error.InnerException).SqlState);
    }

    [PostgresFact]
    public async Task Bootstrap_and_audit_commit_together_and_reuse_existing_identity()
    {
        Guid tenantId;
        await using (var db = fixture.App())
        {
            await using var scope = new PostgresRequestDataScope(db);
            await scope.BeginAsync(null, fixture.UserA, default);
            var tenant = await new AccessService(new EfAccessRepository(db)).CreateTenantAsync(fixture.UserA, $"{fixture.UserA}@example.test", "Bootstrap fictício", "Varejo", default);
            tenantId = tenant.Id;
            await new AuditService(new EfAuditWriter(db)).RecordAsync(tenant.Id, fixture.UserA, "tenant.created", "tenant", tenant.Id.ToString(), new(null, null, "test"), null, default);
            await scope.CommitAsync(default);
        }
        await using var admin = fixture.Admin();
        Assert.True(await admin.Tenants.AnyAsync(item => item.Id == tenantId));
        Assert.True(await admin.AuditEntries.AnyAsync(item => item.TenantId == tenantId));
        Assert.True(await admin.Memberships.AnyAsync(item => item.TenantId == tenantId && item.UserId == fixture.UserA));
        Assert.Equal(1, await admin.Users.CountAsync(item => item.Id == fixture.UserA));
    }

    [PostgresFact]
    public async Task Audit_failure_rolls_back_already_saved_business_changes()
    {
        Guid tenantId;
        await using (var db = fixture.App())
        {
            await using var scope = new PostgresRequestDataScope(db);
            await scope.BeginAsync(null, fixture.UserA, default);
            var tenant = await new AccessService(new EfAccessRepository(db)).CreateTenantAsync(fixture.UserA, $"{fixture.UserA}@example.test", "Rollback fictício", "Varejo", default);
            tenantId = tenant.Id;
            await Assert.ThrowsAsync<DbUpdateException>(() => new AuditService(new EfAuditWriter(db)).RecordAsync(
                tenant.Id, fixture.UserA, new string('x', 121), "tenant", tenant.Id.ToString(), new(null, null, "test"), null, default));
        }
        await using var admin = fixture.Admin();
        Assert.False(await admin.Tenants.AnyAsync(item => item.Id == tenantId));
        Assert.False(await admin.Memberships.AnyAsync(item => item.TenantId == tenantId));
        Assert.False(await admin.AuditEntries.AnyAsync(item => item.TenantId == tenantId));
    }

    [PostgresFact]
    public async Task Pooled_connection_does_not_leak_transaction_context()
    {
        int firstPid;
        await using (var db = fixture.App())
        {
            await using var scope = new PostgresRequestDataScope(db);
            await scope.BeginAsync(fixture.TenantA, fixture.UserA, default);
            firstPid = await BackendPid(db);
            await scope.CommitAsync(default);
        }
        await using var next = fixture.App();
        await next.Database.OpenConnectionAsync();
        Assert.Equal(firstPid, await BackendPid(next));
        Assert.Empty(await next.Tenants.ToListAsync());
        Assert.Empty(await next.Users.ToListAsync());
    }

    [PostgresFact]
    public async Task Real_request_filter_denies_nonmember_before_action()
    {
        await using var db = fixture.App();
        var route = new RouteData();
        route.Values["tenantId"] = fixture.TenantB;
        var action = new ActionContext(new DefaultHttpContext(), route, new ActionDescriptor(), new ModelStateDictionary());
        var context = new ActionExecutingContext(action, new List<IFilterMetadata>(), new Dictionary<string, object?>(), new object());
        var filter = new TenantRequestFilter(new TestUser(fixture.UserA), new AccessService(new EfAccessRepository(db)), new PostgresRequestDataScope(db));
        await filter.OnActionExecutionAsync(context, () => throw new Exception("Ação não deve executar."));
        Assert.Equal(403, Assert.IsType<StatusCodeResult>(context.Result).StatusCode);
        Assert.Null(db.Database.CurrentTransaction);
    }

    [PostgresFact]
    public async Task Audit_log_cannot_be_updated_or_deleted_by_runtime_role()
    {
        await using var db = fixture.App();
        await using var scope = new PostgresRequestDataScope(db);
        await scope.BeginAsync(fixture.TenantA, fixture.UserA, default);
        var error = await Assert.ThrowsAsync<PostgresException>(() => db.Database.ExecuteSqlRawAsync("DELETE FROM audit_entries"));
        Assert.Equal(PostgresErrorCodes.InsufficientPrivilege, error.SqlState);
    }

    private static async Task<int> BackendPid(AppDbContext db)
    {
        await using var command = db.Database.GetDbConnection().CreateCommand();
        command.CommandText = "SELECT pg_backend_pid()";
        return (int)(await command.ExecuteScalarAsync())!;
    }

    private sealed record TestUser(Guid UserId) : ICurrentUserContext
    {
        public bool IsAuthenticated => true;
    }
}
