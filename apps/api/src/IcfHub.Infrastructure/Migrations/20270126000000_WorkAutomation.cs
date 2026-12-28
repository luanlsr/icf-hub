using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270126000000_WorkAutomation")]
public sealed class WorkAutomation : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        INSERT INTO hub_catalog.staff_capabilities ("Id","Code","Name","CreatedAt") VALUES
          ('c2000000-0000-0000-0000-000000000005','work.automate','Gerenciar automações internas',now()),
          ('c2000000-0000-0000-0000-000000000006','work.migrate','Gerenciar migração operacional',now());
        CREATE TABLE hub_management.work_blueprints (
          id uuid PRIMARY KEY, organization_id uuid NOT NULL, name text NOT NULL, version integer NOT NULL CHECK(version > 0),
          definition jsonb NOT NULL, actor_id uuid NOT NULL, created_at timestamptz NOT NULL DEFAULT now(),
          UNIQUE(organization_id,name,version), UNIQUE(organization_id,id)
        );
        CREATE TABLE hub_management.work_schedules (
          id uuid PRIMARY KEY, organization_id uuid NOT NULL, blueprint_id uuid NOT NULL, account_id uuid NOT NULL,
          actor_id uuid NOT NULL, timezone text NOT NULL, local_time time NOT NULL, next_date date NOT NULL,
          end_date date, status text NOT NULL CHECK(status IN ('active','paused','finished')),
          created_at timestamptz NOT NULL DEFAULT now(),
          FOREIGN KEY(organization_id,blueprint_id) REFERENCES hub_management.work_blueprints(organization_id,id),
          FOREIGN KEY(organization_id,account_id) REFERENCES hub_management.client_accounts("OrganizationId","Id")
        );
        CREATE TABLE hub_management.work_occurrences (
          id uuid PRIMARY KEY, organization_id uuid NOT NULL, schedule_id uuid NOT NULL REFERENCES hub_management.work_schedules(id),
          local_date date NOT NULL, project_id uuid NOT NULL, created_at timestamptz NOT NULL DEFAULT now(),
          UNIQUE(schedule_id,local_date), FOREIGN KEY(organization_id,project_id) REFERENCES hub_management.projects("OrganizationId","Id")
        );
        CREATE TABLE hub_management.work_rules (
          id uuid PRIMARY KEY, organization_id uuid NOT NULL, name text NOT NULL, version integer NOT NULL,
          trigger_name text NOT NULL CHECK(trigger_name = 'task.completed'),
          condition_priority text, action_title text NOT NULL, status text NOT NULL CHECK(status IN ('draft','active','disabled')),
          actor_id uuid NOT NULL, approved_by uuid, approved_at timestamptz, created_at timestamptz NOT NULL DEFAULT now(),
          UNIQUE(organization_id,name,version)
        );
        CREATE TABLE hub_management.work_rule_runs (
          id uuid PRIMARY KEY, organization_id uuid NOT NULL, rule_id uuid NOT NULL REFERENCES hub_management.work_rules(id),
          task_id uuid NOT NULL, revision integer NOT NULL, output_task_id uuid, actor_id uuid NOT NULL,
          status text NOT NULL CHECK(status IN ('completed','failed')), failure text, created_at timestamptz NOT NULL DEFAULT now(),
          UNIQUE(rule_id,task_id,revision), FOREIGN KEY(organization_id,task_id) REFERENCES hub_management.work_tasks("OrganizationId","Id")
        );
        DO $p$ DECLARE t text; BEGIN
          FOREACH t IN ARRAY ARRAY['work_blueprints','work_schedules','work_occurrences','work_rules','work_rule_runs'] LOOP
            EXECUTE format('ALTER TABLE hub_management.%I ENABLE ROW LEVEL SECURITY',t);
            EXECUTE format('ALTER TABLE hub_management.%I FORCE ROW LEVEL SECURITY',t);
          END LOOP;
        END $p$;
        CREATE POLICY blueprint_read ON hub_management.work_blueprints FOR SELECT USING (hub_management.work_can(organization_id,'work.read'));
        CREATE POLICY blueprint_insert ON hub_management.work_blueprints FOR INSERT WITH CHECK
          (hub_management.work_can(organization_id,'work.automate') AND hub_management.work_can(organization_id,'work.all')
            AND actor_id::text = current_setting('app.user_id',true));
        CREATE POLICY schedule_read ON hub_management.work_schedules FOR SELECT USING
          ((hub_management.work_can(organization_id,'work.read') AND hub_management.work_scope(organization_id,account_id))
            OR current_setting('app.work_worker',true) = 'on');
        CREATE POLICY schedule_insert ON hub_management.work_schedules FOR INSERT WITH CHECK
          (hub_management.work_can(organization_id,'work.automate') AND hub_management.work_can(organization_id,'work.write')
            AND hub_management.work_scope(organization_id,account_id) AND actor_id::text = current_setting('app.user_id',true));
        CREATE POLICY schedule_update ON hub_management.work_schedules FOR UPDATE USING
          (hub_management.work_can(organization_id,'work.automate') AND hub_management.work_scope(organization_id,account_id))
          WITH CHECK (hub_management.work_can(organization_id,'work.automate') AND hub_management.work_scope(organization_id,account_id));
        CREATE POLICY occurrence_read ON hub_management.work_occurrences FOR SELECT USING
          (hub_management.work_can(organization_id,'work.read') AND hub_management.work_project_scope(organization_id,project_id));
        CREATE POLICY occurrence_insert ON hub_management.work_occurrences FOR INSERT WITH CHECK
          (hub_management.work_can(organization_id,'work.automate') AND hub_management.work_can(organization_id,'work.write')
            AND hub_management.work_project_scope(organization_id,project_id));
        CREATE POLICY rule_read ON hub_management.work_rules FOR SELECT USING (hub_management.work_can(organization_id,'work.read'));
        CREATE POLICY rule_insert ON hub_management.work_rules FOR INSERT WITH CHECK
          (hub_management.work_can(organization_id,'work.automate') AND hub_management.work_can(organization_id,'work.all')
            AND actor_id::text = current_setting('app.user_id',true));
        CREATE POLICY rule_update ON hub_management.work_rules FOR UPDATE USING
          (hub_management.work_can(organization_id,'work.automate') AND hub_management.work_can(organization_id,'work.all'))
          WITH CHECK (hub_management.work_can(organization_id,'work.automate') AND approved_by::text = current_setting('app.user_id',true));
        CREATE POLICY run_read ON hub_management.work_rule_runs FOR SELECT USING
          (hub_management.work_can(organization_id,'work.read') AND hub_management.work_task_scope(organization_id,task_id));
        CREATE POLICY run_insert ON hub_management.work_rule_runs FOR INSERT WITH CHECK
          (hub_management.work_can(organization_id,'work.write') AND hub_management.work_task_scope(organization_id,task_id)
            AND actor_id::text = current_setting('app.user_id',true));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("""
        DROP TABLE hub_management.work_rule_runs,hub_management.work_rules,hub_management.work_occurrences,
          hub_management.work_schedules,hub_management.work_blueprints;
        """);
}
