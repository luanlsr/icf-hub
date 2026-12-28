using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270114000000_ConsentCommercialLink")]
public sealed class ConsentCommercialLink : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        CREATE TABLE hub_management.crm_link_intents (
          id uuid PRIMARY KEY, organization_id uuid NOT NULL, account_id uuid NOT NULL, token_hash text NOT NULL UNIQUE,
          issued_by uuid NOT NULL, expires_at timestamptz NOT NULL, consumed_at timestamptz, tenant_id uuid,
          created_at timestamptz NOT NULL DEFAULT now(),
          FOREIGN KEY (organization_id,account_id) REFERENCES hub_management.client_accounts ("OrganizationId","Id")
        );
        ALTER TABLE hub_management.crm_link_intents ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_management.crm_link_intents FORCE ROW LEVEL SECURITY;
        CREATE POLICY crm_link_read ON hub_management.crm_link_intents FOR SELECT USING
          (hub_management.crm_can(organization_id,'crm.convert') OR
            (token_hash = current_setting('app.crm_link_hash',true) AND EXISTS (
              SELECT 1 FROM public.memberships m WHERE m."TenantId"::text = current_setting('app.tenant_id',true)
                AND m."UserId"::text = current_setting('app.user_id',true) AND m."Status" = 'Active'
                AND m."Role" IN ('Owner','Administrator'))));
        CREATE POLICY crm_link_insert ON hub_management.crm_link_intents FOR INSERT WITH CHECK
          (hub_management.crm_can(organization_id,'crm.convert') AND issued_by::text = current_setting('app.user_id',true));
        CREATE POLICY crm_link_consume ON hub_management.crm_link_intents FOR UPDATE
          USING (token_hash = current_setting('app.crm_link_hash',true) AND consumed_at IS NULL AND expires_at > now())
          WITH CHECK (token_hash = current_setting('app.crm_link_hash',true) AND tenant_id::text = current_setting('app.tenant_id',true)
            AND consumed_at IS NOT NULL);
        CREATE POLICY crm_link_account_read ON hub_management.client_accounts FOR SELECT USING
          (EXISTS (SELECT 1 FROM hub_management.crm_link_intents i WHERE i.organization_id = client_accounts."OrganizationId"
            AND i.account_id = client_accounts."Id" AND i.token_hash = current_setting('app.crm_link_hash',true)));
        CREATE POLICY crm_link_account_update ON hub_management.client_accounts FOR UPDATE USING
          ("TenantId" IS NULL AND EXISTS (SELECT 1 FROM hub_management.crm_link_intents i
            WHERE i.organization_id = client_accounts."OrganizationId" AND i.account_id = client_accounts."Id"
              AND i.token_hash = current_setting('app.crm_link_hash',true) AND i.consumed_at IS NULL AND i.expires_at > now()))
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id',true) AND "Status" = 'active'
            AND EXISTS (SELECT 1 FROM hub_management.crm_link_intents i WHERE i.organization_id = client_accounts."OrganizationId"
              AND i.account_id = client_accounts."Id" AND i.token_hash = current_setting('app.crm_link_hash',true)
              AND i.consumed_at IS NULL AND i.expires_at > now()));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("""
        DROP POLICY crm_link_account_update ON hub_management.client_accounts;
        DROP POLICY crm_link_account_read ON hub_management.client_accounts;
        DROP TABLE hub_management.crm_link_intents;
        """);
}
