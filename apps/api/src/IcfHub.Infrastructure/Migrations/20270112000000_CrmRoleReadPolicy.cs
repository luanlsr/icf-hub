using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270112000000_CrmRoleReadPolicy")]
public sealed class CrmRoleReadPolicy : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        DROP POLICY IF EXISTS crm_admin_roles ON hub_management.staff_roles;
        DROP POLICY IF EXISTS crm_staff_roles_read ON hub_management.staff_roles;
        CREATE POLICY crm_staff_roles_read ON hub_management.staff_roles FOR SELECT
          USING (EXISTS (SELECT 1 FROM hub_management.staff_memberships m
            WHERE m."OrganizationId" = staff_roles."OrganizationId" AND m."Status" = 'Active'
              AND m."UserId"::text = current_setting('app.user_id', true)));
        DROP POLICY IF EXISTS crm_file_metadata_read ON hub_management.internal_files;
        DROP POLICY IF EXISTS crm_file_metadata_write ON hub_management.internal_files;
        CREATE POLICY crm_file_metadata_read ON hub_management.internal_files FOR SELECT USING
          ("StorageKey" LIKE 'crm:%' AND hub_management.crm_can("OrganizationId",'crm.read'));
        CREATE POLICY crm_file_metadata_write ON hub_management.internal_files FOR INSERT WITH CHECK
          ("StorageKey" LIKE 'crm:%' AND hub_management.crm_can("OrganizationId",'crm.write')
            AND "UploadedByUserId"::text = current_setting('app.user_id',true));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("""
        -- A política de leitura por associação ativa permanece segura nas versões anteriores.
        SELECT 1;
        """);
}
