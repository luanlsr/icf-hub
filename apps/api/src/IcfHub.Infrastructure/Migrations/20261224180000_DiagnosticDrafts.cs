using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261224180000_DiagnosticDrafts")]
public sealed class DiagnosticDrafts : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        ALTER TABLE hub_client.diagnostics ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.diagnostics FORCE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.diagnostic_answers ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.diagnostic_answers FORCE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.diagnostic_evidence ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.diagnostic_evidence FORCE ROW LEVEL SECURITY;
        CREATE POLICY diagnostic_catalog_versions ON hub_catalog.methodology_versions FOR SELECT USING ("Status" = 'published');
        CREATE POLICY diagnostic_catalog_templates ON hub_catalog.diagnostic_templates FOR SELECT
          USING ("Status" = 'published' AND EXISTS (SELECT 1 FROM hub_catalog.methodology_versions v WHERE v."Id" = "MethodologyVersionId" AND v."Status" = 'published'));
        CREATE POLICY diagnostic_catalog_questions ON hub_catalog.diagnostic_questions FOR SELECT
          USING (EXISTS (SELECT 1 FROM hub_catalog.diagnostic_templates t WHERE t."Id" = "DiagnosticTemplateId"));
        CREATE POLICY diagnostic_catalog_options ON hub_catalog.diagnostic_options FOR SELECT
          USING (EXISTS (SELECT 1 FROM hub_catalog.diagnostic_questions q WHERE q."Id" = "DiagnosticQuestionId"));
        CREATE POLICY diagnostic_catalog_dimensions ON hub_catalog.dimensions FOR SELECT USING (true);
        CREATE POLICY diagnostic_read ON hub_client.diagnostics FOR SELECT
          USING ("TenantId"::text = current_setting('app.tenant_id', true));
        CREATE POLICY diagnostic_insert ON hub_client.diagnostics FOR INSERT
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));
        CREATE POLICY diagnostic_update ON hub_client.diagnostics FOR UPDATE
          USING ("TenantId"::text = current_setting('app.tenant_id', true))
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));
        CREATE POLICY diagnostic_answer_read ON hub_client.diagnostic_answers FOR SELECT
          USING ("TenantId"::text = current_setting('app.tenant_id', true));
        CREATE POLICY diagnostic_answer_insert ON hub_client.diagnostic_answers FOR INSERT
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));
        CREATE POLICY diagnostic_answer_update ON hub_client.diagnostic_answers FOR UPDATE
          USING ("TenantId"::text = current_setting('app.tenant_id', true))
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));
        CREATE POLICY diagnostic_evidence_read ON hub_client.diagnostic_evidence FOR SELECT
          USING ("TenantId"::text = current_setting('app.tenant_id', true));
        """);

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DROP POLICY diagnostic_catalog_dimensions ON hub_catalog.dimensions;
        DROP POLICY diagnostic_catalog_options ON hub_catalog.diagnostic_options;
        DROP POLICY diagnostic_catalog_questions ON hub_catalog.diagnostic_questions;
        DROP POLICY diagnostic_catalog_templates ON hub_catalog.diagnostic_templates;
        DROP POLICY diagnostic_catalog_versions ON hub_catalog.methodology_versions;
        DROP POLICY diagnostic_evidence_read ON hub_client.diagnostic_evidence;
        DROP POLICY diagnostic_answer_update ON hub_client.diagnostic_answers;
        DROP POLICY diagnostic_answer_insert ON hub_client.diagnostic_answers;
        DROP POLICY diagnostic_answer_read ON hub_client.diagnostic_answers;
        DROP POLICY diagnostic_update ON hub_client.diagnostics;
        DROP POLICY diagnostic_insert ON hub_client.diagnostics;
        DROP POLICY diagnostic_read ON hub_client.diagnostics;
        """);
}
