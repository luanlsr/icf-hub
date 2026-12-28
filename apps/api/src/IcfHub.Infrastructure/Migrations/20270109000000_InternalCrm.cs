using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270109000000_InternalCrm")]
public sealed class InternalCrm : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        INSERT INTO hub_catalog.staff_capabilities ("Id","Code","Name","CreatedAt") VALUES
          ('c1000000-0000-0000-0000-000000000001','crm.read','Consultar CRM interno',now()),
          ('c1000000-0000-0000-0000-000000000002','crm.write','Operar CRM interno',now()),
          ('c1000000-0000-0000-0000-000000000003','crm.manage','Configurar funis internos',now()),
          ('c1000000-0000-0000-0000-000000000004','crm.convert','Converter negócios internos',now())
          ON CONFLICT ("Code") DO NOTHING;
        CREATE FUNCTION hub_management.crm_can(org uuid, capability text) RETURNS boolean LANGUAGE sql STABLE AS $$
          SELECT EXISTS (SELECT 1 FROM hub_management.staff_memberships m
            JOIN hub_management.organizations o ON o."Id" = m."OrganizationId"
            JOIN hub_management.staff_role_capabilities rc ON rc."OrganizationId" = m."OrganizationId" AND rc."StaffRoleId" = m."RoleId"
            JOIN hub_catalog.staff_capabilities c ON c."Id" = rc."StaffCapabilityId"
            WHERE m."OrganizationId" = org AND o."Slug" = 'ilimit' AND m."Status" = 'Active'
              AND m."UserId"::text = current_setting('app.user_id', true)
              AND (c."Code" = capability OR (capability = 'crm.read' AND c."Code" IN ('crm.write','crm.manage','crm.convert'))))
        $$;
        REVOKE ALL ON FUNCTION hub_management.crm_can(uuid,text) FROM PUBLIC;
        CREATE POLICY crm_role_capability_read ON hub_management.staff_role_capabilities FOR SELECT
          USING (EXISTS (SELECT 1 FROM hub_management.staff_memberships m WHERE m."OrganizationId" = staff_role_capabilities."OrganizationId"
            AND m."RoleId" = staff_role_capabilities."StaffRoleId") OR hub_management.catalog_admin());
        CREATE POLICY crm_role_capability_grant ON hub_management.staff_role_capabilities FOR INSERT
          WITH CHECK (hub_management.catalog_admin());
        CREATE POLICY crm_role_capability_revoke ON hub_management.staff_role_capabilities FOR DELETE
          USING (hub_management.catalog_admin());
        CREATE POLICY crm_capability_catalog ON hub_catalog.staff_capabilities FOR SELECT USING (true);
        CREATE TABLE hub_management.crm_events (
          id uuid PRIMARY KEY, organization_id uuid NOT NULL, actor_id uuid NOT NULL, kind text NOT NULL,
          resource_id uuid NOT NULL, detail jsonb NOT NULL, created_at timestamptz NOT NULL DEFAULT now()
        );
        ALTER TABLE hub_management.crm_events ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_management.crm_events FORCE ROW LEVEL SECURITY;
        CREATE POLICY crm_event_read ON hub_management.crm_events FOR SELECT USING (hub_management.crm_can(organization_id,'crm.read'));
        CREATE POLICY crm_event_insert ON hub_management.crm_events FOR INSERT WITH CHECK
          (actor_id::text = current_setting('app.user_id', true) AND hub_management.crm_can(organization_id,'crm.read'));
        DO $p$ DECLARE t text; cap text; BEGIN
          FOREACH t IN ARRAY ARRAY['prospect_companies','contacts','leads','opportunities','opportunity_stage_changes',
            'opportunity_contacts','proposals','proposal_versions','commercial_activities','pipelines','pipeline_stages','opportunity_conversions'] LOOP
            cap := CASE WHEN t IN ('pipelines','pipeline_stages') THEN 'crm.manage'
              WHEN t = 'opportunity_conversions' THEN 'crm.convert' ELSE 'crm.write' END;
            EXECUTE format('CREATE POLICY crm_read ON hub_management.%I FOR SELECT USING (hub_management.crm_can("OrganizationId",''crm.read''))',t);
            EXECUTE format('CREATE POLICY crm_insert ON hub_management.%I FOR INSERT WITH CHECK (hub_management.crm_can("OrganizationId",%L))',t,cap);
            IF t IN ('opportunities','pipeline_stages','commercial_activities') THEN
              EXECUTE format('CREATE POLICY crm_update ON hub_management.%I FOR UPDATE USING (hub_management.crm_can("OrganizationId",%L)) WITH CHECK (hub_management.crm_can("OrganizationId",%L))',t,cap,cap);
            END IF;
          END LOOP;
        END $p$;
        CREATE POLICY crm_account_read ON hub_management.client_accounts FOR SELECT USING
          ("TenantId" IS NULL AND hub_management.crm_can("OrganizationId",'crm.read'));
        CREATE POLICY crm_account_insert ON hub_management.client_accounts FOR INSERT WITH CHECK
          ("TenantId" IS NULL AND hub_management.crm_can("OrganizationId",'crm.convert'));
        DO $p$ DECLARE t text; BEGIN
          FOREACH t IN ARRAY ARRAY['contracts','client_onboardings'] LOOP
            EXECUTE format('CREATE POLICY crm_read ON hub_management.%I FOR SELECT USING (hub_management.crm_can("OrganizationId",''crm.read''))',t);
            EXECUTE format('CREATE POLICY crm_insert ON hub_management.%I FOR INSERT WITH CHECK (hub_management.crm_can("OrganizationId",''crm.convert''))',t);
          END LOOP;
        END $p$;
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("""
        DROP TABLE hub_management.crm_events;
        DO $p$ DECLARE t text; BEGIN
          FOREACH t IN ARRAY ARRAY['prospect_companies','contacts','leads','opportunities','opportunity_stage_changes',
            'opportunity_contacts','proposals','proposal_versions','commercial_activities','pipelines','pipeline_stages',
            'opportunity_conversions','contracts','client_onboardings'] LOOP
            EXECUTE format('DROP POLICY IF EXISTS crm_read ON hub_management.%I',t);
            EXECUTE format('DROP POLICY IF EXISTS crm_insert ON hub_management.%I',t);
            EXECUTE format('DROP POLICY IF EXISTS crm_update ON hub_management.%I',t);
          END LOOP;
        END $p$;
        DROP POLICY crm_account_read ON hub_management.client_accounts;
        DROP POLICY crm_account_insert ON hub_management.client_accounts;
        DROP POLICY crm_role_capability_read ON hub_management.staff_role_capabilities;
        DROP POLICY crm_role_capability_grant ON hub_management.staff_role_capabilities;
        DROP POLICY crm_role_capability_revoke ON hub_management.staff_role_capabilities;
        DROP POLICY crm_capability_catalog ON hub_catalog.staff_capabilities;
        DROP FUNCTION hub_management.crm_can(uuid,text);
        """);
}
