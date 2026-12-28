using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270201000000_XpVerification")]
public sealed class XpVerification : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        CREATE TABLE hub_client.xp_verifications (
          id uuid PRIMARY KEY, tenant_id uuid NOT NULL, action_id uuid NOT NULL, event_id uuid NOT NULL,
          kind text NOT NULL CHECK(kind IN ('approved','reversed')), actor_id uuid NOT NULL,
          reason text NOT NULL CHECK(length(btrim(reason)) BETWEEN 1 AND 2000), created_at timestamptz NOT NULL DEFAULT now(),
          UNIQUE(tenant_id,action_id,kind),
          FOREIGN KEY(tenant_id,action_id) REFERENCES hub_client.action_items("TenantId","Id"),
          FOREIGN KEY(tenant_id,event_id) REFERENCES hub_client.xp_events("TenantId","Id")
        );
        ALTER TABLE hub_client.xp_verifications ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.xp_verifications FORCE ROW LEVEL SECURITY;
        CREATE POLICY xp_verify_read ON hub_client.xp_verifications FOR SELECT
          USING(tenant_id::text=current_setting('app.tenant_id',true));
        CREATE POLICY xp_verify_insert ON hub_client.xp_verifications FOR INSERT WITH CHECK
          (tenant_id::text=current_setting('app.tenant_id',true) AND actor_id::text=current_setting('app.user_id',true));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("DROP TABLE hub_client.xp_verifications;");
}
