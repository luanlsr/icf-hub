using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270121000000_WorkShareScope")]
public sealed class WorkShareScope : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        DROP POLICY work_share_insert ON hub_management.work_shares;
        CREATE POLICY work_share_insert ON hub_management.work_shares FOR INSERT WITH CHECK
          (hub_management.work_can("OrganizationId",'work.share') AND "SharedByUserId"::text = current_setting('app.user_id',true)
            AND hub_management.work_linked("OrganizationId","TenantId") AND EXISTS (
              SELECT 1 FROM hub_management.work_tasks t
              JOIN hub_management.projects p ON p."OrganizationId" = t."OrganizationId" AND p."Id" = t."ProjectId"
              JOIN hub_management.client_accounts a ON a."OrganizationId" = p."OrganizationId" AND a."Id" = p."ClientAccountId"
              WHERE t."OrganizationId" = work_shares."OrganizationId" AND t."Id" = work_shares."WorkTaskId"
                AND a."TenantId" = work_shares."TenantId" AND a."Status" = 'active'));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("SELECT 1;");
}
