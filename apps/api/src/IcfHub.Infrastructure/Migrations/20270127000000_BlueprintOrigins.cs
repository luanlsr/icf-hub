using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270127000000_BlueprintOrigins")]
public sealed class BlueprintOrigins : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        CREATE TABLE hub_management.work_blueprint_instances (
          organization_id uuid NOT NULL, project_id uuid NOT NULL, blueprint_id uuid NOT NULL, actor_id uuid NOT NULL,
          created_at timestamptz NOT NULL DEFAULT now(), PRIMARY KEY(organization_id,project_id),
          FOREIGN KEY(organization_id,project_id) REFERENCES hub_management.projects("OrganizationId","Id"),
          FOREIGN KEY(organization_id,blueprint_id) REFERENCES hub_management.work_blueprints(organization_id,id)
        );
        ALTER TABLE hub_management.work_blueprint_instances ENABLE ROW LEVEL SECURITY;
        ALTER TABLE hub_management.work_blueprint_instances FORCE ROW LEVEL SECURITY;
        CREATE POLICY blueprint_instance_read ON hub_management.work_blueprint_instances FOR SELECT USING
          (hub_management.work_can(organization_id,'work.read') AND hub_management.work_project_scope(organization_id,project_id));
        CREATE POLICY blueprint_instance_insert ON hub_management.work_blueprint_instances FOR INSERT WITH CHECK
          (hub_management.work_can(organization_id,'work.write') AND hub_management.work_project_scope(organization_id,project_id)
            AND actor_id::text = current_setting('app.user_id',true));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("DROP TABLE hub_management.work_blueprint_instances;");
}
