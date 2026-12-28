using System.Net;
using System.Net.Http.Json;
using IcfHub.Api.Controllers;
using IcfHub.Domain;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Tests;

public sealed partial class IdentityHttpTests
{
    [PostgresFact]
    public async Task Commercial_crm_requires_explicit_capabilities_and_converts_once()
    {
        using var factory = Factory();
        using var staff = Client(factory);
        using var client = Client(factory);
        using var governor = Client(factory);
        var user = await SignInWorkspaceAccount(factory, staff);
        var adminUser = await SignInWorkspaceAccount(factory, governor);
        await SignInWorkspaceAccount(factory, client);
        await using (var db = DatabaseFixture.Admin())
        {
            var org = await db.ManagementOrganizations.SingleOrDefaultAsync(x => x.Slug == "ilimit");
            if (org is null) { org = new ManagementOrganization { Slug = "ilimit", Name = "iLimit" }; db.Add(org); }
            var role = new StaffRole { OrganizationId = org.Id, Code = Guid.NewGuid().ToString(), Name = "Comercial fictício" };
            db.Add(role);
            db.Add(new StaffMembership { OrganizationId = org.Id, UserId = user.Id, RoleId = role.Id, Status = MembershipStatus.Active });
            var adminRole = await db.StaffRoles.SingleOrDefaultAsync(x => x.OrganizationId == org.Id && x.Code == "Administrator");
            if (adminRole is null) { adminRole = new StaffRole { OrganizationId = org.Id, Code = "Administrator", Name = "Administração" }; db.Add(adminRole); }
            db.Add(new StaffMembership { OrganizationId = org.Id, UserId = adminUser.Id, RoleId = adminRole.Id, Status = MembershipStatus.Active });
            await db.SaveChangesAsync();
        }
        Guid orgId;
        await using (var db = DatabaseFixture.Admin())
            orgId = await db.ManagementOrganizations.Where(x => x.Slug == "ilimit").Select(x => x.Id).SingleAsync();
        var path = $"/api/v1/management/organizations/{orgId}/crm";
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(path + "/leads")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await staff.GetAsync(path + "/leads")).StatusCode);
        await using (var db = DatabaseFixture.Admin())
        {
            var roleId = await db.StaffMemberships.Where(x => x.OrganizationId == orgId && x.UserId == user.Id).Select(x => x.RoleId).SingleAsync();
            var caps = await db.Set<StaffCapability>().Where(x => x.Code.StartsWith("crm.")).ToListAsync();
            foreach (var cap in caps)
            {
                using var grant = await Post(governor, path + "/capabilities", new CapabilityInput(roleId, cap.Id, true));
                grant.EnsureSuccessStatusCode();
            }
        }
        using var lead = await Post(staff, path + "/leads", new LeadInput("Empresa fictícia", "Teste", null, "Contato fictício", "teste@example.com"));
        lead.EnsureSuccessStatusCode();
        var leadId = (await lead.Content.ReadFromJsonAsync<CrmId>())!.Id;
        using var pipeline = await Post(staff, path + "/pipelines", new PipelineInput("Funil fictício",
            [new StageInput("Aberto", "open"), new StageInput("Em negociação", "open"), new StageInput("Ganho", "won")]));
        pipeline.EnsureSuccessStatusCode();
        var pipelineId = (await pipeline.Content.ReadFromJsonAsync<CrmId>())!.Id;
        await using var admin = DatabaseFixture.Admin();
        var stages = await admin.Set<PipelineStage>().Where(x => x.OrganizationId == orgId && x.PipelineId == pipelineId).OrderBy(x => x.Position).ToListAsync();
        using var opportunity = await Post(staff, path + "/opportunities", new OpportunityInput("Negócio fictício", leadId, pipelineId, stages[0].Id, 100, "BRL", new DateOnly(2027, 3, 1)));
        opportunity.EnsureSuccessStatusCode();
        var opportunityId = (await opportunity.Content.ReadFromJsonAsync<CrmId>())!.Id;
        using var file = await Post(staff, path + "/files", new CrmFileInput("proposta.pdf", Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes("%PDF-1.4\n%%EOF"))));
        file.EnsureSuccessStatusCode();
        var fileId = (await file.Content.ReadFromJsonAsync<CrmId>())!.Id;
        using var downloaded = await staff.GetAsync(path + "/files/" + fileId);
        downloaded.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(path + "/files/" + fileId)).StatusCode);
        using var proposal = await Post(staff, path + $"/opportunities/{opportunityId}/proposals", new ProposalInput(null, "Proposta", 100, "BRL", "Termos fictícios", fileId));
        proposal.EnsureSuccessStatusCode();
        using var activity = await Post(staff, path + "/activities", new ActivityInput(null, opportunityId, "contato", "Retorno", null, DateTimeOffset.UtcNow.AddDays(1)));
        activity.EnsureSuccessStatusCode();
        using var retired = await Post(staff, path + $"/pipelines/{pipelineId}/stages/{stages[0].Id}/retire", new RetireStage(stages[1].Id, true, "Mapeamento fictício"));
        retired.EnsureSuccessStatusCode();
        using var move = await Post(staff, path + $"/opportunities/{opportunityId}/stage", new StageMove(stages[2].Id, stages[1].Id, null));
        move.EnsureSuccessStatusCode();
        using var conversion = await Post(staff, path + $"/opportunities/{opportunityId}/convert", new ConversionInput("TEST-1", true));
        conversion.EnsureSuccessStatusCode();
        var first = await conversion.Content.ReadFromJsonAsync<ConversionView>();
        using var retry = await Post(staff, path + $"/opportunities/{opportunityId}/convert", new ConversionInput("TEST-1", true));
        retry.EnsureSuccessStatusCode();
        Assert.Equal(first!.Id, (await retry.Content.ReadFromJsonAsync<ConversionView>())!.Id);
        var (tenant, tenantPath) = await BootstrapWorkspace(client);
        using var invitation = await Post(staff, path + $"/opportunities/{opportunityId}/link-invitation",
            new LinkInvitationInput(DateTimeOffset.UtcNow.AddHours(1), tenant.Id));
        invitation.EnsureSuccessStatusCode();
        var link = (await invitation.Content.ReadFromJsonAsync<CrmLink>())!;
        using var declined = await Post(client, tenantPath + "/ilimit-link/confirm", new CommercialLinkConfirmation(link.Token, false));
        Assert.Equal(HttpStatusCode.BadRequest, declined.StatusCode);
        using var consent = await Post(client, tenantPath + "/ilimit-link/confirm", new CommercialLinkConfirmation(link.Token, true));
        consent.EnsureSuccessStatusCode();
        using var consentRetry = await Post(client, tenantPath + "/ilimit-link/confirm", new CommercialLinkConfirmation(link.Token, true));
        consentRetry.EnsureSuccessStatusCode();
        Assert.True(await admin.Set<ClientAccount>().AnyAsync(x => x.OrganizationId == orgId && x.TenantId == tenant.Id));
        var report = (await staff.GetFromJsonAsync<CrmReport>(path + "/report?start=2000-01-01T00:00:00Z&end=2100-01-01T00:00:00Z"))!;
        Assert.True(report.LeadToSale!.Converted >= 1);
        Assert.True(report.Won >= 1);
        Assert.NotEmpty((await staff.GetFromJsonAsync<List<CrmEventView>>(path + "/events"))!);
    }
    private sealed record CrmId(Guid Id);
    private sealed record ConversionView(Guid Id);
    private sealed record CrmLink(string Token);
    private sealed record CrmReport(int Won, CrmRate? LeadToSale);
    private sealed record CrmRate(int Converted, int Total, decimal? Rate);
}
