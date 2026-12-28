using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261224200000_DiagnosticEvidenceContext")]
public sealed class DiagnosticEvidenceContext : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        ALTER TABLE hub_client.diagnostic_evidence ADD COLUMN "SourceLabel" text, ADD COLUMN "AnswerFingerprint" text,
          ADD COLUMN "PeriodStart" date, ADD COLUMN "PeriodEnd" date,
          ADD CONSTRAINT diagnostic_evidence_period CHECK (
            ("PeriodStart" IS NULL AND "PeriodEnd" IS NULL) OR
            ("PeriodStart" IS NOT NULL AND "PeriodEnd" IS NOT NULL AND "PeriodEnd" >= "PeriodStart"));
        CREATE POLICY diagnostic_evidence_insert ON hub_client.diagnostic_evidence FOR INSERT
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));
        """);

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DROP POLICY diagnostic_evidence_insert ON hub_client.diagnostic_evidence;
        ALTER TABLE hub_client.diagnostic_evidence DROP CONSTRAINT diagnostic_evidence_period,
          DROP COLUMN "SourceLabel", DROP COLUMN "AnswerFingerprint", DROP COLUMN "PeriodStart", DROP COLUMN "PeriodEnd";
        """);
}
