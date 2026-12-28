-- Executar APÓS as migrations, em um projeto Supabase dedicado ao ICF Hub.
-- Não contém senha; o administrador deve definir a senha e habilitar LOGIN
-- por canal seguro antes de configurar a connection string no Railway.
-- Não altera auth.users, Storage ou quaisquer tabelas nativas do Supabase.
DO $provision$
DECLARE
    external_role text;
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'icfhub_runtime') THEN
        CREATE ROLE icfhub_runtime NOLOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE
            NOREPLICATION NOBYPASSRLS NOINHERIT;
    END IF;
    IF EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'icfhub_runtime'
        AND (rolsuper OR rolbypassrls OR rolcreatedb OR rolcreaterole OR rolreplication)) THEN
        RAISE EXCEPTION 'icfhub_runtime already exists with unsafe privileges; reconcile before deployment';
    END IF;
    IF EXISTS (SELECT 1 FROM pg_auth_members m JOIN pg_roles r ON r.oid = m.member
        WHERE r.rolname = 'icfhub_runtime') THEN
        RAISE EXCEPTION 'icfhub_runtime must not inherit migration or Supabase roles';
    END IF;
    EXECUTE format('GRANT CONNECT ON DATABASE %I TO icfhub_runtime', current_database());
    -- Prevent direct access through the Supabase Data API or a service key.
    FOREACH external_role IN ARRAY ARRAY['anon', 'authenticated', 'service_role', 'PUBLIC'] LOOP
        IF external_role = 'PUBLIC' OR EXISTS (SELECT 1 FROM pg_roles WHERE rolname = external_role) THEN
            EXECUTE 'REVOKE ALL ON tenants, users, memberships, business_units, membership_units, '
                || 'access_invitations, invitation_unit_scopes, support_access_grants, audit_entries FROM '
                || CASE WHEN external_role = 'PUBLIC' THEN 'PUBLIC' ELSE quote_ident(external_role) END;
        END IF;
    END LOOP;
END $provision$;

GRANT USAGE ON SCHEMA public TO icfhub_runtime;
GRANT SELECT, INSERT, UPDATE, DELETE ON tenants, users, memberships, business_units,
    membership_units, access_invitations, invitation_unit_scopes, support_access_grants TO icfhub_runtime;
REVOKE ALL ON audit_entries FROM icfhub_runtime;
GRANT SELECT, INSERT ON audit_entries TO icfhub_runtime;
GRANT USAGE ON SCHEMA hub_client TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.metric_definitions, hub_client.metric_snapshots TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.data_import_batches, hub_client.data_import_rows TO icfhub_runtime;
GRANT UPDATE ("Status") ON hub_client.data_import_batches TO icfhub_runtime;
GRANT SELECT, INSERT, UPDATE ON hub_client.metric_import_payloads TO icfhub_runtime;
GRANT SELECT, INSERT, UPDATE ON hub_client.metric_import_jobs TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.diagnostics, hub_client.diagnostic_answers TO icfhub_runtime;
GRANT UPDATE ("Status") ON hub_client.diagnostics TO icfhub_runtime;
GRANT UPDATE ("DiagnosticOptionId", "Response", "AnsweredByUserId") ON hub_client.diagnostic_answers TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.diagnostic_evidence TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.diagnostic_runs, hub_client.dimension_scores TO icfhub_runtime;
GRANT UPDATE ("Status", "StartedAt", "CompletedAt", "Failure") ON hub_client.diagnostic_runs TO icfhub_runtime;
GRANT SELECT, INSERT, UPDATE ON hub_client.diagnostic_jobs TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.diagnostic_review_versions TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.diagnostic_priorities TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.support_requests, hub_client.action_plans, hub_client.action_items, hub_client.diagnostic_guidance_followups TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.goals, hub_client.diagnostic_goal_links TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.plan_execution_context TO icfhub_runtime;
GRANT UPDATE ("GoalId", "Status", "Title") ON hub_client.action_plans TO icfhub_runtime;
GRANT UPDATE ("Title", "Description", "DimensionId", "AssigneeUserId", "DueAt", "Status", "Priority") ON hub_client.action_items TO icfhub_runtime;
GRANT UPDATE ("CompletedAt") ON hub_client.action_items TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.action_evidence, hub_client.action_changes TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.notifications, hub_client.notification_deliveries, hub_client.notification_action_links TO icfhub_runtime;
GRANT UPDATE ("ReadAt") ON hub_client.notifications TO icfhub_runtime;
GRANT UPDATE ("Status", "Attempts", "DeliveredAt", "Failure") ON hub_client.notification_deliveries TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_management.client_accounts TO icfhub_runtime;
GRANT UPDATE ("Status") ON hub_management.client_accounts TO icfhub_runtime;
GRANT SELECT ON hub_management.consultants, hub_management.consultant_assignments,
  hub_management.capacity_declarations, hub_management.portfolio_health_records TO icfhub_runtime;
GRANT INSERT ON hub_management.consultant_assignments, hub_management.consultative_notes TO icfhub_runtime;
GRANT UPDATE ("EndsAt") ON hub_management.consultant_assignments TO icfhub_runtime;
GRANT SELECT ON hub_management.consultative_notes TO icfhub_runtime;
GRANT EXECUTE ON FUNCTION hub_management.portfolio_manager(uuid), hub_management.portfolio_consultant(uuid) TO icfhub_runtime;
GRANT INSERT ON hub_management.capacity_declarations, hub_management.support_events TO icfhub_runtime;
GRANT INSERT ON hub_management.portfolio_health_records TO icfhub_runtime;
GRANT SELECT ON hub_management.support_events TO icfhub_runtime;
GRANT SELECT ("TenantId", "Provider", "Status") ON hub_client.integration_connections TO icfhub_runtime;
GRANT UPDATE ("Status") ON hub_client.support_requests TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_catalog.subscription_plans, hub_catalog.subscription_plan_versions,
  hub_catalog.xp_rule_versions, hub_catalog.achievements TO icfhub_runtime;
GRANT EXECUTE ON FUNCTION hub_management.catalog_admin() TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_management.catalog_publications TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.missions, hub_client.mission_assignments, hub_client.mission_progress,
  hub_client.xp_events, hub_client.user_achievements, hub_client.tenant_subscriptions, hub_client.subscription_requests TO icfhub_runtime;
GRANT UPDATE ("Status", "ReviewedByUserId", "ReviewedAt") ON hub_client.subscription_requests TO icfhub_runtime;
GRANT UPDATE ("EndsAt", "Status") ON hub_client.tenant_subscriptions TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.subscription_request_context TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.ai_runs, hub_client.ai_drafts, hub_client.coach_jobs, hub_client.coach_results,
  hub_client.coach_reviews, hub_client.coach_applications TO icfhub_runtime;
GRANT UPDATE ("Status", "CompletedAt") ON hub_client.ai_runs TO icfhub_runtime;
GRANT UPDATE ("Content", "ReviewedByUserId", "ReviewedAt", "Decision") ON hub_client.ai_drafts TO icfhub_runtime;
GRANT UPDATE ("status", "attempts", "lease_token", "lease_until") ON hub_client.coach_jobs TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.privacy_cases, hub_client.privacy_retention,
  hub_client.privacy_disposals, hub_client.privacy_incidents TO icfhub_runtime;
GRANT UPDATE (status, reviewer_id, review_reason, reviewed_at, result, outcome, completed_at)
  ON hub_client.privacy_cases TO icfhub_runtime;
GRANT UPDATE (status, updated_at) ON hub_client.privacy_incidents TO icfhub_runtime;
GRANT EXECUTE ON FUNCTION hub_management.crm_can(uuid,text) TO icfhub_runtime;
GRANT SELECT ON hub_catalog.staff_capabilities, hub_management.staff_role_capabilities TO icfhub_runtime;
GRANT INSERT, DELETE ON hub_management.staff_role_capabilities TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_management.prospect_companies, hub_management.contacts, hub_management.leads,
  hub_management.pipelines, hub_management.pipeline_stages, hub_management.opportunities,
  hub_management.opportunity_stage_changes, hub_management.opportunity_contacts, hub_management.proposals,
  hub_management.proposal_versions, hub_management.commercial_activities, hub_management.opportunity_conversions,
  hub_management.crm_events, hub_management.contracts, hub_management.client_onboardings TO icfhub_runtime;
GRANT UPDATE ("PipelineStageId","OwnerUserId","Amount","Currency","ExpectedCloseOn","ClosedAt","LossReason")
  ON hub_management.opportunities TO icfhub_runtime;
GRANT UPDATE ("Position") ON hub_management.pipeline_stages TO icfhub_runtime;
GRANT UPDATE ("CompletedAt") ON hub_management.commercial_activities TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_management.crm_retired_stages, hub_management.crm_files, hub_management.internal_files TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.privacy_denials, hub_management.crm_link_intents TO icfhub_runtime;
GRANT SELECT, INSERT, UPDATE ON hub_client.privacy_unit_owner_clock TO icfhub_runtime;
GRANT UPDATE (consumed_at,tenant_id) ON hub_management.crm_link_intents TO icfhub_runtime;
GRANT UPDATE ("TenantId") ON hub_management.client_accounts TO icfhub_runtime;
GRANT EXECUTE ON FUNCTION hub_management.work_can(uuid,text), hub_management.work_staff(uuid,uuid),
  hub_management.work_linked(uuid,uuid), hub_management.work_scope(uuid,uuid), hub_management.work_project_scope(uuid,uuid),
  hub_management.work_task_scope(uuid,uuid), hub_management.work_file_scope(uuid,uuid) TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_management.service_offerings, hub_management.contract_services, hub_management.client_onboarding_steps,
  hub_management.teams, hub_management.team_members, hub_management.projects, hub_management.milestones,
  hub_management.work_tasks, hub_management.work_checklist_items, hub_management.work_task_comments,
  hub_management.work_task_changes, hub_management.work_task_attachments, hub_management.work_shares,
  hub_management.work_events, hub_management.work_files TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_management.work_intelligence_links TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.metric_interpretations TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.metric_alert_rules TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.commercial_observations TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.xp_verifications TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_client.diagnostic_assessments, hub_client.diagnostic_publications TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_management.connection_decisions TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_catalog.commercial_offers TO icfhub_runtime;
GRANT UPDATE (revoked_at,revoked_by) ON hub_management.work_intelligence_links TO icfhub_runtime;
GRANT SELECT, INSERT ON hub_management.work_blueprints, hub_management.work_schedules,
  hub_management.work_occurrences, hub_management.work_rules, hub_management.work_rule_runs,
  hub_management.work_blueprint_instances, hub_management.work_import_batches, hub_management.work_import_rows,
  hub_management.work_external_refs, hub_management.work_transition TO icfhub_runtime;
GRANT UPDATE (next_date,status) ON hub_management.work_schedules TO icfhub_runtime;
GRANT UPDATE (status,approved_by,approved_at) ON hub_management.work_rules TO icfhub_runtime;
GRANT UPDATE (status,approved_by,applied_at,reverted_at) ON hub_management.work_import_batches TO icfhub_runtime;
GRANT UPDATE (status,error,local_id) ON hub_management.work_import_rows TO icfhub_runtime;
GRANT UPDATE (reverted_at) ON hub_management.work_external_refs TO icfhub_runtime;
GRANT EXECUTE ON FUNCTION hub_management.work_import_owned(uuid,text,uuid) TO icfhub_runtime;
GRANT EXECUTE ON FUNCTION hub_management.work_rule_authorized(uuid,uuid) TO icfhub_runtime;
GRANT DELETE ON hub_management.client_accounts, hub_management.contacts, hub_management.opportunities,
  hub_management.work_tasks, hub_management.work_task_attachments, hub_management.work_task_comments TO icfhub_runtime;
GRANT UPDATE ("Title","Status","OwnerUserId","DueOn","Revision") ON hub_management.projects TO icfhub_runtime;
GRANT UPDATE ("Title","Description","Status","Priority","AssigneeUserId","DueAt","Revision","CompletedAt") ON hub_management.work_tasks TO icfhub_runtime;
GRANT UPDATE ("CompletedAt","CompletedByUserId") ON hub_management.work_checklist_items TO icfhub_runtime;
GRANT UPDATE ("RevokedAt") ON hub_management.work_shares TO icfhub_runtime;
GRANT UPDATE ("CompletedAt") ON hub_management.milestones TO icfhub_runtime;
GRANT DELETE ON hub_management.team_members TO icfhub_runtime;
GRANT UPDATE ("Status","Number","StartsOn","EndsOn","DocumentId","Revision") ON hub_management.contracts TO icfhub_runtime;
GRANT UPDATE ("Name") ON hub_management.client_accounts TO icfhub_runtime;
GRANT USAGE ON SCHEMA hub_catalog TO icfhub_runtime;
GRANT SELECT ON hub_catalog.dimensions, hub_catalog.methodology_versions, hub_catalog.diagnostic_templates,
    hub_catalog.diagnostic_questions, hub_catalog.diagnostic_options TO icfhub_runtime;
GRANT SELECT ON hub_catalog.methodology_dimensions TO icfhub_runtime;

GRANT USAGE ON SCHEMA hub_management TO icfhub_runtime;
GRANT SELECT ON hub_management.organizations, hub_management.staff_roles,
    hub_management.staff_memberships TO icfhub_runtime;

-- A store de identidade é global à API e não deve ser exposta na Data API.
-- Aplicar a migration AccountDbContext antes de usar login de produção.
DO $identity$
BEGIN
    IF to_regclass('identity."AspNetUsers"') IS NOT NULL THEN
        GRANT USAGE ON SCHEMA identity TO icfhub_runtime;
        GRANT SELECT, INSERT, UPDATE, DELETE ON identity."AspNetUsers", identity."AspNetRoles",
            identity."AspNetUserClaims", identity."AspNetUserLogins", identity."AspNetUserRoles",
            identity."AspNetUserTokens", identity."AspNetRoleClaims" TO icfhub_runtime;
        GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA identity TO icfhub_runtime;
        IF to_regclass('identity."AccountEmailMessages"') IS NOT NULL THEN
            GRANT SELECT, INSERT ON identity."AccountEmailMessages" TO icfhub_runtime;
        END IF;
    END IF;
END $identity$;

-- A senha NÃO deve entrar no Git, frontend, logs ou nesta migration.
-- Depois de provisionar por canal seguro: ALTER ROLE icfhub_runtime LOGIN;
