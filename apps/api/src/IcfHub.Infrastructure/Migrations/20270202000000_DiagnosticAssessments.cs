using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270202000000_DiagnosticAssessments")]
public sealed class DiagnosticAssessments : Migration
{
    protected override void Up(MigrationBuilder m)=>m.Sql("""
      CREATE TABLE hub_client.diagnostic_assessments (
        id uuid PRIMARY KEY, tenant_id uuid NOT NULL, diagnostic_id uuid NOT NULL, run_id uuid NOT NULL,
        dimension_id uuid NOT NULL REFERENCES hub_catalog.dimensions("Id"),
        kind text NOT NULL CHECK(kind IN ('support','counter','no-counter')), source text NOT NULL,
        detail text NOT NULL, actor_id uuid NOT NULL, created_at timestamptz NOT NULL DEFAULT now(),
        FOREIGN KEY(tenant_id,diagnostic_id,run_id) REFERENCES hub_client.diagnostic_runs("TenantId","DiagnosticId","Id")
      );
      CREATE TABLE hub_client.diagnostic_publications (
        id uuid PRIMARY KEY, tenant_id uuid NOT NULL, diagnostic_id uuid NOT NULL, review_id uuid NOT NULL
          REFERENCES hub_client.diagnostic_review_versions(id), actor_id uuid NOT NULL, reason text NOT NULL,
        created_at timestamptz NOT NULL DEFAULT now(), UNIQUE(tenant_id,review_id),
        FOREIGN KEY(tenant_id,diagnostic_id) REFERENCES hub_client.diagnostics("TenantId","Id")
      );
      DO $p$ DECLARE t text; BEGIN
        FOREACH t IN ARRAY ARRAY['diagnostic_assessments','diagnostic_publications'] LOOP
          EXECUTE format('ALTER TABLE hub_client.%I ENABLE ROW LEVEL SECURITY',t);
          EXECUTE format('ALTER TABLE hub_client.%I FORCE ROW LEVEL SECURITY',t);
          EXECUTE format('CREATE POLICY assessment_read ON hub_client.%I FOR SELECT USING (tenant_id::text=current_setting(''app.tenant_id'',true))',t);
          EXECUTE format('CREATE POLICY assessment_insert ON hub_client.%I FOR INSERT WITH CHECK (tenant_id::text=current_setting(''app.tenant_id'',true) AND actor_id::text=current_setting(''app.user_id'',true))',t);
        END LOOP;
      END $p$;
      """);
    protected override void Down(MigrationBuilder m)=>m.Sql("DROP TABLE hub_client.diagnostic_publications,hub_client.diagnostic_assessments;");
}
