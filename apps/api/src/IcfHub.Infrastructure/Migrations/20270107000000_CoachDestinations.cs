using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270107000000_CoachDestinations")]
public sealed class CoachDestinations : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        ALTER TABLE hub_client.coach_applications DROP CONSTRAINT coach_applications_tenant_id_goal_id_fkey;
        ALTER TABLE hub_client.coach_applications RENAME COLUMN goal_id TO resource_id;
        ALTER TABLE hub_client.coach_applications ADD COLUMN resource_kind text NOT NULL DEFAULT 'goal'
          CHECK (resource_kind IN ('goal','diagnostic','plan','task','notification'));
        ALTER TABLE hub_client.notification_action_links ALTER COLUMN action_id DROP NOT NULL;
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("""
        DO $guard$ BEGIN
          IF EXISTS (SELECT 1 FROM hub_client.coach_applications WHERE resource_kind <> 'goal')
            OR EXISTS (SELECT 1 FROM hub_client.notification_action_links WHERE action_id IS NULL) THEN
            RAISE EXCEPTION 'Coach destinations must be reconciled before rollback';
          END IF;
        END $guard$;
        ALTER TABLE hub_client.notification_action_links ALTER COLUMN action_id SET NOT NULL;
        ALTER TABLE hub_client.coach_applications DROP COLUMN resource_kind;
        ALTER TABLE hub_client.coach_applications RENAME COLUMN resource_id TO goal_id;
        ALTER TABLE hub_client.coach_applications ADD FOREIGN KEY (tenant_id, goal_id) REFERENCES hub_client.goals ("TenantId", "Id");
        """);
}
