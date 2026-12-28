using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270128000000_OperationalMigration")]
public sealed class OperationalMigration : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        CREATE TABLE hub_management.work_import_batches (
          id uuid PRIMARY KEY, organization_id uuid NOT NULL, source text NOT NULL CHECK(source IN ('kommo','clickup')),
          entity_type text NOT NULL CHECK(entity_type IN ('client','contact','opportunity','task','document','history')),
          mapping jsonb NOT NULL, status text NOT NULL CHECK(status IN ('preview','applied','reverted')),
          actor_id uuid NOT NULL, approved_by uuid, created_at timestamptz NOT NULL DEFAULT now(), applied_at timestamptz,
          reverted_at timestamptz, UNIQUE(organization_id,id)
        );
        CREATE TABLE hub_management.work_import_rows (
          id uuid PRIMARY KEY, organization_id uuid NOT NULL, batch_id uuid NOT NULL, row_number integer NOT NULL,
          external_id text, data jsonb NOT NULL, status text NOT NULL CHECK(status IN ('valid','invalid','duplicate','applied','reverted')),
          error text, local_id uuid, UNIQUE(batch_id,row_number),
          FOREIGN KEY(organization_id,batch_id) REFERENCES hub_management.work_import_batches(organization_id,id)
        );
        CREATE TABLE hub_management.work_external_refs (
          id uuid PRIMARY KEY, organization_id uuid NOT NULL, batch_id uuid NOT NULL, source text NOT NULL,
          entity_type text NOT NULL, external_id text NOT NULL, local_id uuid NOT NULL, fingerprint text NOT NULL,
          reverted_at timestamptz, created_at timestamptz NOT NULL DEFAULT now(),
          FOREIGN KEY(organization_id,batch_id) REFERENCES hub_management.work_import_batches(organization_id,id)
        );
        CREATE UNIQUE INDEX work_external_active ON hub_management.work_external_refs
          (organization_id,source,entity_type,external_id) WHERE reverted_at IS NULL;
        CREATE TABLE hub_management.work_transition (
          id uuid PRIMARY KEY, organization_id uuid NOT NULL, source text NOT NULL CHECK(source IN ('kommo','clickup')),
          entity_type text NOT NULL CHECK(entity_type IN ('client','contact','opportunity','task','document','history')),
          source_of_truth text NOT NULL CHECK(source_of_truth IN ('source','hub')),
          acceptance text NOT NULL, rollback_evidence text NOT NULL, batch_id uuid NOT NULL,
          actor_id uuid NOT NULL, created_at timestamptz NOT NULL DEFAULT now(),
          FOREIGN KEY(organization_id,batch_id) REFERENCES hub_management.work_import_batches(organization_id,id)
        );
        DO $p$ DECLARE t text; BEGIN
          FOREACH t IN ARRAY ARRAY['work_import_batches','work_import_rows','work_external_refs','work_transition'] LOOP
            EXECUTE format('ALTER TABLE hub_management.%I ENABLE ROW LEVEL SECURITY',t);
            EXECUTE format('ALTER TABLE hub_management.%I FORCE ROW LEVEL SECURITY',t);
            EXECUTE format('CREATE POLICY import_read ON hub_management.%I FOR SELECT USING (hub_management.work_can(organization_id,''work.migrate'') AND hub_management.work_can(organization_id,''work.all''))',t);
            EXECUTE format('CREATE POLICY import_insert ON hub_management.%I FOR INSERT WITH CHECK (hub_management.work_can(organization_id,''work.migrate'') AND hub_management.work_can(organization_id,''work.all''))',t);
          END LOOP;
          FOREACH t IN ARRAY ARRAY['work_import_batches','work_import_rows','work_external_refs'] LOOP
            EXECUTE format('CREATE POLICY import_update ON hub_management.%I FOR UPDATE USING (hub_management.work_can(organization_id,''work.migrate'') AND hub_management.work_can(organization_id,''work.all'')) WITH CHECK (hub_management.work_can(organization_id,''work.migrate'') AND hub_management.work_can(organization_id,''work.all''))',t);
          END LOOP;
        END $p$;
        CREATE FUNCTION hub_management.work_import_owned(org uuid, kind text, local uuid) RETURNS boolean
          LANGUAGE sql STABLE SECURITY DEFINER SET search_path = pg_catalog AS $$
          SELECT hub_management.work_can(org,'work.migrate') AND hub_management.work_can(org,'work.all') AND EXISTS (
            SELECT 1 FROM hub_management.work_external_refs r JOIN hub_management.work_import_batches b
              ON b.organization_id = r.organization_id AND b.id = r.batch_id
            WHERE r.organization_id = org AND r.entity_type = kind AND r.local_id = local
              AND r.reverted_at IS NULL AND b.status = 'applied')
        $$;
        REVOKE ALL ON FUNCTION hub_management.work_import_owned(uuid,text,uuid) FROM PUBLIC;
        CREATE POLICY import_delete ON hub_management.client_accounts FOR DELETE USING
          ("TenantId" IS NULL AND hub_management.work_import_owned("OrganizationId",'client',"Id"));
        CREATE POLICY import_delete ON hub_management.contacts FOR DELETE USING
          (hub_management.crm_can("OrganizationId",'crm.write') AND hub_management.work_import_owned("OrganizationId",'contact',"Id"));
        CREATE POLICY import_delete ON hub_management.opportunities FOR DELETE USING
          (hub_management.crm_can("OrganizationId",'crm.write') AND hub_management.work_import_owned("OrganizationId",'opportunity',"Id"));
        CREATE POLICY import_delete ON hub_management.work_tasks FOR DELETE USING
          (hub_management.work_can("OrganizationId",'work.write') AND hub_management.work_import_owned("OrganizationId",'task',"Id"));
        CREATE POLICY import_delete ON hub_management.work_task_attachments FOR DELETE USING
          (hub_management.work_can("OrganizationId",'work.write') AND hub_management.work_import_owned("OrganizationId",'document',"Id"));
        CREATE POLICY import_delete ON hub_management.work_task_comments FOR DELETE USING
          (hub_management.work_can("OrganizationId",'work.write') AND hub_management.work_import_owned("OrganizationId",'history',"Id"));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("""
        DROP POLICY import_delete ON hub_management.client_accounts;
        DROP POLICY import_delete ON hub_management.contacts;
        DROP POLICY import_delete ON hub_management.opportunities;
        DROP POLICY import_delete ON hub_management.work_tasks;
        DROP POLICY import_delete ON hub_management.work_task_attachments;
        DROP POLICY import_delete ON hub_management.work_task_comments;
        DROP FUNCTION hub_management.work_import_owned(uuid,text,uuid);
        DROP TABLE hub_management.work_transition,hub_management.work_external_refs,hub_management.work_import_rows,hub_management.work_import_batches;
        """);
}
