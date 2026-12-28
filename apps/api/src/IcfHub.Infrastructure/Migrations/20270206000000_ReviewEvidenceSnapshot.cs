using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270206000000_ReviewEvidenceSnapshot")]
public sealed class ReviewEvidenceSnapshot : Migration
{
    protected override void Up(MigrationBuilder m)=>m.Sql("""
      ALTER TABLE hub_client.diagnostic_review_versions ADD COLUMN assessment_ids uuid[];
      ALTER TABLE hub_client.diagnostic_review_versions ADD COLUMN priority_id uuid REFERENCES hub_client.diagnostic_priorities(id);
      ALTER TABLE hub_management.connection_decisions ADD COLUMN sales_decision_id uuid REFERENCES hub_management.connection_decisions(id);
      """);
    protected override void Down(MigrationBuilder m)=>m.Sql("""
      ALTER TABLE hub_client.diagnostic_review_versions DROP COLUMN priority_id, DROP COLUMN assessment_ids;
      ALTER TABLE hub_management.connection_decisions DROP COLUMN sales_decision_id;
      """);
}
