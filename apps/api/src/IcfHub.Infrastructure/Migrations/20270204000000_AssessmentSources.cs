using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270204000000_AssessmentSources")]
public sealed class AssessmentSources : Migration
{
    protected override void Up(MigrationBuilder m)=>m.Sql("""
      ALTER TABLE hub_client.diagnostic_assessments ADD COLUMN question_id uuid REFERENCES hub_catalog.diagnostic_questions("Id");
      ALTER TABLE hub_client.diagnostic_publications ADD COLUMN priority_id uuid REFERENCES hub_client.diagnostic_priorities(id);
      """);
    protected override void Down(MigrationBuilder m)=>m.Sql("""
      ALTER TABLE hub_client.diagnostic_publications DROP COLUMN priority_id;
      ALTER TABLE hub_client.diagnostic_assessments DROP COLUMN question_id;
      """);
}
