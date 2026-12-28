using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270116000000_BindCommercialInviteTenant")]
public sealed class BindCommercialInviteTenant : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        ALTER TABLE hub_management.crm_link_intents ADD COLUMN intended_tenant_id uuid;
        DROP POLICY crm_link_read ON hub_management.crm_link_intents;
        CREATE POLICY crm_link_read ON hub_management.crm_link_intents FOR SELECT USING
          (hub_management.crm_can(organization_id,'crm.convert') OR
            (token_hash = current_setting('app.crm_link_hash',true)
              AND intended_tenant_id::text = current_setting('app.tenant_id',true) AND EXISTS (
              SELECT 1 FROM public.memberships m WHERE m."TenantId"::text = current_setting('app.tenant_id',true)
                AND m."UserId"::text = current_setting('app.user_id',true) AND m."Status" = 'Active'
                AND m."Role" IN ('Owner','Administrator'))));
        DROP POLICY crm_link_insert ON hub_management.crm_link_intents;
        CREATE POLICY crm_link_insert ON hub_management.crm_link_intents FOR INSERT WITH CHECK
          (hub_management.crm_can(organization_id,'crm.convert') AND issued_by::text = current_setting('app.user_id',true)
            AND intended_tenant_id IS NOT NULL);
        DROP POLICY crm_link_consume ON hub_management.crm_link_intents;
        CREATE POLICY crm_link_consume ON hub_management.crm_link_intents FOR UPDATE
          USING (token_hash = current_setting('app.crm_link_hash',true) AND consumed_at IS NULL
            AND intended_tenant_id::text = current_setting('app.tenant_id',true) AND expires_at > now())
          WITH CHECK (token_hash = current_setting('app.crm_link_hash',true) AND tenant_id::text = current_setting('app.tenant_id',true)
            AND intended_tenant_id = tenant_id AND consumed_at IS NOT NULL);
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("""
        -- Convites vinculados permanecem restritos ao tenant destinatário.
        SELECT 1;
        """);
}
