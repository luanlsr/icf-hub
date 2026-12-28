using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270118000000_EnforceWorkIsolation")]
public sealed class EnforceWorkIsolation : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        DO $p$ DECLARE t text; BEGIN
          FOREACH t IN ARRAY ARRAY['service_offerings','contract_services','client_onboarding_steps','teams','team_members',
            'projects','milestones','work_tasks','work_checklist_items','work_task_comments','work_task_changes',
            'work_task_attachments','work_shares','internal_files','contracts','client_accounts'] LOOP
            EXECUTE format('ALTER TABLE hub_management.%I ENABLE ROW LEVEL SECURITY',t);
            EXECUTE format('ALTER TABLE hub_management.%I FORCE ROW LEVEL SECURITY',t);
          END LOOP;
        END $p$;
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("SELECT 1;");
}
