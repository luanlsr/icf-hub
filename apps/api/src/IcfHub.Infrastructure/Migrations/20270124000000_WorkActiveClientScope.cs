using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270124000000_WorkActiveClientScope")]
public sealed class WorkActiveClientScope : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        CREATE OR REPLACE FUNCTION hub_management.work_scope(org uuid, account uuid) RETURNS boolean
          LANGUAGE sql STABLE SECURITY DEFINER SET search_path = pg_catalog AS $$
          SELECT hub_management.work_can(org,'work.all') OR EXISTS (
            SELECT 1 FROM hub_management.consultant_assignments a
            JOIN hub_management.client_accounts client ON client."OrganizationId" = a."OrganizationId" AND client."Id" = a."ClientAccountId"
            JOIN hub_management.consultants c ON c."OrganizationId" = a."OrganizationId" AND c."Id" = a."ConsultantId"
            JOIN hub_management.staff_memberships m ON m."OrganizationId" = c."OrganizationId" AND m."UserId" = c."UserId"
            WHERE a."OrganizationId" = org AND a."ClientAccountId" = account AND client."Status" = 'active' AND c."Status" = 'active'
              AND c."UserId"::text = current_setting('app.user_id',true) AND m."Status" = 'Active'
              AND a."StartsAt" <= now() AND (a."EndsAt" IS NULL OR a."EndsAt" > now()))
        $$;
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("SELECT 1;");
}
