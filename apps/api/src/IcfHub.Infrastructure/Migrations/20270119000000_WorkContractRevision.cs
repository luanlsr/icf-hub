using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270119000000_WorkContractRevision")]
public sealed class WorkContractRevision : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        ALTER TABLE hub_management.contracts ADD COLUMN "Revision" integer NOT NULL DEFAULT 1;
        CREATE POLICY work_account_edit ON hub_management.client_accounts FOR UPDATE
          USING ("TenantId" IS NULL AND hub_management.work_can("OrganizationId",'work.write'))
          WITH CHECK ("TenantId" IS NULL AND hub_management.work_can("OrganizationId",'work.write'));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("SELECT 1;");
}
