using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270104000000_EngagementSubscriptions")]
public sealed class EngagementSubscriptions : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        CREATE FUNCTION hub_management.catalog_admin() RETURNS boolean LANGUAGE sql STABLE AS $$
          SELECT EXISTS (SELECT 1 FROM hub_management.staff_memberships m
            JOIN hub_management.staff_roles r ON r."OrganizationId" = m."OrganizationId" AND r."Id" = m."RoleId"
            JOIN hub_management.organizations o ON o."Id" = m."OrganizationId"
            WHERE m."UserId"::text = current_setting('app.user_id', true) AND m."Status" = 'Active'
              AND o."Slug" = 'ilimit' AND lower(r."Code") IN ('administrator','admin'))
        $$;
        REVOKE ALL ON FUNCTION hub_management.catalog_admin() FROM PUBLIC;
        CREATE POLICY plan_catalog_read ON hub_catalog.subscription_plans FOR SELECT USING (true);
        CREATE POLICY version_catalog_read ON hub_catalog.subscription_plan_versions FOR SELECT USING ("PublishedAt" IS NOT NULL OR hub_management.catalog_admin());
        CREATE POLICY xp_catalog_read ON hub_catalog.xp_rule_versions FOR SELECT USING ("Status" = 'published' OR hub_management.catalog_admin());
        CREATE POLICY achievement_catalog_read ON hub_catalog.achievements FOR SELECT USING (true);
        CREATE POLICY plan_catalog_write ON hub_catalog.subscription_plans FOR INSERT WITH CHECK (hub_management.catalog_admin());
        CREATE POLICY version_catalog_write ON hub_catalog.subscription_plan_versions FOR INSERT WITH CHECK (hub_management.catalog_admin());
        CREATE POLICY xp_catalog_write ON hub_catalog.xp_rule_versions FOR INSERT WITH CHECK (hub_management.catalog_admin());
        CREATE POLICY achievement_catalog_write ON hub_catalog.achievements FOR INSERT WITH CHECK (hub_management.catalog_admin());
        DO $policies$
        DECLARE t text;
        BEGIN
          FOREACH t IN ARRAY ARRAY['missions','mission_assignments','mission_progress','xp_events','user_achievements'] LOOP
            EXECUTE format('CREATE POLICY engagement_tenant ON hub_client.%I USING ("TenantId"::text = current_setting(''app.tenant_id'', true)) WITH CHECK ("TenantId"::text = current_setting(''app.tenant_id'', true))', t);
          END LOOP;
        END $policies$;
        CREATE POLICY subscription_read ON hub_client.tenant_subscriptions FOR SELECT
          USING ("TenantId"::text = current_setting('app.tenant_id', true));
        CREATE POLICY subscription_admin ON hub_client.tenant_subscriptions
          USING ("TenantId"::text = current_setting('app.tenant_id', true) AND hub_management.catalog_admin())
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true) AND hub_management.catalog_admin());
        CREATE POLICY request_read ON hub_client.subscription_requests FOR SELECT
          USING ("TenantId"::text = current_setting('app.tenant_id', true));
        CREATE POLICY request_create ON hub_client.subscription_requests FOR INSERT
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true)
            AND "RequestedByUserId"::text = current_setting('app.user_id', true) AND "Status" = 'requested');
        CREATE POLICY request_review ON hub_client.subscription_requests FOR UPDATE
          USING ("TenantId"::text = current_setting('app.tenant_id', true) AND hub_management.catalog_admin())
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true) AND hub_management.catalog_admin()
            AND "ReviewedByUserId"::text = current_setting('app.user_id', true));
        CREATE TABLE hub_client.subscription_request_context (
          tenant_id uuid NOT NULL, request_id uuid NOT NULL, details text NOT NULL CHECK (length(details) BETWEEN 1 AND 2000),
          PRIMARY KEY (tenant_id, request_id),
          FOREIGN KEY (tenant_id, request_id) REFERENCES hub_client.subscription_requests ("TenantId", "Id")
        );
        ALTER TABLE hub_client.subscription_request_context ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.subscription_request_context FORCE ROW LEVEL SECURITY;
        CREATE POLICY request_context_scope ON hub_client.subscription_request_context
          USING (tenant_id::text = current_setting('app.tenant_id', true))
          WITH CHECK (tenant_id::text = current_setting('app.tenant_id', true));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("""
        DROP TABLE hub_client.subscription_request_context;
        DO $policies$ DECLARE t text; BEGIN
          FOREACH t IN ARRAY ARRAY['missions','mission_assignments','mission_progress','xp_events','user_achievements'] LOOP
            EXECUTE format('DROP POLICY engagement_tenant ON hub_client.%I', t);
          END LOOP;
        END $policies$;
        DROP POLICY request_review ON hub_client.subscription_requests;
        DROP POLICY request_create ON hub_client.subscription_requests;
        DROP POLICY request_read ON hub_client.subscription_requests;
        DROP POLICY subscription_admin ON hub_client.tenant_subscriptions;
        DROP POLICY subscription_read ON hub_client.tenant_subscriptions;
        DROP POLICY achievement_catalog_write ON hub_catalog.achievements;
        DROP POLICY xp_catalog_write ON hub_catalog.xp_rule_versions;
        DROP POLICY version_catalog_write ON hub_catalog.subscription_plan_versions;
        DROP POLICY plan_catalog_write ON hub_catalog.subscription_plans;
        DROP POLICY achievement_catalog_read ON hub_catalog.achievements;
        DROP POLICY xp_catalog_read ON hub_catalog.xp_rule_versions;
        DROP POLICY version_catalog_read ON hub_catalog.subscription_plan_versions;
        DROP POLICY plan_catalog_read ON hub_catalog.subscription_plans;
        DROP FUNCTION hub_management.catalog_admin();
        """);
}
