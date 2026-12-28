using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261224220000_DiagnosticEvidenceRevisions")]
public sealed class DiagnosticEvidenceRevisions : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        ALTER TABLE hub_client.diagnostic_evidence ADD COLUMN "PreviousEvidenceId" uuid,
          ADD CONSTRAINT diagnostic_evidence_previous_fk FOREIGN KEY ("TenantId", "PreviousEvidenceId")
          REFERENCES hub_client.diagnostic_evidence ("TenantId", "Id");
        CREATE UNIQUE INDEX diagnostic_evidence_one_revision ON hub_client.diagnostic_evidence ("TenantId", "PreviousEvidenceId")
          WHERE "PreviousEvidenceId" IS NOT NULL;
        """);

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DROP INDEX hub_client.diagnostic_evidence_one_revision;
        ALTER TABLE hub_client.diagnostic_evidence DROP CONSTRAINT diagnostic_evidence_previous_fk, DROP COLUMN "PreviousEvidenceId";
        """);
}
