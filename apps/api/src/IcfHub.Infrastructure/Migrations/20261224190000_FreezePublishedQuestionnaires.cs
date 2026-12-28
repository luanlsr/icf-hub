using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261224190000_FreezePublishedQuestionnaires")]
public sealed class FreezePublishedQuestionnaires : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        CREATE FUNCTION hub_catalog.guard_published_methodology() RETURNS trigger LANGUAGE plpgsql AS $$
        BEGIN
          IF OLD."Status" = 'published' THEN
            RAISE EXCEPTION 'Published methodology versions are immutable' USING ERRCODE = '23514';
          END IF;
          RETURN CASE WHEN TG_OP = 'DELETE' THEN OLD ELSE NEW END;
        END $$;
        CREATE TRIGGER freeze_methodology BEFORE UPDATE OR DELETE ON hub_catalog.methodology_versions
          FOR EACH ROW EXECUTE FUNCTION hub_catalog.guard_published_methodology();

        CREATE FUNCTION hub_catalog.guard_published_template() RETURNS trigger LANGUAGE plpgsql AS $$
        BEGIN
          IF TG_OP <> 'INSERT' AND OLD."Status" = 'published' THEN
            RAISE EXCEPTION 'Published questionnaires are immutable' USING ERRCODE = '23514';
          END IF;
          IF TG_OP <> 'DELETE' AND NEW."Status" = 'published' THEN
            IF TG_OP = 'INSERT' THEN
              RAISE EXCEPTION 'Create a draft questionnaire before publication' USING ERRCODE = '23514';
            END IF;
            IF NOT EXISTS (SELECT 1 FROM hub_catalog.methodology_versions m
                WHERE m."Id" = NEW."MethodologyVersionId" AND m."Status" = 'published')
              OR NOT EXISTS (SELECT 1 FROM hub_catalog.diagnostic_questions q WHERE q."DiagnosticTemplateId" = NEW."Id") THEN
              RAISE EXCEPTION 'Publication requires a published methodology and questions' USING ERRCODE = '23514';
            END IF;
          END IF;
          RETURN CASE WHEN TG_OP = 'DELETE' THEN OLD ELSE NEW END;
        END $$;
        CREATE TRIGGER freeze_template BEFORE INSERT OR UPDATE OR DELETE ON hub_catalog.diagnostic_templates
          FOR EACH ROW EXECUTE FUNCTION hub_catalog.guard_published_template();

        CREATE FUNCTION hub_catalog.guard_published_question() RETURNS trigger LANGUAGE plpgsql AS $$
        BEGIN
          IF TG_OP <> 'INSERT' THEN
            PERFORM 1 FROM hub_catalog.diagnostic_templates t WHERE t."Id" = OLD."DiagnosticTemplateId" FOR UPDATE;
          END IF;
          IF TG_OP <> 'DELETE' THEN
            PERFORM 1 FROM hub_catalog.diagnostic_templates t WHERE t."Id" = NEW."DiagnosticTemplateId" FOR UPDATE;
          END IF;
          IF TG_OP <> 'INSERT' AND EXISTS (SELECT 1 FROM hub_catalog.diagnostic_templates t
              WHERE t."Id" = OLD."DiagnosticTemplateId" AND t."Status" = 'published') THEN
            RAISE EXCEPTION 'Published questions are immutable' USING ERRCODE = '23514';
          END IF;
          IF TG_OP <> 'DELETE' AND EXISTS (SELECT 1 FROM hub_catalog.diagnostic_templates t
              WHERE t."Id" = NEW."DiagnosticTemplateId" AND t."Status" = 'published') THEN
            RAISE EXCEPTION 'Published questions are immutable' USING ERRCODE = '23514';
          END IF;
          RETURN CASE WHEN TG_OP = 'DELETE' THEN OLD ELSE NEW END;
        END $$;
        CREATE TRIGGER freeze_question BEFORE INSERT OR UPDATE OR DELETE ON hub_catalog.diagnostic_questions
          FOR EACH ROW EXECUTE FUNCTION hub_catalog.guard_published_question();

        CREATE FUNCTION hub_catalog.guard_published_option() RETURNS trigger LANGUAGE plpgsql AS $$
        BEGIN
          IF TG_OP <> 'INSERT' THEN
            PERFORM 1 FROM hub_catalog.diagnostic_templates t JOIN hub_catalog.diagnostic_questions q ON q."DiagnosticTemplateId" = t."Id"
              WHERE q."Id" = OLD."DiagnosticQuestionId" FOR UPDATE OF t;
          END IF;
          IF TG_OP <> 'DELETE' THEN
            PERFORM 1 FROM hub_catalog.diagnostic_templates t JOIN hub_catalog.diagnostic_questions q ON q."DiagnosticTemplateId" = t."Id"
              WHERE q."Id" = NEW."DiagnosticQuestionId" FOR UPDATE OF t;
          END IF;
          IF TG_OP <> 'INSERT' AND EXISTS (SELECT 1 FROM hub_catalog.diagnostic_questions q
              JOIN hub_catalog.diagnostic_templates t ON t."Id" = q."DiagnosticTemplateId"
              WHERE q."Id" = OLD."DiagnosticQuestionId" AND t."Status" = 'published') THEN
            RAISE EXCEPTION 'Published options are immutable' USING ERRCODE = '23514';
          END IF;
          IF TG_OP <> 'DELETE' AND EXISTS (SELECT 1 FROM hub_catalog.diagnostic_questions q
              JOIN hub_catalog.diagnostic_templates t ON t."Id" = q."DiagnosticTemplateId"
              WHERE q."Id" = NEW."DiagnosticQuestionId" AND t."Status" = 'published') THEN
            RAISE EXCEPTION 'Published options are immutable' USING ERRCODE = '23514';
          END IF;
          RETURN CASE WHEN TG_OP = 'DELETE' THEN OLD ELSE NEW END;
        END $$;
        CREATE TRIGGER freeze_option BEFORE INSERT OR UPDATE OR DELETE ON hub_catalog.diagnostic_options
          FOR EACH ROW EXECUTE FUNCTION hub_catalog.guard_published_option();

        CREATE FUNCTION hub_catalog.guard_published_dimension() RETURNS trigger LANGUAGE plpgsql AS $$
        BEGIN
          IF EXISTS (SELECT 1 FROM hub_catalog.diagnostic_questions q
              JOIN hub_catalog.diagnostic_templates t ON t."Id" = q."DiagnosticTemplateId"
              WHERE q."DimensionId" = OLD."Id" AND t."Status" = 'published') THEN
            RAISE EXCEPTION 'Dimensions used by published questionnaires are immutable' USING ERRCODE = '23514';
          END IF;
          RETURN CASE WHEN TG_OP = 'DELETE' THEN OLD ELSE NEW END;
        END $$;
        CREATE TRIGGER freeze_dimension BEFORE UPDATE OR DELETE ON hub_catalog.dimensions
          FOR EACH ROW EXECUTE FUNCTION hub_catalog.guard_published_dimension();
        """);

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DROP TRIGGER freeze_dimension ON hub_catalog.dimensions;
        DROP TRIGGER freeze_option ON hub_catalog.diagnostic_options;
        DROP TRIGGER freeze_question ON hub_catalog.diagnostic_questions;
        DROP TRIGGER freeze_template ON hub_catalog.diagnostic_templates;
        DROP TRIGGER freeze_methodology ON hub_catalog.methodology_versions;
        DROP FUNCTION hub_catalog.guard_published_dimension();
        DROP FUNCTION hub_catalog.guard_published_option();
        DROP FUNCTION hub_catalog.guard_published_question();
        DROP FUNCTION hub_catalog.guard_published_template();
        DROP FUNCTION hub_catalog.guard_published_methodology();
        """);
}
