using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270122000000_WorkPortfolioScope")]
public sealed class WorkPortfolioScope : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        INSERT INTO hub_catalog.staff_capabilities ("Id","Code","Name","CreatedAt") VALUES
          ('c2000000-0000-0000-0000-000000000004','work.all','Acessar toda a operação interna',now());
        CREATE FUNCTION hub_management.work_scope(org uuid, account uuid) RETURNS boolean
          LANGUAGE sql STABLE SECURITY DEFINER SET search_path = pg_catalog AS $$
          SELECT hub_management.work_can(org,'work.all') OR EXISTS (
            SELECT 1 FROM hub_management.consultant_assignments a
            JOIN hub_management.consultants c ON c."OrganizationId" = a."OrganizationId" AND c."Id" = a."ConsultantId"
            JOIN hub_management.staff_memberships m ON m."OrganizationId" = c."OrganizationId" AND m."UserId" = c."UserId"
            WHERE a."OrganizationId" = org AND a."ClientAccountId" = account AND c."Status" = 'active'
              AND c."UserId"::text = current_setting('app.user_id',true) AND m."Status" = 'Active'
              AND a."StartsAt" <= now() AND (a."EndsAt" IS NULL OR a."EndsAt" > now()))
        $$;
        CREATE FUNCTION hub_management.work_project_scope(org uuid, project uuid) RETURNS boolean
          LANGUAGE sql STABLE SECURITY DEFINER SET search_path = pg_catalog AS $$
          SELECT EXISTS (SELECT 1 FROM hub_management.projects p WHERE p."OrganizationId" = org AND p."Id" = project
            AND hub_management.work_scope(org,p."ClientAccountId"))
        $$;
        CREATE FUNCTION hub_management.work_task_scope(org uuid, task uuid) RETURNS boolean
          LANGUAGE sql STABLE SECURITY DEFINER SET search_path = pg_catalog AS $$
          SELECT EXISTS (SELECT 1 FROM hub_management.work_tasks t WHERE t."OrganizationId" = org AND t."Id" = task
            AND hub_management.work_project_scope(org,t."ProjectId"))
        $$;
        REVOKE ALL ON FUNCTION hub_management.work_scope(uuid,uuid), hub_management.work_project_scope(uuid,uuid),
          hub_management.work_task_scope(uuid,uuid) FROM PUBLIC;
        DROP POLICY work_account_read ON hub_management.client_accounts;
        CREATE POLICY work_account_read ON hub_management.client_accounts FOR SELECT USING
          (hub_management.work_can("OrganizationId",'work.read') AND hub_management.work_scope("OrganizationId","Id"));
        DROP POLICY work_contract_read ON hub_management.contracts;
        CREATE POLICY work_contract_read ON hub_management.contracts FOR SELECT USING
          (hub_management.work_can("OrganizationId",'work.read') AND hub_management.work_scope("OrganizationId","ClientAccountId"));
        DROP POLICY work_contract_insert ON hub_management.contracts;
        CREATE POLICY work_contract_insert ON hub_management.contracts FOR INSERT WITH CHECK
          (hub_management.work_can("OrganizationId",'work.write') AND hub_management.work_scope("OrganizationId","ClientAccountId"));
        DROP POLICY work_contract_update ON hub_management.contracts;
        CREATE POLICY work_contract_update ON hub_management.contracts FOR UPDATE USING
          (hub_management.work_can("OrganizationId",'work.write') AND hub_management.work_scope("OrganizationId","ClientAccountId"))
          WITH CHECK (hub_management.work_can("OrganizationId",'work.write') AND hub_management.work_scope("OrganizationId","ClientAccountId"));
        DO $p$ DECLARE t text; expr text; BEGIN
          FOREACH t IN ARRAY ARRAY['projects','milestones','work_tasks','work_checklist_items','work_task_comments','work_task_changes','work_task_attachments','work_shares'] LOOP
            expr := CASE WHEN t = 'projects' THEN 'hub_management.work_scope("OrganizationId","ClientAccountId")'
              WHEN t IN ('milestones','work_tasks') THEN 'hub_management.work_project_scope("OrganizationId","ProjectId")'
              ELSE 'hub_management.work_task_scope("OrganizationId","WorkTaskId")' END;
            EXECUTE format('DROP POLICY work_read ON hub_management.%I',t);
            EXECUTE format('CREATE POLICY work_read ON hub_management.%I FOR SELECT USING (hub_management.work_can("OrganizationId",''work.read'') AND %s)',t,expr);
            IF t <> 'work_shares' THEN
              EXECUTE format('DROP POLICY work_insert ON hub_management.%I',t);
              EXECUTE format('CREATE POLICY work_insert ON hub_management.%I FOR INSERT WITH CHECK (hub_management.work_can("OrganizationId",''work.write'') AND %s)',t,expr);
            END IF;
            IF t IN ('projects','milestones','work_tasks','work_checklist_items') THEN
              EXECUTE format('DROP POLICY work_update ON hub_management.%I',t);
              EXECUTE format('CREATE POLICY work_update ON hub_management.%I FOR UPDATE USING (hub_management.work_can("OrganizationId",''work.write'') AND %s) WITH CHECK (hub_management.work_can("OrganizationId",''work.write'') AND %s)',t,expr,expr);
            END IF;
          END LOOP;
        END $p$;
        DROP POLICY work_update ON hub_management.work_checklist_items;
        CREATE POLICY work_update ON hub_management.work_checklist_items FOR UPDATE USING
          (hub_management.work_can("OrganizationId",'work.write') AND hub_management.work_task_scope("OrganizationId","WorkTaskId"))
          WITH CHECK (hub_management.work_can("OrganizationId",'work.write') AND hub_management.work_task_scope("OrganizationId","WorkTaskId"));
        DROP POLICY work_insert ON hub_management.work_checklist_items;
        CREATE POLICY work_insert ON hub_management.work_checklist_items FOR INSERT WITH CHECK
          (hub_management.work_can("OrganizationId",'work.write') AND hub_management.work_task_scope("OrganizationId","WorkTaskId"));
        DROP POLICY work_read ON hub_management.work_checklist_items;
        CREATE POLICY work_read ON hub_management.work_checklist_items FOR SELECT USING
          (hub_management.work_can("OrganizationId",'work.read') AND hub_management.work_task_scope("OrganizationId","WorkTaskId"));
        DROP POLICY work_share_insert ON hub_management.work_shares;
        CREATE POLICY work_share_insert ON hub_management.work_shares FOR INSERT WITH CHECK
          (hub_management.work_can("OrganizationId",'work.share') AND "SharedByUserId"::text = current_setting('app.user_id',true)
            AND hub_management.work_linked("OrganizationId","TenantId") AND hub_management.work_task_scope("OrganizationId","WorkTaskId")
            AND EXISTS (SELECT 1 FROM hub_management.work_tasks t JOIN hub_management.projects p
              ON p."OrganizationId" = t."OrganizationId" AND p."Id" = t."ProjectId"
              JOIN hub_management.client_accounts a ON a."OrganizationId" = p."OrganizationId" AND a."Id" = p."ClientAccountId"
              WHERE t."OrganizationId" = work_shares."OrganizationId" AND t."Id" = work_shares."WorkTaskId" AND a."TenantId" = work_shares."TenantId"));
        DROP POLICY work_share_revoke ON hub_management.work_shares;
        CREATE POLICY work_share_revoke ON hub_management.work_shares FOR UPDATE USING
          (hub_management.work_can("OrganizationId",'work.share') AND hub_management.work_task_scope("OrganizationId","WorkTaskId"))
          WITH CHECK (hub_management.work_can("OrganizationId",'work.share') AND hub_management.work_task_scope("OrganizationId","WorkTaskId"));
        DROP POLICY work_event_read ON hub_management.work_events;
        CREATE POLICY work_event_read ON hub_management.work_events FOR SELECT USING
          (hub_management.work_can(organization_id,'work.read') AND hub_management.work_can(organization_id,'work.all'));
        DROP POLICY work_account_insert ON hub_management.client_accounts;
        CREATE POLICY work_account_insert ON hub_management.client_accounts FOR INSERT WITH CHECK
          ("TenantId" IS NULL AND hub_management.work_can("OrganizationId",'work.write') AND hub_management.work_can("OrganizationId",'work.all'));
        DROP POLICY work_account_edit ON hub_management.client_accounts;
        CREATE POLICY work_account_edit ON hub_management.client_accounts FOR UPDATE USING
          ("TenantId" IS NULL AND hub_management.work_can("OrganizationId",'work.write') AND hub_management.work_can("OrganizationId",'work.all'))
          WITH CHECK ("TenantId" IS NULL AND hub_management.work_can("OrganizationId",'work.write') AND hub_management.work_can("OrganizationId",'work.all'));
        DO $p$ DECLARE t text; BEGIN
          FOREACH t IN ARRAY ARRAY['teams','team_members','service_offerings'] LOOP
            EXECUTE format('DROP POLICY work_insert ON hub_management.%I',t);
            EXECUTE format('CREATE POLICY work_insert ON hub_management.%I FOR INSERT WITH CHECK (hub_management.work_can("OrganizationId",''work.write'') AND hub_management.work_can("OrganizationId",''work.all''))',t);
          END LOOP;
        END $p$;
        DROP POLICY work_member_remove ON hub_management.team_members;
        CREATE POLICY work_member_remove ON hub_management.team_members FOR DELETE USING
          (hub_management.work_can("OrganizationId",'work.write') AND hub_management.work_can("OrganizationId",'work.all'));
        CREATE FUNCTION hub_management.work_file_scope(org uuid, file uuid) RETURNS boolean
          LANGUAGE sql STABLE SECURITY DEFINER SET search_path = pg_catalog AS $$
          SELECT hub_management.work_can(org,'work.all') OR EXISTS (
            SELECT 1 FROM hub_management.internal_files f WHERE f."OrganizationId" = org AND f."Id" = file
              AND f."UploadedByUserId"::text = current_setting('app.user_id',true) AND NOT EXISTS (
                SELECT 1 FROM hub_management.work_task_attachments a WHERE a."OrganizationId" = org AND a."InternalFileId" = file)) OR EXISTS (
            SELECT 1 FROM hub_management.work_task_attachments a WHERE a."OrganizationId" = org AND a."InternalFileId" = file
              AND hub_management.work_task_scope(org,a."WorkTaskId"))
        $$;
        REVOKE ALL ON FUNCTION hub_management.work_file_scope(uuid,uuid) FROM PUBLIC;
        DROP POLICY work_file_read ON hub_management.work_files;
        CREATE POLICY work_file_read ON hub_management.work_files FOR SELECT USING
          (hub_management.work_can(organization_id,'work.read') AND hub_management.work_file_scope(organization_id,file_id));
        DROP POLICY work_file_metadata_read ON hub_management.internal_files;
        CREATE POLICY work_file_metadata_read ON hub_management.internal_files FOR SELECT USING
          ("StorageKey" LIKE 'work:%' AND hub_management.work_can("OrganizationId",'work.read')
            AND hub_management.work_file_scope("OrganizationId","Id"));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("SELECT 1;");
}
