using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270120000000_WorkTeamMembers")]
public sealed class WorkTeamMembers : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        CREATE POLICY work_member_remove ON hub_management.team_members FOR DELETE
          USING (hub_management.work_can("OrganizationId",'work.write'));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("DROP POLICY work_member_remove ON hub_management.team_members;");
}
