using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261224210000_DiagnosticDimensions")]
public sealed class DiagnosticDimensions : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        CREATE POLICY diagnostic_catalog_methodology_dimensions ON hub_catalog.methodology_dimensions FOR SELECT
          USING (EXISTS (SELECT 1 FROM hub_catalog.methodology_versions v
            WHERE v."Id" = "MethodologyVersionId" AND v."Status" = 'published'));
        CREATE FUNCTION hub_catalog.validate_questionnaire_dimensions() RETURNS trigger LANGUAGE plpgsql AS $$
        BEGIN
          IF NEW."Status" = 'published' AND OLD."Status" <> 'published' THEN
            IF NOT EXISTS (SELECT 1 FROM hub_catalog.methodology_dimensions d WHERE d."MethodologyVersionId" = NEW."MethodologyVersionId")
              OR EXISTS (SELECT 1 FROM hub_catalog.diagnostic_questions q WHERE q."DiagnosticTemplateId" = NEW."Id"
                AND NOT EXISTS (SELECT 1 FROM hub_catalog.methodology_dimensions d
                  WHERE d."MethodologyVersionId" = NEW."MethodologyVersionId" AND d."DimensionId" = q."DimensionId")) THEN
              RAISE EXCEPTION 'Question dimensions must belong to the methodology version' USING ERRCODE = '23514';
            END IF;
          END IF;
          RETURN NEW;
        END $$;
        CREATE TRIGGER validate_dimensions BEFORE UPDATE ON hub_catalog.diagnostic_templates
          FOR EACH ROW EXECUTE FUNCTION hub_catalog.validate_questionnaire_dimensions();
        CREATE FUNCTION hub_catalog.guard_published_mapping() RETURNS trigger LANGUAGE plpgsql AS $$
        BEGIN
          IF TG_OP <> 'INSERT' AND EXISTS (SELECT 1 FROM hub_catalog.methodology_versions v
            WHERE v."Id" = OLD."MethodologyVersionId" AND v."Status" = 'published') THEN
            RAISE EXCEPTION 'Published dimension mappings are immutable' USING ERRCODE = '23514';
          END IF;
          IF TG_OP <> 'DELETE' AND EXISTS (SELECT 1 FROM hub_catalog.methodology_versions v
            WHERE v."Id" = NEW."MethodologyVersionId" AND v."Status" = 'published') THEN
            RAISE EXCEPTION 'Published dimension mappings are immutable' USING ERRCODE = '23514';
          END IF;
          RETURN CASE WHEN TG_OP = 'DELETE' THEN OLD ELSE NEW END;
        END $$;
        CREATE TRIGGER freeze_mapping BEFORE INSERT OR UPDATE OR DELETE ON hub_catalog.methodology_dimensions
          FOR EACH ROW EXECUTE FUNCTION hub_catalog.guard_published_mapping();
        """);

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DROP TRIGGER freeze_mapping ON hub_catalog.methodology_dimensions;
        DROP FUNCTION hub_catalog.guard_published_mapping();
        DROP TRIGGER validate_dimensions ON hub_catalog.diagnostic_templates;
        DROP FUNCTION hub_catalog.validate_questionnaire_dimensions();
        DROP POLICY diagnostic_catalog_methodology_dimensions ON hub_catalog.methodology_dimensions;
        """);
}
