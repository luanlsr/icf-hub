using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261230000000_ActionExecutionPolicies")]
public sealed class ActionExecutionPolicies : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        ALTER TABLE hub_client.action_evidence ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.action_evidence FORCE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.action_changes ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.action_changes FORCE ROW LEVEL SECURITY;
        CREATE POLICY action_evidence_tenant ON hub_client.action_evidence
          USING ("TenantId"::text = current_setting('app.tenant_id', true))
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true)
            AND "SubmittedByUserId"::text = current_setting('app.user_id', true));
        CREATE POLICY action_change_tenant ON hub_client.action_changes
          USING ("TenantId"::text = current_setting('app.tenant_id', true))
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true)
            AND "ActorUserId"::text = current_setting('app.user_id', true));
        """);

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DROP POLICY action_evidence_tenant ON hub_client.action_evidence;
        DROP POLICY action_change_tenant ON hub_client.action_changes;
        """);
}
