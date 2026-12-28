using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270131000000_CommercialOffers")]
public sealed class CommercialOffers : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        CREATE TABLE hub_catalog.commercial_offers (
          id uuid PRIMARY KEY, plan_version_id uuid NOT NULL REFERENCES hub_catalog.subscription_plan_versions("Id"),
          audience text NOT NULL, conditions text NOT NULL, currency text NOT NULL CHECK(currency IN ('BRL','USD','EUR')),
          price numeric(18,2) NOT NULL CHECK(price>=0), effective_from date NOT NULL, effective_until date,
          approved_by uuid NOT NULL, created_at timestamptz NOT NULL DEFAULT now(),
          CHECK(effective_until IS NULL OR effective_until>=effective_from)
        );
        ALTER TABLE hub_catalog.commercial_offers ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_catalog.commercial_offers FORCE ROW LEVEL SECURITY;
        CREATE POLICY offer_read ON hub_catalog.commercial_offers FOR SELECT
          USING (hub_management.catalog_admin() OR (effective_from<=current_date AND (effective_until IS NULL OR effective_until>=current_date)));
        CREATE POLICY offer_insert ON hub_catalog.commercial_offers FOR INSERT
          WITH CHECK (hub_management.catalog_admin() AND approved_by::text=current_setting('app.user_id',true));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("DROP TABLE hub_catalog.commercial_offers;");
}
