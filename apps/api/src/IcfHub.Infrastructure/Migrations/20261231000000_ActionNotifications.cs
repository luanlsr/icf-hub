using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261231000000_ActionNotifications")]
public sealed class ActionNotifications : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        ALTER TABLE hub_client.notifications ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.notifications FORCE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.notification_deliveries ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.notification_deliveries FORCE ROW LEVEL SECURITY;
        CREATE POLICY notification_tenant ON hub_client.notifications
          USING ("TenantId"::text = current_setting('app.tenant_id', true))
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));
        CREATE POLICY delivery_tenant ON hub_client.notification_deliveries
          USING ("TenantId"::text = current_setting('app.tenant_id', true))
          WITH CHECK ("TenantId"::text = current_setting('app.tenant_id', true));
        CREATE TABLE hub_client.notification_action_links (
          tenant_id uuid NOT NULL, notification_id uuid NOT NULL, diagnostic_id uuid NOT NULL, action_id uuid NOT NULL,
          PRIMARY KEY (tenant_id, notification_id),
          FOREIGN KEY (tenant_id, notification_id) REFERENCES hub_client.notifications ("TenantId", "Id"),
          FOREIGN KEY (tenant_id, diagnostic_id) REFERENCES hub_client.diagnostics ("TenantId", "Id"),
          FOREIGN KEY (tenant_id, action_id) REFERENCES hub_client.action_items ("TenantId", "Id")
        );
        ALTER TABLE hub_client.notification_action_links ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_client.notification_action_links FORCE ROW LEVEL SECURITY;
        CREATE POLICY notification_link_tenant ON hub_client.notification_action_links
          USING (tenant_id::text = current_setting('app.tenant_id', true))
          WITH CHECK (tenant_id::text = current_setting('app.tenant_id', true));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("""
        DROP TABLE hub_client.notification_action_links;
        DROP POLICY delivery_tenant ON hub_client.notification_deliveries;
        DROP POLICY notification_tenant ON hub_client.notifications;
        """);
}
