using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270115000000_PrivacyOwnerClock")]
public sealed class PrivacyOwnerClock : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        CREATE TABLE hub_client.privacy_unit_owner_clock (
          tenant_id uuid NOT NULL, unit_id uuid NOT NULL, changed_at timestamptz NOT NULL DEFAULT now(),
          PRIMARY KEY (tenant_id,unit_id), FOREIGN KEY (tenant_id,unit_id) REFERENCES business_units ("TenantId","Id")
        );
        INSERT INTO hub_client.privacy_unit_owner_clock (tenant_id,unit_id,changed_at)
          SELECT "TenantId","Id",now() FROM business_units;
        ALTER TABLE hub_client.privacy_unit_owner_clock ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.privacy_unit_owner_clock FORCE ROW LEVEL SECURITY;
        CREATE POLICY privacy_owner_clock_scope ON hub_client.privacy_unit_owner_clock
          USING (tenant_id::text = current_setting('app.tenant_id',true))
          WITH CHECK (tenant_id::text = current_setting('app.tenant_id',true));
        CREATE FUNCTION hub_client.track_unit_owner() RETURNS trigger LANGUAGE plpgsql AS $$
        BEGIN
          IF TG_OP = 'INSERT' OR NEW."Owner" IS DISTINCT FROM OLD."Owner" THEN
            INSERT INTO hub_client.privacy_unit_owner_clock (tenant_id,unit_id,changed_at)
              VALUES (NEW."TenantId",NEW."Id",now())
              ON CONFLICT (tenant_id,unit_id) DO UPDATE SET changed_at = excluded.changed_at;
          END IF;
          RETURN NEW;
        END $$;
        CREATE TRIGGER privacy_unit_owner_change AFTER INSERT OR UPDATE OF "Owner" ON business_units
          FOR EACH ROW EXECUTE FUNCTION hub_client.track_unit_owner();
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("""
        DROP TRIGGER privacy_unit_owner_change ON business_units;
        DROP FUNCTION hub_client.track_unit_owner();
        DROP TABLE hub_client.privacy_unit_owner_clock;
        """);
}
