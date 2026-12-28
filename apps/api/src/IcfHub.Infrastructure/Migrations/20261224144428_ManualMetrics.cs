using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IcfHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ManualMetrics : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SourceLabel",
                schema: "hub_client",
                table: "metric_snapshots",
                type: "character varying(160)",
                maxLength: 160,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeclaredDimension",
                schema: "hub_client",
                table: "metric_definitions",
                type: "character varying(160)",
                maxLength: 160,
                nullable: true);

            migrationBuilder.Sql("""
                CREATE POLICY metric_definition_read ON hub_client.metric_definitions FOR SELECT
                    USING ("TenantId"::text = current_setting('app.tenant_id', true));
                CREATE POLICY metric_definition_insert ON hub_client.metric_definitions FOR INSERT
                    WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));
                CREATE POLICY metric_snapshot_read ON hub_client.metric_snapshots FOR SELECT
                    USING ("TenantId"::text = current_setting('app.tenant_id', true));
                CREATE POLICY metric_snapshot_insert ON hub_client.metric_snapshots FOR INSERT
                    WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));
                CREATE UNIQUE INDEX metric_snapshot_version ON hub_client.metric_snapshots
                    ("TenantId", "MetricDefinitionId", "UnitId", "PeriodStart", "PeriodEnd", "Version") NULLS NOT DISTINCT;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP INDEX hub_client.metric_snapshot_version;
                DROP POLICY metric_snapshot_insert ON hub_client.metric_snapshots;
                DROP POLICY metric_snapshot_read ON hub_client.metric_snapshots;
                DROP POLICY metric_definition_insert ON hub_client.metric_definitions;
                DROP POLICY metric_definition_read ON hub_client.metric_definitions;
                """);
            migrationBuilder.DropColumn(
                name: "SourceLabel",
                schema: "hub_client",
                table: "metric_snapshots");

            migrationBuilder.DropColumn(
                name: "DeclaredDimension",
                schema: "hub_client",
                table: "metric_definitions");
        }
    }
}
