using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IcfHub.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20270123000000_WorkChildScope")]
public sealed class WorkChildScope : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
        CREATE POLICY work_contract_service_scope ON hub_management.contract_services AS RESTRICTIVE FOR ALL
          USING (EXISTS (SELECT 1 FROM hub_management.contracts c WHERE c."OrganizationId" = contract_services."OrganizationId"
            AND c."Id" = contract_services."ContractId" AND hub_management.work_scope(c."OrganizationId",c."ClientAccountId")))
          WITH CHECK (EXISTS (SELECT 1 FROM hub_management.contracts c WHERE c."OrganizationId" = contract_services."OrganizationId"
            AND c."Id" = contract_services."ContractId" AND hub_management.work_scope(c."OrganizationId",c."ClientAccountId")));
        CREATE POLICY work_onboarding_step_scope ON hub_management.client_onboarding_steps AS RESTRICTIVE FOR ALL
          USING (EXISTS (SELECT 1 FROM hub_management.client_onboardings o WHERE o."OrganizationId" = client_onboarding_steps."OrganizationId"
            AND o."Id" = client_onboarding_steps."OnboardingId" AND hub_management.work_scope(o."OrganizationId",o."ClientAccountId")))
          WITH CHECK (EXISTS (SELECT 1 FROM hub_management.client_onboardings o WHERE o."OrganizationId" = client_onboarding_steps."OrganizationId"
            AND o."Id" = client_onboarding_steps."OnboardingId" AND hub_management.work_scope(o."OrganizationId",o."ClientAccountId")));
        CREATE POLICY work_attachment_file_scope ON hub_management.work_task_attachments AS RESTRICTIVE FOR INSERT
          WITH CHECK (hub_management.work_file_scope("OrganizationId","InternalFileId"));
        """);
    protected override void Down(MigrationBuilder m) => m.Sql("""
        DROP POLICY work_contract_service_scope ON hub_management.contract_services;
        DROP POLICY work_onboarding_step_scope ON hub_management.client_onboarding_steps;
        DROP POLICY work_attachment_file_scope ON hub_management.work_task_attachments;
        """);
}
