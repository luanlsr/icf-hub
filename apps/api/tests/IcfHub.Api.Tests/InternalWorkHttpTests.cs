using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using IcfHub.Api.Controllers;
using IcfHub.Domain;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Tests;

public sealed partial class IdentityHttpTests
{
    [PostgresFact]
    public async Task Internal_work_scopes_edits_and_explicit_client_sharing()
    {
        using var factory = Factory();
        using var staff = Client(factory);
        using var outsider = Client(factory);
        using var owner = Client(factory);
        using var consultant = Client(factory);
        var staffUser = await SignInWorkspaceAccount(factory, staff);
        await SignInWorkspaceAccount(factory, outsider);
        var consultantUser = await SignInWorkspaceAccount(factory, consultant);
        await SignInWorkspaceAccount(factory, owner);
        var (_, tenantPath) = await BootstrapWorkspace(owner);
        var tenant = Guid.Parse(tenantPath.Split('/').Last());
        Guid orgId;
        await using (var db = DatabaseFixture.Admin())
        {
            var org = await db.ManagementOrganizations.SingleOrDefaultAsync(x => x.Slug == "ilimit");
            if (org is null) { org = new ManagementOrganization { Slug = "ilimit", Name = "iLimit" }; db.Add(org); }
            orgId = org.Id;
            var role = new StaffRole { OrganizationId = orgId, Code = Guid.NewGuid().ToString(), Name = "Operação fictícia" };
            db.Add(role);
            db.Add(new StaffMembership { OrganizationId = orgId, UserId = staffUser.Id, RoleId = role.Id, Status = MembershipStatus.Active });
            var caps = await db.Set<StaffCapability>().Where(x => x.Code.StartsWith("work.")).ToListAsync();
            foreach (var cap in caps) db.Add(new StaffRoleCapability { OrganizationId = orgId, StaffRoleId = role.Id, StaffCapabilityId = cap.Id });
            await db.SaveChangesAsync();
        }
        var path = $"/api/v1/management/organizations/{orgId}/work";
        Assert.Equal(HttpStatusCode.Forbidden, (await outsider.GetAsync(path)).StatusCode);
        using var account = await Post(staff, path + "/accounts", new WorkName("Cliente fictício"));
        account.EnsureSuccessStatusCode();
        var accountId = (await account.Content.ReadFromJsonAsync<CrmId>())!.Id;
        await using (var db = DatabaseFixture.Admin())
            await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE hub_management.client_accounts SET \"TenantId\" = {tenant} WHERE \"Id\" = {accountId}");
        using var service = await Post(staff, path + "/services", new WorkServiceInput("Serviço fictício", "Descrição"));
        service.EnsureSuccessStatusCode();
        var serviceId = (await service.Content.ReadFromJsonAsync<CrmId>())!.Id;
        using var contract = await Post(staff, path + "/contracts", new WorkContractInput(accountId, "TEST-11", null, null, null, [serviceId]));
        contract.EnsureSuccessStatusCode();
        var contractId = (await contract.Content.ReadFromJsonAsync<CrmId>())!.Id;
        using var contractEdit = await Post(staff, path + $"/contracts/{contractId}/edit",
            new WorkContractEdit("TEST-11-EDIT", null, null, null, 1));
        contractEdit.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Conflict, (await Post(staff, path + $"/contracts/{contractId}/edit",
            new WorkContractEdit("TEST-11-STALE", null, null, null, 1))).StatusCode);
        using var team = await Post(staff, path + "/teams", new WorkTeamInput("Equipe fictícia " + Guid.NewGuid(), "Teste", [staffUser.Id]));
        team.EnsureSuccessStatusCode();
        var teamId = (await team.Content.ReadFromJsonAsync<CrmId>())!.Id;
        using var project = await Post(staff, path + "/projects", new WorkProjectInput("Projeto fictício", accountId, contractId, null, staffUser.Id, "active", null, null));
        project.EnsureSuccessStatusCode();
        var projectId = (await project.Content.ReadFromJsonAsync<CrmId>())!.Id;
        Guid assignmentId;
        await using (var db = DatabaseFixture.Admin())
        {
            var role = new StaffRole { OrganizationId = orgId, Code = Guid.NewGuid().ToString(), Name = "Consultor fictício" };
            db.Add(role);
            db.Add(new StaffMembership { OrganizationId = orgId, UserId = consultantUser.Id, RoleId = role.Id, Status = MembershipStatus.Active });
            var read = await db.Set<StaffCapability>().SingleAsync(x => x.Code == "work.read");
            db.Add(new StaffRoleCapability { OrganizationId = orgId, StaffRoleId = role.Id, StaffCapabilityId = read.Id });
            var person = new Consultant { OrganizationId = orgId, UserId = consultantUser.Id, DisplayName = "Consultor fictício", Status = "active" };
            db.Add(person);
            var assignment = new ConsultantAssignment { OrganizationId = orgId, ClientAccountId = accountId,
                ConsultantId = person.Id, AssignedByUserId = staffUser.Id, StartsAt = DateTimeOffset.UtcNow.AddMinutes(-1), Reason = "Teste" };
            db.Add(assignment); assignmentId = assignment.Id;
            await db.SaveChangesAsync();
        }
        var before = await consultant.GetFromJsonAsync<JsonElement>(path);
        Assert.Single(before.GetProperty("projects").EnumerateArray());
        await using (var db = DatabaseFixture.Admin())
            await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE hub_management.client_accounts SET \"Status\" = 'revoked' WHERE \"Id\" = {accountId}");
        var revoked = await consultant.GetFromJsonAsync<JsonElement>(path);
        Assert.Empty(revoked.GetProperty("projects").EnumerateArray());
        await using (var db = DatabaseFixture.Admin())
            await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE hub_management.client_accounts SET \"Status\" = 'active' WHERE \"Id\" = {accountId}");
        await using (var db = DatabaseFixture.Admin())
            await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE hub_management.consultant_assignments SET \"EndsAt\" = now() WHERE \"Id\" = {assignmentId}");
        var after = await consultant.GetFromJsonAsync<JsonElement>(path);
        Assert.Empty(after.GetProperty("projects").EnumerateArray());
        Assert.Empty(after.GetProperty("accounts").EnumerateArray());
        using var projectEdit = await Post(staff, path + $"/projects/{projectId}/edit", new WorkProjectEdit("Projeto editado", staffUser.Id, "active", null, 1));
        projectEdit.EnsureSuccessStatusCode();
        using var milestone = await Post(staff, path + "/milestones", new WorkMilestoneInput(projectId, "Marco", null));
        milestone.EnsureSuccessStatusCode();
        var milestoneId = (await milestone.Content.ReadFromJsonAsync<CrmId>())!.Id;
        using var completeMilestone = await Post(staff, path + $"/milestones/{milestoneId}/complete", new WorkToggle(true));
        completeMilestone.EnsureSuccessStatusCode();
        using var task = await Post(staff, path + "/tasks", new WorkTaskInput(projectId, null, milestoneId, "Entrega", null, "todo", null, staffUser.Id, null));
        task.EnsureSuccessStatusCode();
        var taskId = (await task.Content.ReadFromJsonAsync<CrmId>())!.Id;
        var automationPath = $"/api/v1/management/organizations/{orgId}/work-automation";
        var importPath = $"/api/v1/management/organizations/{orgId}/work-imports";
        Assert.Equal(HttpStatusCode.Forbidden, (await outsider.GetAsync(automationPath)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await Post(outsider, importPath + "/preview",
            new { source = "clickup", entityType = "task", mapping = new { }, csv = "" })).StatusCode);
        using var blueprint = await Post(staff, automationPath + "/blueprints", new {
            name = "Modelo " + Guid.NewGuid(), definition = new { title = "Projeto modelo", tasks = new[] { new { title = "Etapa", priority = "normal" } } }
        });
        blueprint.EnsureSuccessStatusCode();
        var blueprintId = (await blueprint.Content.ReadFromJsonAsync<CrmId>())!.Id;
        using var instance = await Post(staff, automationPath + "/instantiate", new { blueprintId, accountId, confirmed = true });
        instance.EnsureSuccessStatusCode();
        using var schedule = await Post(staff, automationPath + "/schedules", new {
            blueprintId, accountId, timezone = "America/Sao_Paulo", localTime = "09:00:00", startDate = "2099-01-01", endDate = "2099-01-03"
        });
        schedule.EnsureSuccessStatusCode();
        var scheduleId = (await schedule.Content.ReadFromJsonAsync<CrmId>())!.Id;
        (await Post(staff, automationPath + $"/schedules/{scheduleId}/status", new { status = "paused" })).EnsureSuccessStatusCode();
        using var rule = await Post(staff, automationPath + "/rules", new { name = "Regra " + Guid.NewGuid(), title = "Revisar entrega", priority = (string?)null });
        rule.EnsureSuccessStatusCode();
        var ruleId = (await rule.Content.ReadFromJsonAsync<CrmId>())!.Id;
        (await Post(staff, automationPath + $"/rules/{ruleId}/status", new { status = "active", confirmed = true })).EnsureSuccessStatusCode();
        using var preview = await Post(staff, importPath + "/preview", new {
            source = "clickup", entityType = "task", mapping = new Dictionary<string,string> {
                ["externalId"] = "id", ["title"] = "nome", ["projectId"] = "projeto"
            }, csv = $"id,nome,projeto\n{Guid.NewGuid()},Importada,{projectId}\n"
        });
        preview.EnsureSuccessStatusCode();
        var batchId = (await preview.Content.ReadFromJsonAsync<CrmId>())!.Id;
        (await Post(staff, importPath + $"/{batchId}/apply", new { confirmed = true })).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Conflict, (await Post(staff, importPath + $"/{batchId}/apply", new { confirmed = true })).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await Post(staff, importPath + $"/{batchId}/transition",
            new { sourceOfTruth = "hub", acceptance = "Teste", confirmed = true })).StatusCode);
        (await Post(staff, importPath + $"/{batchId}/transition",
            new { sourceOfTruth = "source", acceptance = "Aceite fictício de teste", confirmed = true })).EnsureSuccessStatusCode();
        (await Post(staff, importPath + $"/{batchId}/reverse", new { confirmed = true })).EnsureSuccessStatusCode();
        var edit = new WorkTaskEdit("Entrega atualizada", null, "done", null, staffUser.Id, null, 1);
        using var saved = await Post(staff, path + $"/tasks/{taskId}/edit", edit);
        saved.EnsureSuccessStatusCode();
        var runs = await staff.GetFromJsonAsync<JsonElement>(automationPath);
        Assert.Contains(runs.GetProperty("runs").EnumerateArray(), r => r.GetProperty("taskId").GetGuid() == taskId);
        Assert.Equal(HttpStatusCode.Conflict, (await Post(staff, path + $"/tasks/{taskId}/edit", edit)).StatusCode);
        using var check = await Post(staff, path + $"/tasks/{taskId}/checks", new WorkName("Revisar"));
        check.EnsureSuccessStatusCode();
        var checkId = (await check.Content.ReadFromJsonAsync<CrmId>())!.Id;
        using var toggle = await Post(staff, path + $"/tasks/{taskId}/checks/{checkId}/toggle", new WorkToggle(true));
        toggle.EnsureSuccessStatusCode();
        using var comment = await Post(staff, path + $"/tasks/{taskId}/comments", new WorkName("Nota interna"));
        comment.EnsureSuccessStatusCode();
        using var file = await Post(staff, path + "/files", new CrmFileInput("evidencia.pdf",
            Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes("%PDF-1.4\n%%EOF"))));
        file.EnsureSuccessStatusCode();
        var fileId = (await file.Content.ReadFromJsonAsync<CrmId>())!.Id;
        using var attachment = await Post(staff, path + $"/tasks/{taskId}/attachments", new WorkAttachmentInput(fileId, "Evidência"));
        attachment.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Forbidden, (await outsider.GetAsync(path + "/files/" + fileId)).StatusCode);
        using var removeMember = await Post(staff, path + $"/teams/{teamId}/members", new WorkMemberInput(staffUser.Id, false));
        removeMember.EnsureSuccessStatusCode();
        var sharedPath = tenantPath + "/shared-work";
        Assert.Empty((await owner.GetFromJsonAsync<List<SharedWorkRow>>(sharedPath))!);
        Assert.Equal(HttpStatusCode.BadRequest, (await Post(staff, path + $"/tasks/{taskId}/share", new WorkShareInput(tenant, "Entrega pública", false))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Post(staff, path + $"/tasks/{taskId}/share", new WorkShareInput(Guid.NewGuid(), "Entrega pública", true))).StatusCode);
        using var share = await Post(staff, path + $"/tasks/{taskId}/share", new WorkShareInput(tenant, "Entrega pública", true));
        share.EnsureSuccessStatusCode();
        var shareId = (await share.Content.ReadFromJsonAsync<CrmId>())!.Id;
        Assert.Equal("Entrega pública", Assert.Single((await owner.GetFromJsonAsync<List<SharedWorkRow>>(sharedPath))!).Content);
        using var revoke = await Post(staff, path + $"/shares/{shareId}/revoke", new { });
        revoke.EnsureSuccessStatusCode();
        Assert.Empty((await owner.GetFromJsonAsync<List<SharedWorkRow>>(sharedPath))!);
    }
    private sealed record SharedWorkRow(Guid Id, string Content);
}
