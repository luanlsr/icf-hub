using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270110000000_CrmCapabilityGovernance")]
public sealed class CrmCapabilityGovernance : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        CREATE POLICY crm_staff_roles_read ON hub_management.staff_roles FOR SELECT
          USING (EXISTS (SELECT 1 FROM hub_management.staff_memberships m
            WHERE m."OrganizationId" = staff_roles."OrganizationId" AND m."Status" = 'Active'
              AND m."UserId"::text = current_setting('app.user_id', true)));
        CREATE POLICY crm_admin_role_cap_read ON hub_management.staff_role_capabilities FOR SELECT
          USING (hub_management.catalog_admin() AND EXISTS (SELECT 1 FROM hub_management.organizations o
            WHERE o."Id" = staff_role_capabilities."OrganizationId" AND o."Slug" = 'ilimit'));
        DROP POLICY crm_role_capability_grant ON hub_management.staff_role_capabilities;
        DROP POLICY crm_role_capability_revoke ON hub_management.staff_role_capabilities;
        CREATE POLICY crm_role_capability_grant ON hub_management.staff_role_capabilities FOR INSERT
          WITH CHECK (hub_management.catalog_admin() AND EXISTS (SELECT 1 FROM hub_management.organizations o
            WHERE o."Id" = staff_role_capabilities."OrganizationId" AND o."Slug" = 'ilimit'));
        CREATE POLICY crm_role_capability_revoke ON hub_management.staff_role_capabilities FOR DELETE
          USING (hub_management.catalog_admin() AND EXISTS (SELECT 1 FROM hub_management.organizations o
            WHERE o."Id" = staff_role_capabilities."OrganizationId" AND o."Slug" = 'ilimit'));
        CREATE POLICY crm_capability_event ON hub_management.crm_events FOR INSERT WITH CHECK
          (hub_management.catalog_admin() AND kind IN ('capability.granted','capability.revoked')
            AND actor_id::text = current_setting('app.user_id', true)
            AND EXISTS (SELECT 1 FROM hub_management.organizations o WHERE o."Id" = organization_id AND o."Slug" = 'ilimit'));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("""
        DROP POLICY crm_capability_event ON hub_management.crm_events;
        DROP POLICY crm_admin_role_cap_read ON hub_management.staff_role_capabilities;
        DROP POLICY IF EXISTS crm_staff_roles_read ON hub_management.staff_roles;
        DROP POLICY crm_role_capability_grant ON hub_management.staff_role_capabilities;
        DROP POLICY crm_role_capability_revoke ON hub_management.staff_role_capabilities;
        CREATE POLICY crm_role_capability_grant ON hub_management.staff_role_capabilities FOR INSERT
          WITH CHECK (hub_management.catalog_admin());
        CREATE POLICY crm_role_capability_revoke ON hub_management.staff_role_capabilities FOR DELETE
          USING (hub_management.catalog_admin());
        """);
}
