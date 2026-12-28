using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270117000000_InternalWork")]
public sealed class InternalWork : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        ALTER TABLE hub_management.projects ADD COLUMN "Revision" integer NOT NULL DEFAULT 1;
        ALTER TABLE hub_management.work_tasks ADD COLUMN "Revision" integer NOT NULL DEFAULT 1;
        INSERT INTO hub_catalog.staff_capabilities ("Id","Code","Name","CreatedAt") VALUES
          ('c2000000-0000-0000-0000-000000000001','work.read','Consultar operação interna',now()),
          ('c2000000-0000-0000-0000-000000000002','work.write','Operar projetos e contratos',now()),
          ('c2000000-0000-0000-0000-000000000003','work.share','Compartilhar entregas',now());
        CREATE FUNCTION hub_management.work_can(org uuid, capability text) RETURNS boolean LANGUAGE sql STABLE AS $$
          SELECT EXISTS (SELECT 1 FROM hub_management.staff_memberships m
            JOIN hub_management.organizations o ON o."Id" = m."OrganizationId"
            JOIN hub_management.staff_role_capabilities r ON r."OrganizationId" = m."OrganizationId" AND r."StaffRoleId" = m."RoleId"
            JOIN hub_catalog.staff_capabilities c ON c."Id" = r."StaffCapabilityId"
            WHERE m."OrganizationId" = org AND o."Slug" = 'ilimit' AND m."Status" = 'Active'
              AND m."UserId"::text = current_setting('app.user_id',true)
              AND (c."Code" = capability OR (capability = 'work.read' AND c."Code" IN ('work.write','work.share'))))
        $$;
        CREATE FUNCTION hub_management.work_staff(org uuid, actor uuid) RETURNS boolean
          LANGUAGE sql STABLE SECURITY DEFINER SET search_path = pg_catalog AS $$
          SELECT EXISTS (SELECT 1 FROM hub_management.staff_memberships m JOIN hub_management.organizations o ON o."Id" = m."OrganizationId"
            WHERE m."OrganizationId" = org AND m."UserId" = actor AND m."Status" = 'Active' AND o."Slug" = 'ilimit')
        $$;
        CREATE FUNCTION hub_management.work_linked(org uuid, tenant uuid) RETURNS boolean
          LANGUAGE sql STABLE SECURITY DEFINER SET search_path = pg_catalog AS $$
          SELECT EXISTS (SELECT 1 FROM hub_management.client_accounts a WHERE a."OrganizationId" = org
            AND a."TenantId" = tenant AND a."Status" = 'active')
        $$;
        REVOKE ALL ON FUNCTION hub_management.work_can(uuid,text), hub_management.work_staff(uuid,uuid), hub_management.work_linked(uuid,uuid) FROM PUBLIC;
        CREATE TABLE hub_management.work_events (
          id uuid PRIMARY KEY, organization_id uuid NOT NULL, actor_id uuid NOT NULL,
          resource_id uuid NOT NULL, kind text NOT NULL, detail jsonb NOT NULL, created_at timestamptz NOT NULL DEFAULT now()
        );
        CREATE TABLE hub_management.work_files (
          organization_id uuid NOT NULL, file_id uuid NOT NULL, content bytea NOT NULL CHECK (octet_length(content) <= 2097152),
          PRIMARY KEY (organization_id,file_id),
          FOREIGN KEY (organization_id,file_id) REFERENCES hub_management.internal_files ("OrganizationId","Id")
        );
        ALTER TABLE hub_management.work_events ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_management.work_events FORCE ROW LEVEL SECURITY;
        ALTER TABLE hub_management.work_files ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_management.work_files FORCE ROW LEVEL SECURITY;
        CREATE POLICY work_event_read ON hub_management.work_events FOR SELECT USING (hub_management.work_can(organization_id,'work.read'));
        CREATE POLICY work_event_insert ON hub_management.work_events FOR INSERT WITH CHECK
          ((hub_management.work_can(organization_id,'work.write') OR hub_management.work_can(organization_id,'work.share'))
            AND actor_id::text = current_setting('app.user_id',true));
        CREATE POLICY work_file_read ON hub_management.work_files FOR SELECT USING (hub_management.work_can(organization_id,'work.read'));
        CREATE POLICY work_file_insert ON hub_management.work_files FOR INSERT WITH CHECK (hub_management.work_can(organization_id,'work.write'));
        CREATE POLICY work_file_metadata_read ON hub_management.internal_files FOR SELECT USING
          ("StorageKey" LIKE 'work:%' AND hub_management.work_can("OrganizationId",'work.read'));
        CREATE POLICY work_file_metadata_insert ON hub_management.internal_files FOR INSERT WITH CHECK
          ("StorageKey" LIKE 'work:%' AND hub_management.work_can("OrganizationId",'work.write')
            AND "UploadedByUserId"::text = current_setting('app.user_id',true));
        DO $p$ DECLARE t text; BEGIN
          FOREACH t IN ARRAY ARRAY['service_offerings','contract_services','client_onboarding_steps','teams','team_members',
            'projects','milestones','work_tasks','work_checklist_items','work_task_comments','work_task_changes','work_task_attachments','work_shares'] LOOP
            EXECUTE format('CREATE POLICY work_read ON hub_management.%I FOR SELECT USING (hub_management.work_can("OrganizationId",''work.read''))',t);
            EXECUTE format('CREATE POLICY work_insert ON hub_management.%I FOR INSERT WITH CHECK (hub_management.work_can("OrganizationId",''work.write''))',t);
            IF t IN ('projects','work_tasks','work_checklist_items','milestones') THEN
              EXECUTE format('CREATE POLICY work_update ON hub_management.%I FOR UPDATE USING (hub_management.work_can("OrganizationId",''work.write'')) WITH CHECK (hub_management.work_can("OrganizationId",''work.write''))',t);
            END IF;
          END LOOP;
        END $p$;
        DROP POLICY work_insert ON hub_management.work_shares;
        CREATE POLICY work_share_insert ON hub_management.work_shares FOR INSERT WITH CHECK
          (hub_management.work_can("OrganizationId",'work.share') AND "SharedByUserId"::text = current_setting('app.user_id',true)
            AND hub_management.work_linked("OrganizationId","TenantId"));
        CREATE POLICY work_share_revoke ON hub_management.work_shares FOR UPDATE
          USING (hub_management.work_can("OrganizationId",'work.share'))
          WITH CHECK (hub_management.work_can("OrganizationId",'work.share'));
        CREATE POLICY work_share_client ON hub_management.work_shares FOR SELECT USING
          ("TenantId"::text = current_setting('app.tenant_id',true) AND "RevokedAt" IS NULL AND EXISTS
            (SELECT 1 FROM public.memberships m WHERE m."TenantId" = work_shares."TenantId"
              AND m."UserId"::text = current_setting('app.user_id',true) AND m."Status" = 'Active')
            AND hub_management.work_linked("OrganizationId","TenantId"));
        CREATE POLICY work_account_read ON hub_management.client_accounts FOR SELECT USING (hub_management.work_can("OrganizationId",'work.read'));
        CREATE POLICY work_account_insert ON hub_management.client_accounts FOR INSERT WITH CHECK
          ("TenantId" IS NULL AND hub_management.work_can("OrganizationId",'work.write'));
        CREATE POLICY work_contract_read ON hub_management.contracts FOR SELECT USING (hub_management.work_can("OrganizationId",'work.read'));
        CREATE POLICY work_contract_insert ON hub_management.contracts FOR INSERT WITH CHECK (hub_management.work_can("OrganizationId",'work.write'));
        CREATE POLICY work_contract_update ON hub_management.contracts FOR UPDATE USING (hub_management.work_can("OrganizationId",'work.write'))
          WITH CHECK (hub_management.work_can("OrganizationId",'work.write'));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("""
        -- Manter as políticas até a remoção controlada dos dados de operação.
        SELECT 1;
        """);
}
