using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270103000000_PortfolioConsentRevocation")]
public sealed class PortfolioConsentRevocation : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        ALTER POLICY portfolio_accounts ON hub_management.client_accounts
          USING ("Status" = 'active' AND (hub_management.portfolio_manager("OrganizationId") OR EXISTS (
            SELECT 1 FROM hub_management.consultant_assignments a JOIN hub_management.consultants c
              ON c."OrganizationId" = a."OrganizationId" AND c."Id" = a."ConsultantId"
            WHERE a."OrganizationId" = client_accounts."OrganizationId" AND a."ClientAccountId" = client_accounts."Id"
              AND c."UserId"::text = current_setting('app.user_id', true) AND c."Status" = 'active'
              AND a."StartsAt" <= now() AND (a."EndsAt" IS NULL OR a."EndsAt" > now()))));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("""
        ALTER POLICY portfolio_accounts ON hub_management.client_accounts
          USING (hub_management.portfolio_manager("OrganizationId") OR EXISTS (
            SELECT 1 FROM hub_management.consultant_assignments a JOIN hub_management.consultants c
              ON c."OrganizationId" = a."OrganizationId" AND c."Id" = a."ConsultantId"
            WHERE a."OrganizationId" = client_accounts."OrganizationId" AND a."ClientAccountId" = client_accounts."Id"
              AND c."UserId"::text = current_setting('app.user_id', true) AND c."Status" = 'active'
              AND a."StartsAt" <= now() AND (a."EndsAt" IS NULL OR a."EndsAt" > now())));
        """);
}
