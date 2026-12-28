using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270105000000_CatalogPublicationHistory")]
public sealed class CatalogPublicationHistory : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        CREATE TABLE hub_management.catalog_publications (
          id uuid PRIMARY KEY, actor_id uuid NOT NULL, kind text NOT NULL, resource_id uuid NOT NULL,
          created_at timestamptz NOT NULL DEFAULT now()
        );
        ALTER TABLE hub_management.catalog_publications ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_management.catalog_publications FORCE ROW LEVEL SECURITY;
        CREATE POLICY catalog_publication_admin ON hub_management.catalog_publications
          USING (hub_management.catalog_admin())
          WITH CHECK (hub_management.catalog_admin() AND actor_id::text = current_setting('app.user_id', true));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("DROP TABLE hub_management.catalog_publications;");
}
