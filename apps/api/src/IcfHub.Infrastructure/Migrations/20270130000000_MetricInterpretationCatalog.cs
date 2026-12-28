using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270130000000_MetricInterpretationCatalog")]
public sealed class MetricInterpretationCatalog : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        CREATE TABLE hub_client.metric_interpretations (
          id uuid PRIMARY KEY, tenant_id uuid NOT NULL, definition_id uuid NOT NULL,
          category text NOT NULL CHECK(category IN ('service','first-response','follow-up','loss','objection','seller','margin','discount','stock','mix')),
          grain text NOT NULL CHECK(grain IN ('company','unit')), source text NOT NULL,
          description text NOT NULL, formula_reference text, version integer NOT NULL CHECK(version>0), approved_by uuid NOT NULL,
          created_at timestamptz NOT NULL DEFAULT now(),
          FOREIGN KEY(tenant_id,definition_id) REFERENCES hub_client.metric_definitions("TenantId","Id"),
          UNIQUE(tenant_id,definition_id,category,grain,source,version)
        );
        ALTER TABLE hub_client.metric_interpretations ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.metric_interpretations FORCE ROW LEVEL SECURITY;
        CREATE POLICY interpretation_read ON hub_client.metric_interpretations FOR SELECT
          USING (tenant_id::text=current_setting('app.tenant_id',true));
        CREATE POLICY interpretation_insert ON hub_client.metric_interpretations FOR INSERT WITH CHECK
          (tenant_id::text=current_setting('app.tenant_id',true) AND approved_by::text=current_setting('app.user_id',true));
        CREATE UNIQUE INDEX interpretation_tenant_id ON hub_client.metric_interpretations(tenant_id,id);
        CREATE TABLE hub_client.metric_alert_rules (
          id uuid PRIMARY KEY, tenant_id uuid NOT NULL, interpretation_id uuid NOT NULL,
          kind text NOT NULL CHECK(kind IN ('conversion','unanswered-leads','target-risk','stagnation')),
          comparison text NOT NULL CHECK(comparison IN ('lt','gt','eq')), threshold numeric(24,8) NOT NULL,
          reason text NOT NULL, next_step text NOT NULL, approved_by uuid NOT NULL, created_at timestamptz NOT NULL DEFAULT now(),
          FOREIGN KEY(tenant_id,interpretation_id) REFERENCES hub_client.metric_interpretations(tenant_id,id),
          UNIQUE(tenant_id,interpretation_id,kind)
        );
        ALTER TABLE hub_client.metric_alert_rules ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.metric_alert_rules FORCE ROW LEVEL SECURITY;
        CREATE POLICY alert_rule_read ON hub_client.metric_alert_rules FOR SELECT
          USING (tenant_id::text=current_setting('app.tenant_id',true));
        CREATE POLICY alert_rule_insert ON hub_client.metric_alert_rules FOR INSERT WITH CHECK
          (tenant_id::text=current_setting('app.tenant_id',true) AND approved_by::text=current_setting('app.user_id',true));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("DROP TABLE hub_client.metric_alert_rules,hub_client.metric_interpretations;");
}
