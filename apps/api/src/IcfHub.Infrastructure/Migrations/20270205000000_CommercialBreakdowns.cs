using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270205000000_CommercialBreakdowns")]
public sealed class CommercialBreakdowns : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
      ALTER TABLE hub_client.metric_interpretations DROP CONSTRAINT metric_interpretations_grain_check;
      ALTER TABLE hub_client.metric_interpretations ADD CONSTRAINT metric_interpretations_grain_check
        CHECK(grain IN ('company','unit','seller','product'));
      CREATE TABLE hub_client.commercial_observations (
        id uuid PRIMARY KEY, tenant_id uuid NOT NULL, definition_id uuid NOT NULL, unit_id uuid NOT NULL,
        grain text NOT NULL CHECK(grain IN ('seller','product')), subject_key text NOT NULL, subject_label text NOT NULL,
        source text NOT NULL, value numeric(24,8) NOT NULL, period_start date NOT NULL, period_end date NOT NULL,
        version integer NOT NULL CHECK(version>0), entered_by uuid NOT NULL, created_at timestamptz NOT NULL DEFAULT now(),
        CHECK(period_end>=period_start),
        FOREIGN KEY(tenant_id,definition_id) REFERENCES hub_client.metric_definitions("TenantId","Id"),
        FOREIGN KEY(tenant_id,unit_id) REFERENCES public.business_units("TenantId","Id"),
        UNIQUE(tenant_id,definition_id,unit_id,grain,subject_key,source,period_start,period_end,version)
      );
      ALTER TABLE hub_client.commercial_observations ENABLE ROW LEVEL SECURITY;
      ALTER TABLE hub_client.commercial_observations FORCE ROW LEVEL SECURITY;
      CREATE POLICY commercial_read ON hub_client.commercial_observations FOR SELECT
        USING(tenant_id::text=current_setting('app.tenant_id',true));
      CREATE POLICY commercial_insert ON hub_client.commercial_observations FOR INSERT
        WITH CHECK(tenant_id::text=current_setting('app.tenant_id',true)
          AND entered_by::text=current_setting('app.user_id',true));
      """);
    protected override void Down(MigrationBuilder m) => m.Sql("""
      DROP TABLE hub_client.commercial_observations;
      DELETE FROM hub_client.metric_alert_rules WHERE interpretation_id IN
        (SELECT id FROM hub_client.metric_interpretations WHERE grain IN ('seller','product'));
      DELETE FROM hub_client.metric_interpretations WHERE grain IN ('seller','product');
      ALTER TABLE hub_client.metric_interpretations DROP CONSTRAINT metric_interpretations_grain_check;
      ALTER TABLE hub_client.metric_interpretations ADD CONSTRAINT metric_interpretations_grain_check CHECK(grain IN ('company','unit'));
      """);
}
