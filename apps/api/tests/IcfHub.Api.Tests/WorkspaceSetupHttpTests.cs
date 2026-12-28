using System.Net;
using System.Net.Http.Json;
using IcfHub.Api.Controllers;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Tests;

public sealed partial class IdentityHttpTests
{
    [PostgresFact]
    public async Task Company_setup_resumes_and_only_the_owner_can_discover_and_configure_the_workspace()
    {
        using var factory = Factory();
        using var owner = Client(factory);
        using var outsider = Client(factory);
        using var anonymous = Client(factory);
        using var anonymousList = await anonymous.GetAsync("/api/v1/tenants");
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
        var ownerIdentity = await SignInWorkspaceAccount(factory, owner);
        await SignInWorkspaceAccount(factory, outsider);

        var (tenant, companyPath) = await BootstrapWorkspace(owner);
        using var repeatedCreate = await Post(owner, "/api/v1/tenants", new { Name = tenant.Name, Sector = tenant.Sector });
        Assert.Equal(HttpStatusCode.OK, repeatedCreate.StatusCode);
        Assert.Equal(tenant.Id, (await repeatedCreate.Content.ReadFromJsonAsync<CreateTenantResponse>())!.Id);
        Assert.Equal(tenant.Id, Assert.Single((await owner.GetFromJsonAsync<List<TenantSummary>>("/api/v1/tenants"))!).Id);
        Assert.Empty((await outsider.GetFromJsonAsync<List<TenantSummary>>("/api/v1/tenants"))!);

        var empty = await owner.GetFromJsonAsync<TenantSetupResponse>(companyPath + "/setup");
        Assert.Equal(0, empty!.Step);
        using var denied = await outsider.GetAsync(companyPath + "/setup");
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        using var premature = await Post(owner, companyPath + "/onboarding/advance", new { Revision = empty.Revision });
        Assert.Equal(HttpStatusCode.Conflict, premature.StatusCode);

        var input = new TenantSetupRequest("Empresa de teste revisada", "Serviços", null, 4, null, empty.Revision);
        using var configured = await ChangeWorkspace(owner, HttpMethod.Put, companyPath + "/setup", input);
        configured.EnsureSuccessStatusCode();
        var profile = (await configured.Content.ReadFromJsonAsync<TenantSetupResponse>())!;
        Assert.Equal(1, profile.Step);
        Assert.Equal(4, profile.EmployeeCount);
        Assert.Null(profile.ProductCount);
        using var stale = await ChangeWorkspace(owner, HttpMethod.Put, companyPath + "/setup", input);
        Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);

        const string branchName = "Filial fictícia de teste";
        using var branchCreate = await Post(owner, companyPath + "/units", new { Name = branchName });
        Assert.Equal(HttpStatusCode.Created, branchCreate.StatusCode);
        var unit = (await branchCreate.Content.ReadFromJsonAsync<UnitResponse>())!;
        using var duplicate = await Post(owner, companyPath + "/units", new { Name = branchName });
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        using var update = await ChangeWorkspace(owner, HttpMethod.Put, companyPath + "/units/" + unit.Id,
            new UnitSetupRequest(branchName, "Cidade fictícia", null));
        update.EnsureSuccessStatusCode();
        using var foreignUnit = await ChangeWorkspace(owner, HttpMethod.Put, companyPath + "/units/" + DatabaseFixture.UnitB,
            new UnitSetupRequest(branchName, null, null));
        Assert.Equal(HttpStatusCode.NotFound, foreignUnit.StatusCode);

        using var reviewed = await Post(owner, companyPath + "/onboarding/advance", new { profile.Revision });
        reviewed.EnsureSuccessStatusCode();
        var resumed = (await owner.GetFromJsonAsync<TenantSetupResponse>(companyPath + "/setup"))!;
        Assert.Equal(2, resumed.Step);
        Assert.Equal(input.Name, resumed.Name);
        using var completed = await Post(owner, companyPath + "/onboarding/advance", new { resumed.Revision });
        completed.EnsureSuccessStatusCode();
        Assert.Equal(3, (await completed.Content.ReadFromJsonAsync<TenantSetupResponse>())!.Step);
        Assert.Equal("Cidade fictícia", Assert.Single((await owner.GetFromJsonAsync<List<UnitResponse>>(companyPath + "/units"))!).Location);

        await using var db = DatabaseFixture.Admin();
        var actions = await db.AuditEntries.Where(item => item.TenantId == tenant.Id && item.ActorUserId == ownerIdentity.Id)
            .Select(item => item.Action).ToListAsync();
        Assert.Equal(1, actions.Count(action => action == "tenant.created"));
        Assert.Equal(1, actions.Count(action => action == "tenant.setup_updated"));
        Assert.Equal(2, actions.Count(action => action == "tenant.onboarding_advanced"));
        Assert.Contains("unit.created", actions);
        Assert.Contains("unit.updated", actions);
    }

    [PostgresFact]
    public async Task An_invited_member_sees_only_assigned_units_and_loses_access_after_revocation()
    {
        using var factory = Factory();
        using var owner = Client(factory);
        using var viewer = Client(factory);
        var ownerIdentity = await SignInWorkspaceAccount(factory, owner);
        var viewerIdentity = await SignInWorkspaceAccount(factory, viewer);
        var (tenant, companyPath) = await BootstrapWorkspace(owner);

        using var visible = await Post(owner, companyPath + "/units", new { Name = "Matriz fictícia" });
        visible.EnsureSuccessStatusCode();
        var unit = (await visible.Content.ReadFromJsonAsync<UnitResponse>())!;
        using var second = await Post(owner, companyPath + "/units", new { Name = "Filial reservada fictícia" });
        second.EnsureSuccessStatusCode();
        using var invitation = await Post(owner, companyPath + "/access/invitations", new
        {
            viewerIdentity.Email, Role = "Viewer", UnitIds = new[] { unit.Id }, ExpiresAt = DateTimeOffset.UtcNow.AddDays(1)
        });
        invitation.EnsureSuccessStatusCode();
        var invite = (await invitation.Content.ReadFromJsonAsync<InvitationResponse>())!;
        using var accepted = await Post(viewer, companyPath + $"/access/invitations/{invite.Id}/accept", new { });
        Assert.Equal(HttpStatusCode.NoContent, accepted.StatusCode);
        Assert.Equal(tenant.Id, Assert.Single((await viewer.GetFromJsonAsync<List<TenantSummary>>("/api/v1/tenants"))!).Id);
        Assert.Equal(unit.Id, Assert.Single((await viewer.GetFromJsonAsync<List<UnitResponse>>(companyPath + "/units"))!).Id);

        using var forbidden = await Post(viewer, companyPath + "/units", new { Name = "Edição sem permissão" });
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        using var profileForbidden = await ChangeWorkspace(viewer, HttpMethod.Put, companyPath + "/setup",
            new TenantSetupRequest("Empresa fictícia", "Serviços", null, null, null, 0));
        Assert.Equal(HttpStatusCode.Forbidden, profileForbidden.StatusCode);
        var members = await owner.GetFromJsonAsync<List<MemberResponse>>(companyPath + "/access/members");
        Assert.Contains(members!, item => item.Id == viewerIdentity.Id);

        using var selfRemoval = await ChangeWorkspace(owner, HttpMethod.Delete, companyPath + "/access/members/" + ownerIdentity.Id);
        Assert.Equal(HttpStatusCode.Forbidden, selfRemoval.StatusCode);
        using var removal = await ChangeWorkspace(owner, HttpMethod.Delete, companyPath + "/access/members/" + viewerIdentity.Id);
        Assert.Equal(HttpStatusCode.NoContent, removal.StatusCode);
        using var revoked = await viewer.GetAsync(companyPath + "/units");
        Assert.Equal(HttpStatusCode.Forbidden, revoked.StatusCode);
        Assert.Empty((await viewer.GetFromJsonAsync<List<TenantSummary>>("/api/v1/tenants"))!);
        using var reactivation = await Post(owner, companyPath + $"/access/members/{viewerIdentity.Id}/activate", new { });
        Assert.Equal(HttpStatusCode.Conflict, reactivation.StatusCode);
    }

    private static async Task<IcfHub.Infrastructure.HubIdentityUser> SignInWorkspaceAccount(WebApplicationFactory<Program> factory, HttpClient client)
    {
        var user = await CreateUser(factory);
        using var login = await Post(client, "/api/v1/auth/login", new { user.Email, Password = TestPassword });
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);
        return user;
    }

    private static async Task<(CreateTenantResponse Tenant, string Path)> BootstrapWorkspace(HttpClient client)
    {
        using var created = await Post(client, "/api/v1/tenants", new { Name = "Empresa fictícia de teste", Sector = "Serviços" });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var tenant = (await created.Content.ReadFromJsonAsync<CreateTenantResponse>())!;
        return (tenant, $"/api/v1/tenants/{tenant.Id}");
    }

    private static async Task<HttpResponseMessage> ChangeWorkspace(HttpClient client, HttpMethod method, string path, object? input = null)
    {
        using var request = new HttpRequestMessage(method, path);
        if (input is not null) request.Content = JsonContent.Create(input);
        request.Headers.Add("X-CSRF-TOKEN", await Csrf(client));
        return await client.SendAsync(request);
    }
}
