using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270101000000_ManagementPortfolio")]
public sealed class ManagementPortfolio : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        CREATE FUNCTION hub_management.portfolio_manager(org uuid) RETURNS boolean
        LANGUAGE sql STABLE AS $$
          SELECT EXISTS (SELECT 1 FROM hub_management.staff_memberships m
            JOIN hub_management.staff_roles r ON r."OrganizationId" = m."OrganizationId" AND r."Id" = m."RoleId"
            JOIN hub_management.organizations o ON o."Id" = m."OrganizationId"
            WHERE m."OrganizationId" = org AND o."Slug" = 'ilimit'
              AND m."UserId"::text = current_setting('app.user_id', true) AND m."Status" = 'Active'
              AND lower(r."Code") IN ('manager','administrator','admin','gestor'))
        $$;
        CREATE FUNCTION hub_management.portfolio_consultant(org uuid) RETURNS uuid
        LANGUAGE sql STABLE AS $$
          SELECT c."Id" FROM hub_management.consultants c
          JOIN hub_management.staff_memberships m ON m."OrganizationId" = c."OrganizationId" AND m."UserId" = c."UserId"
          JOIN hub_management.staff_roles r ON r."OrganizationId" = m."OrganizationId" AND r."Id" = m."RoleId"
          JOIN hub_management.organizations o ON o."Id" = m."OrganizationId"
          WHERE c."OrganizationId" = org AND c."UserId"::text = current_setting('app.user_id', true)
            AND m."Status" = 'Active' AND o."Slug" = 'ilimit' AND lower(r."Code") IN ('consultant','consultor')
            AND c."Status" = 'active' LIMIT 1
        $$;
        -- Avoid recursive consultant policies by resolving the current staff identity directly.
        CREATE POLICY portfolio_consultants ON hub_management.consultants FOR SELECT
          USING (hub_management.portfolio_manager("OrganizationId")
            OR ("UserId"::text = current_setting('app.user_id', true) AND EXISTS (
              SELECT 1 FROM hub_management.staff_memberships m WHERE m."OrganizationId" = consultants."OrganizationId" AND m."UserId" = consultants."UserId")));
        CREATE POLICY portfolio_assignments ON hub_management.consultant_assignments
          USING (hub_management.portfolio_manager("OrganizationId")
            OR consultant_assignments."ConsultantId" = hub_management.portfolio_consultant("OrganizationId"))
          WITH CHECK (hub_management.portfolio_manager("OrganizationId"));
        CREATE POLICY portfolio_accounts ON hub_management.client_accounts FOR SELECT
          USING (hub_management.portfolio_manager("OrganizationId") OR EXISTS (
            SELECT 1 FROM hub_management.consultant_assignments a JOIN hub_management.consultants c
              ON c."OrganizationId" = a."OrganizationId" AND c."Id" = a."ConsultantId"
            WHERE a."OrganizationId" = client_accounts."OrganizationId" AND a."ClientAccountId" = client_accounts."Id"
              AND c."UserId"::text = current_setting('app.user_id', true) AND c."Status" = 'active'
              AND a."StartsAt" <= now() AND (a."EndsAt" IS NULL OR a."EndsAt" > now())));
        CREATE POLICY portfolio_health ON hub_management.portfolio_health_records FOR SELECT
          USING (hub_management.portfolio_manager("OrganizationId") OR EXISTS (
            SELECT 1 FROM hub_management.client_accounts a WHERE a."OrganizationId" = portfolio_health_records."OrganizationId"
              AND a."Id" = portfolio_health_records."ClientAccountId"));
        CREATE POLICY portfolio_health_write ON hub_management.portfolio_health_records FOR INSERT
          WITH CHECK (hub_management.portfolio_manager("OrganizationId")
            AND "RecordedByUserId"::text = current_setting('app.user_id', true));
        CREATE POLICY portfolio_capacity ON hub_management.capacity_declarations FOR SELECT
          USING (hub_management.portfolio_manager("OrganizationId") OR EXISTS (
            SELECT 1 FROM hub_management.consultants c WHERE c."OrganizationId" = capacity_declarations."OrganizationId"
              AND c."Id" = capacity_declarations."ConsultantId"));
        -- Client owners explicitly opt in to linking their own tenant to iLimit.
        CREATE POLICY portfolio_owner_org ON hub_management.organizations FOR SELECT
          USING ("Slug" = 'ilimit' AND EXISTS (SELECT 1 FROM public.memberships m
            WHERE m."TenantId"::text = current_setting('app.tenant_id', true)
              AND m."UserId"::text = current_setting('app.user_id', true) AND m."Status" = 'Active'
              AND m."Role" IN ('Owner','Administrator')));
        CREATE POLICY portfolio_owner_account ON hub_management.client_accounts
          USING ("TenantId"::text = current_setting('app.tenant_id', true) AND EXISTS (
            SELECT 1 FROM public.memberships m WHERE m."TenantId" = client_accounts."TenantId"
              AND m."UserId"::text = current_setting('app.user_id', true) AND m."Status" = 'Active'
              AND m."Role" IN ('Owner','Administrator')))
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true)
            AND EXISTS (SELECT 1 FROM public.memberships m WHERE m."TenantId" = client_accounts."TenantId"
              AND m."UserId"::text = current_setting('app.user_id', true) AND m."Status" = 'Active'
              AND m."Role" IN ('Owner','Administrator'))
            AND EXISTS (SELECT 1 FROM hub_management.organizations o WHERE o."Id" = client_accounts."OrganizationId" AND o."Slug" = 'ilimit'));
        CREATE TABLE hub_management.consultative_notes (
          id uuid PRIMARY KEY, organization_id uuid NOT NULL, account_id uuid NOT NULL, tenant_id uuid NOT NULL,
          diagnostic_id uuid NOT NULL, plan_id uuid, kind text NOT NULL CHECK (kind IN ('review','comment')),
          body text NOT NULL CHECK (length(body) BETWEEN 1 AND 2000), author_id uuid NOT NULL,
          created_at timestamptz NOT NULL DEFAULT now(),
          FOREIGN KEY (organization_id, account_id) REFERENCES hub_management.client_accounts ("OrganizationId", "Id"),
          FOREIGN KEY (tenant_id, diagnostic_id) REFERENCES hub_client.diagnostics ("TenantId", "Id"),
          FOREIGN KEY (tenant_id, plan_id) REFERENCES hub_client.action_plans ("TenantId", "Id")
        );
        ALTER TABLE hub_management.consultative_notes ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_management.consultative_notes FORCE ROW LEVEL SECURITY;
        CREATE POLICY consultative_note_scope ON hub_management.consultative_notes
          USING (tenant_id::text = current_setting('app.tenant_id', true))
          WITH CHECK (tenant_id::text = current_setting('app.tenant_id', true)
            AND author_id::text = current_setting('app.user_id', true));
        CREATE POLICY capacity_declare ON hub_management.capacity_declarations FOR INSERT
          WITH CHECK (("DeclaredByUserId"::text = current_setting('app.user_id', true))
            AND (hub_management.portfolio_manager("OrganizationId")
              OR "ConsultantId" = hub_management.portfolio_consultant("OrganizationId")));
        CREATE POLICY support_management_update ON hub_client.support_requests FOR UPDATE
          USING ("TenantId"::text = current_setting('app.tenant_id', true) AND EXISTS (
            SELECT 1 FROM hub_management.client_accounts a WHERE a."TenantId" = support_requests."TenantId"))
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true) AND EXISTS (
            SELECT 1 FROM hub_management.client_accounts a WHERE a."TenantId" = support_requests."TenantId"));
        CREATE TABLE hub_management.support_events (
          id uuid PRIMARY KEY, tenant_id uuid NOT NULL, request_id uuid NOT NULL, actor_id uuid NOT NULL,
          previous_status text NOT NULL, status text NOT NULL, created_at timestamptz NOT NULL DEFAULT now(),
          FOREIGN KEY (tenant_id, request_id) REFERENCES hub_client.support_requests ("TenantId", "Id")
        );
        ALTER TABLE hub_management.support_events ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_management.support_events FORCE ROW LEVEL SECURITY;
        CREATE POLICY support_event_scope ON hub_management.support_events
          USING (tenant_id::text = current_setting('app.tenant_id', true))
          WITH CHECK (tenant_id::text = current_setting('app.tenant_id', true)
            AND actor_id::text = current_setting('app.user_id', true));
        REVOKE ALL ON FUNCTION hub_management.portfolio_manager(uuid), hub_management.portfolio_consultant(uuid) FROM PUBLIC;
        """);

    protected override void Down(MigrationBuilder m) => m.Sql("""
        DROP TABLE hub_management.support_events;
        DROP POLICY support_management_update ON hub_client.support_requests;
        DROP POLICY capacity_declare ON hub_management.capacity_declarations;
        DROP TABLE hub_management.consultative_notes;
        DROP POLICY portfolio_owner_account ON hub_management.client_accounts;
        DROP POLICY portfolio_owner_org ON hub_management.organizations;
        DROP POLICY portfolio_capacity ON hub_management.capacity_declarations;
        DROP POLICY portfolio_health ON hub_management.portfolio_health_records;
        DROP POLICY portfolio_health_write ON hub_management.portfolio_health_records;
        DROP POLICY portfolio_accounts ON hub_management.client_accounts;
        DROP POLICY portfolio_assignments ON hub_management.consultant_assignments;
        DROP POLICY portfolio_consultants ON hub_management.consultants;
        DROP FUNCTION hub_management.portfolio_consultant(uuid), hub_management.portfolio_manager(uuid);
        """);
}
