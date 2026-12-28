using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261224230000_ProvisionalDiagnosticRuns")]
public sealed class ProvisionalDiagnosticRuns : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        ALTER TABLE hub_client.diagnostic_runs ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.diagnostic_runs FORCE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.dimension_scores ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.dimension_scores FORCE ROW LEVEL SECURITY;
        CREATE POLICY diagnostic_run_tenant ON hub_client.diagnostic_runs
          USING ("TenantId"::text = current_setting('app.tenant_id', true))
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));
        CREATE POLICY diagnostic_score_tenant ON hub_client.dimension_scores
          USING ("TenantId"::text = current_setting('app.tenant_id', true))
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));
        CREATE TABLE hub_client.diagnostic_jobs (
          id uuid PRIMARY KEY, tenant_id uuid NOT NULL, run_id uuid NOT NULL, actor_id uuid NOT NULL,
          status text NOT NULL CHECK (status IN ('queued','running','failed','completed')),
          attempts integer NOT NULL DEFAULT 0, lease_token uuid, lease_until timestamptz,
          created_at timestamptz NOT NULL DEFAULT now(),
          UNIQUE (tenant_id, run_id),
          FOREIGN KEY (tenant_id, run_id) REFERENCES hub_client.diagnostic_runs ("TenantId", "Id")
        );
        CREATE INDEX diagnostic_jobs_poll ON hub_client.diagnostic_jobs (status, lease_until, created_at);
        ALTER TABLE hub_client.diagnostic_jobs ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.diagnostic_jobs FORCE ROW LEVEL SECURITY;
        CREATE POLICY diagnostic_job_tenant ON hub_client.diagnostic_jobs
          USING (tenant_id::text = current_setting('app.tenant_id', true))
          WITH CHECK (tenant_id::text = current_setting('app.tenant_id', true));
        CREATE POLICY diagnostic_job_worker_read ON hub_client.diagnostic_jobs FOR SELECT
          USING (current_setting('app.diagnostic_worker', true) = 'on');
        CREATE POLICY diagnostic_job_worker_update ON hub_client.diagnostic_jobs FOR UPDATE
          USING (current_setting('app.diagnostic_worker', true) = 'on')
          WITH CHECK (current_setting('app.diagnostic_worker', true) = 'on');
        """);

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DROP TABLE hub_client.diagnostic_jobs;
        DROP POLICY diagnostic_score_tenant ON hub_client.dimension_scores;
        DROP POLICY diagnostic_run_tenant ON hub_client.diagnostic_runs;
        """);
}
