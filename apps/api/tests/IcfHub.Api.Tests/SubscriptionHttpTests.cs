using System.Net;
using System.Net.Http.Json;
using IcfHub.Api;
using IcfHub.Api.Controllers;
using IcfHub.Domain;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Tests;

public sealed partial class IdentityHttpTests
{
    [PostgresFact]
    public async Task Subscription_requires_published_catalog_and_authorized_review()
    {
        using var factory = Factory();
        using var owner = Client(factory);
        using var adminClient = Client(factory);
        using var outsider = Client(factory);
        await SignInWorkspaceAccount(factory, owner);
        var adminUser = await SignInWorkspaceAccount(factory, adminClient);
        await SignInWorkspaceAccount(factory, outsider);
        var (_, path) = await BootstrapWorkspace(owner);
        await using var db = DatabaseFixture.Admin();
        var org = await db.ManagementOrganizations.SingleOrDefaultAsync(x => x.Slug == "ilimit");
        if (org is null) { org = new ManagementOrganization { Slug = "ilimit", Name = "iLimit" }; db.Add(org); }
        var role = await db.StaffRoles.SingleOrDefaultAsync(x => x.OrganizationId == org.Id && x.Code == "Administrator");
        if (role is null) { role = new StaffRole { OrganizationId = org.Id, Code = "Administrator", Name = "Administrador" }; db.Add(role); }
        db.Add(new StaffMembership { OrganizationId = org.Id, UserId = adminUser.Id, RoleId = role.Id, Status = MembershipStatus.Active });
        await db.SaveChangesAsync();
        using var link = await Post(owner, path + "/ilimit-link", new { });
        link.EnsureSuccessStatusCode();
        var input = new PublishPlan("teste-" + Guid.NewGuid(), "Plano fictício",
            new Dictionary<string, PlanEntitlement> { ["diagnostics"] = new(false, null), ["gamification"] = new(false, null) });
        using var denied = await Post(owner, "/api/v1/management/catalog/plans", input);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        using var published = await Post(adminClient, "/api/v1/management/catalog/plans", input);
        published.EnsureSuccessStatusCode();
        var plan = (await published.Content.ReadFromJsonAsync<PlanVersionDto>())!;
        var offer=new OfferInput(plan.Id,"Público fictício","Condições fictícias","BRL",100,
            DateOnly.FromDateTime(DateTime.UtcNow),null,true);
        Assert.Equal(HttpStatusCode.Forbidden,(await Post(owner,"/api/v1/management/catalog/offers",offer)).StatusCode);
        (await Post(adminClient,"/api/v1/management/catalog/offers",offer)).EnsureSuccessStatusCode();
        Assert.Contains((await owner.GetFromJsonAsync<List<OfferView>>(path+"/offers"))!,o=>o.PlanVersionId==plan.Id);
        var connection=new ConnectionDecisionInput("media","Fonte fictícia","Conta da loja","Leitura",
            "Prova sintética","CSV","deferred",true);
        (await Post(adminClient,"/api/v1/management/connection-decisions",connection with { Area="sales", Decision="proposed" })).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Conflict,(await Post(adminClient,"/api/v1/management/connection-decisions",connection)).StatusCode);
        (await Post(adminClient,"/api/v1/management/connection-decisions",connection with { Area="sales" })).EnsureSuccessStatusCode();
        (await Post(adminClient,"/api/v1/management/connection-decisions",connection)).EnsureSuccessStatusCode();
        var decisions=(await adminClient.GetFromJsonAsync<List<ConnectionDecision>>("/api/v1/management/connection-decisions"))!;
        Assert.Equal(decisions.First(x=>x.Area=="sales").Id,decisions.First(x=>x.Area=="media").SalesDecisionId);
        Assert.Equal(HttpStatusCode.Forbidden,(await owner.GetAsync("/api/v1/management/connection-decisions")).StatusCode);
        var history = (await adminClient.GetFromJsonAsync<CatalogHistory>("/api/v1/management/catalog"))!;
        Assert.Contains(history.Publications, x => x.ResourceId == plan.Id && x.ActorId == adminUser.Id);
        using var invalid = await Post(adminClient, "/api/v1/management/catalog/plans",
            input with { Features = new Dictionary<string, PlanEntitlement> { ["diagnostics"] = new(true, -1) } });
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        using var requested = await Post(owner, path + "/subscription/requests", new CreateSubscriptionRequest("plan", plan.Id, "Contrato fictício"));
        requested.EnsureSuccessStatusCode();
        var before = (await owner.GetFromJsonAsync<SubscriptionView>(path + "/subscription"))!;
        Assert.Null(before.Current);
        var request = Assert.Single(before.Requests);
        using var foreign = await Post(outsider, path + "/management/subscription/requests/" + request.Id, new ReviewSubscription("approved"));
        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        using var approved = await Post(adminClient, path + "/management/subscription/requests/" + request.Id, new ReviewSubscription("approved"));
        approved.EnsureSuccessStatusCode();
        var after = (await owner.GetFromJsonAsync<SubscriptionView>(path + "/subscription"))!;
        Assert.Equal(plan.Id, after.Current?.Id);
        Assert.Equal("approved", Assert.Single(after.Requests).Status);
        using var restricted = await owner.GetAsync(path + "/gamification");
        Assert.Equal(HttpStatusCode.Forbidden, restricted.StatusCode);
        using var restrictedCreate = await Post(owner, path + "/diagnostics",
            new CreateDiagnostic(Guid.NewGuid(), null, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31)));
        Assert.Equal(HttpStatusCode.Forbidden, restrictedCreate.StatusCode);
        using var replay = await Post(adminClient, path + "/management/subscription/requests/" + request.Id, new ReviewSubscription("approved"));
        Assert.Equal(HttpStatusCode.Conflict, replay.StatusCode);
    }
}
