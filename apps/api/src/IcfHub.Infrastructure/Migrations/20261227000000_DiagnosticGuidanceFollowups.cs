using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261227000000_DiagnosticGuidanceFollowups")]
public sealed class DiagnosticGuidanceFollowups : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        ALTER TABLE hub_client.support_requests ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.support_requests FORCE ROW LEVEL SECURITY;
        CREATE POLICY diagnostic_support_tenant ON hub_client.support_requests
          USING ("TenantId"::text = current_setting('app.tenant_id', true))
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true)
            AND "RequestedByUserId"::text = current_setting('app.user_id', true));
        ALTER TABLE hub_client.action_plans ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.action_plans FORCE ROW LEVEL SECURITY;
        CREATE POLICY diagnostic_plan_tenant ON hub_client.action_plans
          USING ("TenantId"::text = current_setting('app.tenant_id', true))
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));
        ALTER TABLE hub_client.action_items ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.action_items FORCE ROW LEVEL SECURITY;
        CREATE POLICY diagnostic_item_tenant ON hub_client.action_items
          USING ("TenantId"::text = current_setting('app.tenant_id', true))
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));
        CREATE TABLE hub_client.diagnostic_guidance_followups (
          tenant_id uuid NOT NULL, diagnostic_id uuid NOT NULL, priority_version integer NOT NULL,
          kind text NOT NULL CHECK (kind IN ('support','plan')), support_id uuid, plan_id uuid,
          actor_id uuid NOT NULL, created_at timestamptz NOT NULL DEFAULT now(),
          PRIMARY KEY (tenant_id, diagnostic_id, priority_version, kind),
          CHECK ((kind = 'support' AND support_id IS NOT NULL AND plan_id IS NULL)
              OR (kind = 'plan' AND plan_id IS NOT NULL AND support_id IS NULL)),
          FOREIGN KEY (tenant_id, diagnostic_id, priority_version)
            REFERENCES hub_client.diagnostic_priorities (tenant_id, diagnostic_id, version),
          FOREIGN KEY (tenant_id, support_id) REFERENCES hub_client.support_requests ("TenantId", "Id"),
          FOREIGN KEY (tenant_id, plan_id) REFERENCES hub_client.action_plans ("TenantId", "Id")
        );
        ALTER TABLE hub_client.diagnostic_guidance_followups ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.diagnostic_guidance_followups FORCE ROW LEVEL SECURITY;
        CREATE POLICY guidance_followup_tenant ON hub_client.diagnostic_guidance_followups
          USING (tenant_id::text = current_setting('app.tenant_id', true))
          WITH CHECK (tenant_id::text = current_setting('app.tenant_id', true)
            AND actor_id::text = current_setting('app.user_id', true));
        """);

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DROP TABLE hub_client.diagnostic_guidance_followups;
        DROP POLICY diagnostic_item_tenant ON hub_client.action_items;
        ALTER TABLE hub_client.action_items DISABLE ROW LEVEL SECURITY;
        DROP POLICY diagnostic_plan_tenant ON hub_client.action_plans;
        ALTER TABLE hub_client.action_plans DISABLE ROW LEVEL SECURITY;
        DROP POLICY diagnostic_support_tenant ON hub_client.support_requests;
        ALTER TABLE hub_client.support_requests DISABLE ROW LEVEL SECURITY;
        """);
}
