using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IcfHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class WorkspaceSetup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmployeeCount",
                table: "tenants",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Objective",
                table: "tenants",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OnboardingStep",
                table: "tenants",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProductCount",
                table: "tenants",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SetupRevision",
                table: "tenants",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(TenantSecuritySql.LoadWorkspaceSetup());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP POLICY tenant_manager_member_profiles ON public.users;
                DROP POLICY own_workspace_tenants ON public.tenants;
                DROP POLICY own_workspace_discovery ON public.memberships;
                """);

            migrationBuilder.DropColumn(
                name: "EmployeeCount",
                table: "tenants");

            migrationBuilder.DropColumn(
                name: "Objective",
                table: "tenants");

            migrationBuilder.DropColumn(
                name: "OnboardingStep",
                table: "tenants");

            migrationBuilder.DropColumn(
                name: "ProductCount",
                table: "tenants");

            migrationBuilder.DropColumn(
                name: "SetupRevision",
                table: "tenants");
        }
    }
}
