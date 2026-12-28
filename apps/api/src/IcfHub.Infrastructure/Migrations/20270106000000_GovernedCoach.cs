using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270106000000_GovernedCoach")]
public sealed class GovernedCoach : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        ALTER TABLE hub_client.ai_runs ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.ai_runs FORCE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.ai_drafts ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.ai_drafts FORCE ROW LEVEL SECURITY;
        CREATE POLICY coach_run_scope ON hub_client.ai_runs
          USING ("TenantId"::text = current_setting('app.tenant_id', true))
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));
        CREATE POLICY coach_draft_scope ON hub_client.ai_drafts
          USING ("TenantId"::text = current_setting('app.tenant_id', true))
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));
        CREATE TABLE hub_client.coach_jobs (
          id uuid PRIMARY KEY, tenant_id uuid NOT NULL, run_id uuid NOT NULL, actor_id uuid NOT NULL,
          diagnostic_run_id uuid NOT NULL, status text NOT NULL CHECK (status IN ('queued','running','failed','completed')),
          attempts integer NOT NULL DEFAULT 0, lease_token uuid, lease_until timestamptz,
          created_at timestamptz NOT NULL DEFAULT now(), UNIQUE (tenant_id, run_id),
          FOREIGN KEY (tenant_id, run_id) REFERENCES hub_client.ai_runs ("TenantId", "Id"),
          FOREIGN KEY (tenant_id, diagnostic_run_id) REFERENCES hub_client.diagnostic_runs ("TenantId", "Id")
        );
        CREATE INDEX coach_jobs_poll ON hub_client.coach_jobs (status, lease_until, created_at);
        CREATE TABLE hub_client.coach_results (
          tenant_id uuid NOT NULL, run_id uuid NOT NULL, result jsonb NOT NULL,
          PRIMARY KEY (tenant_id, run_id), FOREIGN KEY (tenant_id, run_id) REFERENCES hub_client.ai_runs ("TenantId", "Id")
        );
        CREATE TABLE hub_client.coach_reviews (
          tenant_id uuid NOT NULL, draft_id uuid NOT NULL, actor_id uuid NOT NULL, decision text NOT NULL,
          reason text NOT NULL, created_at timestamptz NOT NULL DEFAULT now(),
          PRIMARY KEY (tenant_id, draft_id), FOREIGN KEY (tenant_id, draft_id) REFERENCES hub_client.ai_drafts ("TenantId", "Id")
        );
        CREATE TABLE hub_client.coach_applications (
          tenant_id uuid NOT NULL, draft_id uuid NOT NULL, goal_id uuid NOT NULL, actor_id uuid NOT NULL,
          created_at timestamptz NOT NULL DEFAULT now(), PRIMARY KEY (tenant_id, draft_id),
          FOREIGN KEY (tenant_id, draft_id) REFERENCES hub_client.ai_drafts ("TenantId", "Id"),
          FOREIGN KEY (tenant_id, goal_id) REFERENCES hub_client.goals ("TenantId", "Id")
        );
        DO $p$ DECLARE t text; BEGIN
          FOREACH t IN ARRAY ARRAY['coach_jobs','coach_results','coach_reviews','coach_applications'] LOOP
            EXECUTE format('ALTER TABLE hub_client.%I ENABLE ROW LEVEL SECURITY', t);
            EXECUTE format('ALTER TABLE hub_client.%I FORCE ROW LEVEL SECURITY', t);
            EXECUTE format('CREATE POLICY coach_tenant ON hub_client.%I USING (tenant_id::text = current_setting(''app.tenant_id'', true)) WITH CHECK (tenant_id::text = current_setting(''app.tenant_id'', true))', t);
          END LOOP;
        END $p$;
        CREATE POLICY coach_worker_read ON hub_client.coach_jobs FOR SELECT
          USING (current_setting('app.ai_worker', true) = 'on');
        CREATE POLICY coach_worker_update ON hub_client.coach_jobs FOR UPDATE
          USING (current_setting('app.ai_worker', true) = 'on')
          WITH CHECK (current_setting('app.ai_worker', true) = 'on');
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("""
        DROP TABLE hub_client.coach_applications, hub_client.coach_reviews, hub_client.coach_results, hub_client.coach_jobs;
        DROP POLICY coach_draft_scope ON hub_client.ai_drafts;
        DROP POLICY coach_run_scope ON hub_client.ai_runs;
        """);
}
