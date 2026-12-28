using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261226000000_DiagnosticPriorities")]
public sealed class DiagnosticPriorities : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        CREATE TABLE hub_client.diagnostic_priorities (
          id uuid PRIMARY KEY, tenant_id uuid NOT NULL, diagnostic_id uuid NOT NULL, run_id uuid NOT NULL,
          dimension_id uuid NOT NULL REFERENCES hub_catalog.dimensions ("Id"),
          version integer NOT NULL CHECK (version > 0), actor_id uuid NOT NULL,
          reason text NOT NULL CHECK (length(btrim(reason)) BETWEEN 1 AND 2000),
          created_at timestamptz NOT NULL DEFAULT now(),
          UNIQUE (tenant_id, diagnostic_id, version),
          FOREIGN KEY (tenant_id, diagnostic_id, run_id) REFERENCES hub_client.diagnostic_runs ("TenantId", "DiagnosticId", "Id")
        );
        ALTER TABLE hub_client.diagnostic_priorities ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.diagnostic_priorities FORCE ROW LEVEL SECURITY;
        CREATE POLICY diagnostic_priority_tenant ON hub_client.diagnostic_priorities
          USING (tenant_id::text = current_setting('app.tenant_id', true))
          WITH CHECK (tenant_id::text = current_setting('app.tenant_id', true)
            AND actor_id::text = current_setting('app.user_id', true));
        CREATE TRIGGER immutable_diagnostic_priority BEFORE UPDATE OR DELETE ON hub_client.diagnostic_priorities
          FOR EACH ROW EXECUTE FUNCTION hub_client.freeze_review_version();
        """);

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DROP TABLE hub_client.diagnostic_priorities;
        """);
}
