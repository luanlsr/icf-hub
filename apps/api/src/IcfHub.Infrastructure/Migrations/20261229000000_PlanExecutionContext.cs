using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261229000000_PlanExecutionContext")]
public sealed class PlanExecutionContext : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        CREATE TABLE hub_client.plan_execution_context (
          tenant_id uuid NOT NULL, plan_id uuid NOT NULL, diagnostic_id uuid NOT NULL,
          priority_version integer, actor_id uuid NOT NULL, created_at timestamptz NOT NULL DEFAULT now(),
          PRIMARY KEY (tenant_id, plan_id),
          FOREIGN KEY (tenant_id, plan_id) REFERENCES hub_client.action_plans ("TenantId", "Id"),
          FOREIGN KEY (tenant_id, diagnostic_id) REFERENCES hub_client.diagnostics ("TenantId", "Id"),
          FOREIGN KEY (tenant_id, diagnostic_id, priority_version)
            REFERENCES hub_client.diagnostic_priorities (tenant_id, diagnostic_id, version)
        );
        ALTER TABLE hub_client.plan_execution_context ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.plan_execution_context FORCE ROW LEVEL SECURITY;
        CREATE POLICY plan_execution_tenant ON hub_client.plan_execution_context
          USING (tenant_id::text = current_setting('app.tenant_id', true))
          WITH CHECK (tenant_id::text = current_setting('app.tenant_id', true)
            AND actor_id::text = current_setting('app.user_id', true));
        """);

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DROP TABLE hub_client.plan_execution_context;
        """);
}
