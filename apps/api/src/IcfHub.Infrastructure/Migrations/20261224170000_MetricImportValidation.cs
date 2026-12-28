using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261224170000_MetricImportValidation")]
public sealed class MetricImportValidation : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        ALTER TABLE hub_client.metric_import_jobs ADD COLUMN kind text NOT NULL DEFAULT 'apply'
            CHECK (kind IN ('validate', 'apply'));
        CREATE TABLE hub_client.metric_import_payloads (
            tenant_id uuid NOT NULL,
            batch_id uuid NOT NULL,
            format text NOT NULL CHECK (format IN ('csv', 'xlsx')),
            content bytea,
            PRIMARY KEY (tenant_id, batch_id),
            FOREIGN KEY (tenant_id, batch_id) REFERENCES hub_client.data_import_batches ("TenantId", "Id")
        );
        ALTER TABLE hub_client.metric_import_payloads ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.metric_import_payloads FORCE ROW LEVEL SECURITY;
        CREATE POLICY metric_payload_tenant ON hub_client.metric_import_payloads
            USING (tenant_id::text = current_setting('app.tenant_id', true))
            WITH CHECK (tenant_id::text = current_setting('app.tenant_id', true));
        CREATE POLICY metric_batch_status_update ON hub_client.data_import_batches FOR UPDATE
            USING ("TenantId"::text = current_setting('app.tenant_id', true))
            WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));
        """);

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DROP POLICY metric_batch_status_update ON hub_client.data_import_batches;
        DROP TABLE hub_client.metric_import_payloads;
        ALTER TABLE hub_client.metric_import_jobs DROP COLUMN kind;
        """);
}
