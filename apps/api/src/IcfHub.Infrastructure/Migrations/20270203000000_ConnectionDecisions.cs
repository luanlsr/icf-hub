using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270203000000_ConnectionDecisions")]
public sealed class ConnectionDecisions : Migration
{
    protected override void Up(MigrationBuilder m)=>m.Sql("""
      CREATE TABLE hub_management.connection_decisions (
        id uuid PRIMARY KEY, area text NOT NULL CHECK(area IN ('sales','media')), provider text NOT NULL,
        access_model text NOT NULL, scopes text NOT NULL, evidence text NOT NULL, fallback text NOT NULL,
        decision text NOT NULL CHECK(decision IN ('proposed','approved','deferred')), version integer NOT NULL,
        actor_id uuid NOT NULL, created_at timestamptz NOT NULL DEFAULT now(), UNIQUE(area,version)
      );
      ALTER TABLE hub_management.connection_decisions ENABLE ROW LEVEL SECURITY;
      ALTER TABLE hub_management.connection_decisions FORCE ROW LEVEL SECURITY;
      CREATE POLICY connection_decision_read ON hub_management.connection_decisions FOR SELECT USING(hub_management.catalog_admin());
      CREATE POLICY connection_decision_insert ON hub_management.connection_decisions FOR INSERT
        WITH CHECK(hub_management.catalog_admin() AND actor_id::text=current_setting('app.user_id',true));
      """);
    protected override void Down(MigrationBuilder m)=>m.Sql("DROP TABLE hub_management.connection_decisions;");
}
