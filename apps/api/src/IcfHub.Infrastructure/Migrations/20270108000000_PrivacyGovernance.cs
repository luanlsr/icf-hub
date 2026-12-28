using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270108000000_PrivacyGovernance")]
public sealed class PrivacyGovernance : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        CREATE TABLE hub_client.privacy_cases (
          id uuid PRIMARY KEY, tenant_id uuid NOT NULL, requester_id uuid NOT NULL,
          kind text NOT NULL CHECK (kind IN ('export','correct','anonymize','delete')),
          scope text NOT NULL, target_id uuid, replacement text, purpose text NOT NULL,
          legal_basis text NOT NULL, reason text NOT NULL,
          status text NOT NULL CHECK (status IN ('pending','approved','rejected','completed','restricted')),
          reviewer_id uuid, review_reason text, result jsonb, outcome text,
          created_at timestamptz NOT NULL DEFAULT now(), reviewed_at timestamptz, completed_at timestamptz,
          UNIQUE (tenant_id,id)
        );
        CREATE TABLE hub_client.privacy_retention (
          id uuid PRIMARY KEY, tenant_id uuid NOT NULL, version integer NOT NULL,
          classification text NOT NULL, purpose text NOT NULL, days integer NOT NULL CHECK (days > 0),
          approved_by uuid NOT NULL, created_at timestamptz NOT NULL DEFAULT now(), UNIQUE (tenant_id,version), UNIQUE (tenant_id,id)
        );
        CREATE TABLE hub_client.privacy_disposals (
          id uuid PRIMARY KEY, tenant_id uuid NOT NULL, policy_id uuid NOT NULL, actor_id uuid NOT NULL,
          removed integer NOT NULL, created_at timestamptz NOT NULL DEFAULT now(),
          FOREIGN KEY (tenant_id,policy_id) REFERENCES hub_client.privacy_retention (tenant_id,id)
        );
        CREATE TABLE hub_client.privacy_incidents (
          id uuid PRIMARY KEY, tenant_id uuid NOT NULL, reporter_id uuid NOT NULL, title text NOT NULL,
          severity text NOT NULL CHECK (severity IN ('low','medium','high','critical')),
          context text NOT NULL, status text NOT NULL CHECK (status IN ('open','investigating','resolved')),
          created_at timestamptz NOT NULL DEFAULT now(), updated_at timestamptz NOT NULL DEFAULT now()
        );
        DO $p$ DECLARE t text; BEGIN
          FOREACH t IN ARRAY ARRAY['privacy_cases','privacy_retention','privacy_disposals','privacy_incidents'] LOOP
            EXECUTE format('ALTER TABLE hub_client.%I ENABLE ROW LEVEL SECURITY', t);
            EXECUTE format('ALTER TABLE hub_client.%I FORCE ROW LEVEL SECURITY', t);
            EXECUTE format('CREATE POLICY privacy_scope ON hub_client.%I USING (tenant_id::text = current_setting(''app.tenant_id'', true)) WITH CHECK (tenant_id::text = current_setting(''app.tenant_id'', true))', t);
          END LOOP;
        END $p$;
        """);

    protected override void Down(MigrationBuilder m) => m.Sql("""
        DROP TABLE hub_client.privacy_disposals, hub_client.privacy_incidents,
          hub_client.privacy_retention, hub_client.privacy_cases;
        """);
}
