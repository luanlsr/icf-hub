using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270125000000_WorkIntelligenceLinks")]
public sealed class WorkIntelligenceLinks : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        CREATE TABLE hub_management.work_intelligence_links (
          id uuid PRIMARY KEY, organization_id uuid NOT NULL, account_id uuid NOT NULL, tenant_id uuid NOT NULL,
          project_id uuid NOT NULL, task_id uuid, diagnostic_id uuid NOT NULL, template_id uuid NOT NULL,
          template_version integer NOT NULL, review_id uuid, unit_id uuid, dimension_id uuid, goal_id uuid,
          plan_id uuid, metric_id uuid, actor_id uuid NOT NULL, created_at timestamptz NOT NULL DEFAULT now(),
          revoked_at timestamptz, revoked_by uuid,
          FOREIGN KEY (organization_id,account_id) REFERENCES hub_management.client_accounts ("OrganizationId","Id"),
          FOREIGN KEY (organization_id,project_id) REFERENCES hub_management.projects ("OrganizationId","Id"),
          FOREIGN KEY (organization_id,task_id) REFERENCES hub_management.work_tasks ("OrganizationId","Id"),
          FOREIGN KEY (tenant_id,diagnostic_id) REFERENCES hub_client.diagnostics ("TenantId","Id"),
          FOREIGN KEY (template_id) REFERENCES hub_catalog.diagnostic_templates ("Id"),
          FOREIGN KEY (review_id) REFERENCES hub_client.diagnostic_review_versions (id),
          FOREIGN KEY (tenant_id,goal_id) REFERENCES hub_client.goals ("TenantId","Id"),
          FOREIGN KEY (tenant_id,plan_id) REFERENCES hub_client.action_plans ("TenantId","Id"),
          FOREIGN KEY (tenant_id,metric_id) REFERENCES hub_client.metric_definitions ("TenantId","Id"),
          FOREIGN KEY (dimension_id) REFERENCES hub_catalog.dimensions ("Id")
        );
        CREATE UNIQUE INDEX work_intelligence_active ON hub_management.work_intelligence_links
          (organization_id,project_id,coalesce(task_id,'00000000-0000-0000-0000-000000000000'::uuid),diagnostic_id,
           coalesce(dimension_id,'00000000-0000-0000-0000-000000000000'::uuid),
           coalesce(goal_id,'00000000-0000-0000-0000-000000000000'::uuid),
           coalesce(plan_id,'00000000-0000-0000-0000-000000000000'::uuid),
           coalesce(metric_id,'00000000-0000-0000-0000-000000000000'::uuid)) WHERE revoked_at IS NULL;
        ALTER TABLE hub_management.work_intelligence_links ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_management.work_intelligence_links FORCE ROW LEVEL SECURITY;
        CREATE POLICY work_intel_read ON hub_management.work_intelligence_links FOR SELECT USING
          (hub_management.work_can(organization_id,'work.read') AND hub_management.work_scope(organization_id,account_id));
        CREATE POLICY work_intel_insert ON hub_management.work_intelligence_links FOR INSERT WITH CHECK
          (hub_management.work_can(organization_id,'work.write') AND hub_management.work_scope(organization_id,account_id)
            AND actor_id::text = current_setting('app.user_id',true) AND tenant_id::text = current_setting('app.tenant_id',true)
            AND EXISTS (SELECT 1 FROM hub_management.client_accounts a WHERE a."OrganizationId" = organization_id
              AND a."Id" = account_id AND a."TenantId" = tenant_id AND a."Status" = 'active')
            AND EXISTS (SELECT 1 FROM hub_management.projects p WHERE p."OrganizationId" = organization_id
              AND p."Id" = project_id AND p."ClientAccountId" = account_id)
            AND (task_id IS NULL OR EXISTS (SELECT 1 FROM hub_management.work_tasks t
              WHERE t."OrganizationId" = organization_id AND t."Id" = task_id AND t."ProjectId" = project_id)));
        CREATE POLICY work_intel_revoke ON hub_management.work_intelligence_links FOR UPDATE USING
          (hub_management.work_can(organization_id,'work.write') AND hub_management.work_scope(organization_id,account_id))
          WITH CHECK (hub_management.work_can(organization_id,'work.write') AND hub_management.work_scope(organization_id,account_id)
            AND revoked_by::text = current_setting('app.user_id',true) AND revoked_at IS NOT NULL);
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("DROP TABLE hub_management.work_intelligence_links;");
}
