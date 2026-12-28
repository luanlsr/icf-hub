using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270102000000_PortfolioConnectionStatus")]
public sealed class PortfolioConnectionStatus : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        ALTER POLICY portfolio_owner_account ON hub_management.client_accounts
          USING ("TenantId"::text = current_setting('app.tenant_id', true) AND EXISTS (
            SELECT 1 FROM public.memberships m WHERE m."TenantId" = client_accounts."TenantId"
              AND m."UserId"::text = current_setting('app.user_id', true) AND m."Status" = 'Active'
              AND m."Role" IN ('Owner','Administrator')) AND EXISTS (
            SELECT 1 FROM hub_management.organizations o WHERE o."Id" = client_accounts."OrganizationId" AND o."Slug" = 'ilimit'));
        CREATE POLICY portfolio_connection_status ON hub_client.integration_connections FOR SELECT
          USING ("TenantId"::text = current_setting('app.tenant_id', true));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("""
        DROP POLICY portfolio_connection_status ON hub_client.integration_connections;
        ALTER POLICY portfolio_owner_account ON hub_management.client_accounts
          USING ("TenantId"::text = current_setting('app.tenant_id', true) AND EXISTS (
            SELECT 1 FROM public.memberships m WHERE m."TenantId" = client_accounts."TenantId"
              AND m."UserId"::text = current_setting('app.user_id', true) AND m."Status" = 'Active'
              AND m."Role" IN ('Owner','Administrator')));
        """);
}
