using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270111000000_CrmFilesAndStages")]
public sealed class CrmFilesAndStages : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        CREATE TABLE hub_management.crm_retired_stages (
          organization_id uuid NOT NULL, stage_id uuid NOT NULL, replacement_id uuid,
          actor_id uuid NOT NULL, created_at timestamptz NOT NULL DEFAULT now(),
          PRIMARY KEY (organization_id,stage_id),
          FOREIGN KEY (organization_id,stage_id) REFERENCES hub_management.pipeline_stages ("OrganizationId","Id"),
          FOREIGN KEY (organization_id,replacement_id) REFERENCES hub_management.pipeline_stages ("OrganizationId","Id")
        );
        CREATE TABLE hub_management.crm_files (
          organization_id uuid NOT NULL, file_id uuid NOT NULL, content bytea NOT NULL CHECK (octet_length(content) <= 2097152),
          PRIMARY KEY (organization_id,file_id),
          FOREIGN KEY (organization_id,file_id) REFERENCES hub_management.internal_files ("OrganizationId","Id")
        );
        ALTER TABLE hub_management.crm_retired_stages ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_management.crm_retired_stages FORCE ROW LEVEL SECURITY;
        ALTER TABLE hub_management.crm_files ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_management.crm_files FORCE ROW LEVEL SECURITY;
        CREATE POLICY crm_retired_read ON hub_management.crm_retired_stages FOR SELECT USING (hub_management.crm_can(organization_id,'crm.read'));
        CREATE POLICY crm_retired_write ON hub_management.crm_retired_stages FOR INSERT WITH CHECK
          (hub_management.crm_can(organization_id,'crm.manage') AND actor_id::text = current_setting('app.user_id',true));
        CREATE POLICY crm_file_read ON hub_management.crm_files FOR SELECT USING (hub_management.crm_can(organization_id,'crm.read'));
        CREATE POLICY crm_file_write ON hub_management.crm_files FOR INSERT WITH CHECK (hub_management.crm_can(organization_id,'crm.write'));
        CREATE POLICY crm_file_metadata_read ON hub_management.internal_files FOR SELECT USING
          ("StorageKey" LIKE 'crm:%' AND hub_management.crm_can("OrganizationId",'crm.read'));
        CREATE POLICY crm_file_metadata_write ON hub_management.internal_files FOR INSERT WITH CHECK
          ("StorageKey" LIKE 'crm:%' AND hub_management.crm_can("OrganizationId",'crm.write')
            AND "UploadedByUserId"::text = current_setting('app.user_id',true));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("""
        DROP POLICY crm_file_metadata_write ON hub_management.internal_files;
        DROP POLICY crm_file_metadata_read ON hub_management.internal_files;
        DROP TABLE hub_management.crm_files, hub_management.crm_retired_stages;
        """);
}
