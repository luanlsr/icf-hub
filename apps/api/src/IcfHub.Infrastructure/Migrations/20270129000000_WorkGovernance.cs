using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270129000000_WorkGovernance")]
public sealed class WorkGovernance : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        ALTER TABLE hub_management.work_transition ADD COLUMN tested_batches jsonb NOT NULL DEFAULT '[]'::jsonb;
        CREATE FUNCTION hub_management.work_rule_authorized(org uuid, actor uuid) RETURNS boolean
          LANGUAGE sql STABLE SECURITY DEFINER SET search_path = pg_catalog AS $$
          SELECT EXISTS (
            SELECT 1 FROM hub_management.staff_memberships m
            JOIN hub_management.organizations o ON o."Id"=m."OrganizationId"
            JOIN hub_management.staff_role_capabilities r ON r."OrganizationId"=m."OrganizationId" AND r."StaffRoleId"=m."RoleId"
            JOIN hub_catalog.staff_capabilities c ON c."Id"=r."StaffCapabilityId"
            WHERE m."OrganizationId"=org AND m."UserId"=actor AND m."Status"='Active' AND o."Slug"='ilimit'
              AND c."Code" IN ('work.automate','work.all','work.write')
            GROUP BY m."UserId" HAVING count(DISTINCT c."Code")=3)
        $$;
        REVOKE ALL ON FUNCTION hub_management.work_rule_authorized(uuid,uuid) FROM PUBLIC;
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("""
        DROP FUNCTION hub_management.work_rule_authorized(uuid,uuid);
        ALTER TABLE hub_management.work_transition DROP COLUMN tested_batches;
        """);
}
