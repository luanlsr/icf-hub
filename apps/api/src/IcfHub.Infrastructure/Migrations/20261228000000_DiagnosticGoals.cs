using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261228000000_DiagnosticGoals")]
public sealed class DiagnosticGoals : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        ALTER TABLE hub_client.goals ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.goals FORCE ROW LEVEL SECURITY;
        CREATE POLICY diagnostic_goal_tenant ON hub_client.goals
          USING ("TenantId"::text = current_setting('app.tenant_id', true))
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));
        CREATE TABLE hub_client.diagnostic_goal_links (
          tenant_id uuid NOT NULL, goal_id uuid NOT NULL, diagnostic_id uuid NOT NULL,
          priority_version integer, actor_id uuid NOT NULL, created_at timestamptz NOT NULL DEFAULT now(),
          PRIMARY KEY (tenant_id, goal_id),
          FOREIGN KEY (tenant_id, goal_id) REFERENCES hub_client.goals ("TenantId", "Id"),
          FOREIGN KEY (tenant_id, diagnostic_id) REFERENCES hub_client.diagnostics ("TenantId", "Id"),
          FOREIGN KEY (tenant_id, diagnostic_id, priority_version)
            REFERENCES hub_client.diagnostic_priorities (tenant_id, diagnostic_id, version)
        );
        ALTER TABLE hub_client.diagnostic_goal_links ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.diagnostic_goal_links FORCE ROW LEVEL SECURITY;
        CREATE POLICY diagnostic_goal_link_tenant ON hub_client.diagnostic_goal_links
          USING (tenant_id::text = current_setting('app.tenant_id', true))
          WITH CHECK (tenant_id::text = current_setting('app.tenant_id', true)
            AND actor_id::text = current_setting('app.user_id', true));
        """);

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DROP TABLE hub_client.diagnostic_goal_links;
        DROP POLICY diagnostic_goal_tenant ON hub_client.goals;
        ALTER TABLE hub_client.goals DISABLE ROW LEVEL SECURITY;
        """);
}
