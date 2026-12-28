using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270113000000_PrivacyCompletion")]
public sealed class PrivacyCompletion : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        ALTER TABLE hub_client.privacy_disposals ADD COLUMN mode text NOT NULL DEFAULT 'manual'
          CHECK (mode IN ('manual','scheduled'));
        CREATE POLICY privacy_retention_worker ON hub_client.privacy_retention FOR SELECT
          USING (current_setting('app.privacy_worker',true) = 'on');
        CREATE TABLE hub_client.privacy_denials (
          id uuid PRIMARY KEY, tenant_id uuid NOT NULL, actor_id uuid NOT NULL, operation text NOT NULL,
          bucket timestamptz NOT NULL, created_at timestamptz NOT NULL DEFAULT now(),
          UNIQUE (tenant_id,actor_id,operation,bucket)
        );
        ALTER TABLE hub_client.privacy_denials ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.privacy_denials FORCE ROW LEVEL SECURITY;
        CREATE POLICY privacy_denial_scope ON hub_client.privacy_denials
          USING (tenant_id::text = current_setting('app.tenant_id',true))
          WITH CHECK (tenant_id::text = current_setting('app.tenant_id',true)
            AND actor_id::text = current_setting('app.user_id',true));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("""
        DROP TABLE hub_client.privacy_denials;
        DROP POLICY privacy_retention_worker ON hub_client.privacy_retention;
        ALTER TABLE hub_client.privacy_disposals DROP COLUMN mode;
        """);
}
