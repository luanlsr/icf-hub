using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261224160000_MetricImportQueue")]
public sealed class MetricImportQueue : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        CREATE TABLE hub_client.metric_import_jobs (
            id uuid PRIMARY KEY,
            tenant_id uuid NOT NULL,
            batch_id uuid NOT NULL,
            actor_id uuid NOT NULL,
            status text NOT NULL CHECK (status IN ('queued', 'running', 'failed', 'completed')),
            attempts integer NOT NULL DEFAULT 0,
            lease_token uuid,
            lease_until timestamptz,
            failure text,
            created_at timestamptz NOT NULL DEFAULT now(),
            updated_at timestamptz NOT NULL DEFAULT now(),
            UNIQUE (tenant_id, batch_id),
            FOREIGN KEY (tenant_id, batch_id) REFERENCES hub_client.data_import_batches ("TenantId", "Id")
        );
        CREATE INDEX metric_import_jobs_poll ON hub_client.metric_import_jobs (status, lease_until, created_at);
        ALTER TABLE hub_client.metric_import_jobs ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.metric_import_jobs FORCE ROW LEVEL SECURITY;
        CREATE POLICY metric_job_tenant ON hub_client.metric_import_jobs
            USING (tenant_id::text = current_setting('app.tenant_id', true))
            WITH CHECK (tenant_id::text = current_setting('app.tenant_id', true));
        CREATE POLICY metric_job_worker_read ON hub_client.metric_import_jobs FOR SELECT
            USING (current_setting('app.import_worker', true) = 'on');
        CREATE POLICY metric_job_worker_update ON hub_client.metric_import_jobs FOR UPDATE
            USING (current_setting('app.import_worker', true) = 'on')
            WITH CHECK (current_setting('app.import_worker', true) = 'on');
        """);

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("DROP TABLE hub_client.metric_import_jobs;");
}
