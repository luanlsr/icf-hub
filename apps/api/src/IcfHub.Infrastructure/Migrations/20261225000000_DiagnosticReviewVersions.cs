using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261225000000_DiagnosticReviewVersions")]
public sealed class DiagnosticReviewVersions : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        CREATE UNIQUE INDEX diagnostic_run_identity ON hub_client.diagnostic_runs ("TenantId", "DiagnosticId", "Id");
        CREATE TABLE hub_client.diagnostic_review_versions (
          id uuid PRIMARY KEY, tenant_id uuid NOT NULL, diagnostic_id uuid NOT NULL, run_id uuid NOT NULL,
          version integer NOT NULL CHECK (version > 0), reviewer_id uuid NOT NULL,
          decision text NOT NULL CHECK (decision IN ('approved','changes_requested')),
          reason text NOT NULL CHECK (length(btrim(reason)) BETWEEN 1 AND 2000),
          created_at timestamptz NOT NULL DEFAULT now(),
          UNIQUE (tenant_id, diagnostic_id, version),
          FOREIGN KEY (tenant_id, diagnostic_id) REFERENCES hub_client.diagnostics ("TenantId", "Id"),
          FOREIGN KEY (tenant_id, diagnostic_id, run_id) REFERENCES hub_client.diagnostic_runs ("TenantId", "DiagnosticId", "Id")
        );
        ALTER TABLE hub_client.diagnostic_review_versions ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.diagnostic_review_versions FORCE ROW LEVEL SECURITY;
        CREATE POLICY diagnostic_review_tenant ON hub_client.diagnostic_review_versions
          USING (tenant_id::text = current_setting('app.tenant_id', true))
          WITH CHECK (tenant_id::text = current_setting('app.tenant_id', true)
            AND reviewer_id::text = current_setting('app.user_id', true));
        CREATE FUNCTION hub_client.freeze_review_version() RETURNS trigger LANGUAGE plpgsql AS $$
        BEGIN
          RAISE EXCEPTION 'Diagnostic review versions are immutable' USING ERRCODE = '23514';
        END $$;
        CREATE TRIGGER immutable_diagnostic_review BEFORE UPDATE OR DELETE ON hub_client.diagnostic_review_versions
          FOR EACH ROW EXECUTE FUNCTION hub_client.freeze_review_version();
        """);

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DROP TABLE hub_client.diagnostic_review_versions;
        DROP FUNCTION hub_client.freeze_review_version();
        DROP INDEX hub_client.diagnostic_run_identity;
        """);
}
