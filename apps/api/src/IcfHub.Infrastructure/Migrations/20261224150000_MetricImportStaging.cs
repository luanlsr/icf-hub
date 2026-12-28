using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261224150000_MetricImportStaging")]
public sealed class MetricImportStaging : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        CREATE POLICY metric_import_read ON hub_client.data_import_batches FOR SELECT
            USING ("TenantId"::text = current_setting('app.tenant_id', true));
        CREATE POLICY metric_import_insert ON hub_client.data_import_batches FOR INSERT
            WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));
        CREATE POLICY metric_import_row_read ON hub_client.data_import_rows FOR SELECT
            USING ("TenantId"::text = current_setting('app.tenant_id', true));
        CREATE POLICY metric_import_row_insert ON hub_client.data_import_rows FOR INSERT
            WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));
        """);

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DROP POLICY metric_import_row_insert ON hub_client.data_import_rows;
        DROP POLICY metric_import_row_read ON hub_client.data_import_rows;
        DROP POLICY metric_import_insert ON hub_client.data_import_batches;
        DROP POLICY metric_import_read ON hub_client.data_import_batches;
        """);
}
