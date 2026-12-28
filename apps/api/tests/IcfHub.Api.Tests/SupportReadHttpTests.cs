using System.Net;
using System.Net.Http.Json;
using IcfHub.Api.Controllers;
using IcfHub.Domain;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Tests;

public sealed partial class IdentityHttpTests
{
    [PostgresFact]
    public async Task Support_read_requires_active_ilimit_role_and_matching_unexpired_grant()
    {
        using var factory = Factory();
        using var owner = Client(factory);
        using var support = Client(factory);
        using var outsider = Client(factory);
        await SignInWorkspaceAccount(factory, owner);
        var supportUser = await SignInWorkspaceAccount(factory, support);
        await SignInWorkspaceAccount(factory, outsider);
        var (tenant, path) = await BootstrapWorkspace(owner);
        using var unit = await Post(owner, path + "/units", new { Name = "Filial fictícia" });
        unit.EnsureSuccessStatusCode();

        await using var db = DatabaseFixture.Admin();
        var organization = await db.ManagementOrganizations.SingleOrDefaultAsync(item => item.Slug == "ilimit");
        if (organization is null)
        {
            organization = new ManagementOrganization { Slug = "ilimit", Name = "iLimit" };
            db.ManagementOrganizations.Add(organization);
        }
        var role = await db.StaffRoles.SingleOrDefaultAsync(item => item.OrganizationId == organization.Id && item.Code == "Support");
        if (role is null)
        {
            role = new StaffRole { OrganizationId = organization.Id, Code = "Support", Name = "Suporte" };
            db.StaffRoles.Add(role);
        }
        var membership = new StaffMembership { OrganizationId = organization.Id, UserId = supportUser.Id, RoleId = role.Id, Status = MembershipStatus.Active };
        db.StaffMemberships.Add(membership);
        await db.SaveChangesAsync();

        using var noGrant = await support.GetAsync(path + "/support/estrutura");
        Assert.Equal(HttpStatusCode.Forbidden, noGrant.StatusCode);
        using var created = await Post(owner, path + "/access/support-grants", new { Reason = "Investigar estrutura", Scope = "estrutura", ExpiresAt = DateTimeOffset.UtcNow.AddHours(1) });
        created.EnsureSuccessStatusCode();
        var grant = (await created.Content.ReadFromJsonAsync<SupportGrantResponse>())!;
        var result = await support.GetFromJsonAsync<SupportReadResponse>(path + "/support/estrutura");
        Assert.Null(result!.Company);
        Assert.Equal("Filial fictícia", Assert.Single(result.Units).Name);
        using var wider = await support.GetAsync(path + "/support/empresa");
        Assert.Equal(HttpStatusCode.Forbidden, wider.StatusCode);
        using var foreign = await outsider.GetAsync(path + "/support/estrutura");
        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        using var normal = await support.GetAsync(path + "/units");
        Assert.Equal(HttpStatusCode.Forbidden, normal.StatusCode);

        membership.Status = MembershipStatus.Suspended;
        await db.SaveChangesAsync();
        using var suspended = await support.GetAsync(path + "/support/estrutura");
        Assert.Equal(HttpStatusCode.Forbidden, suspended.StatusCode);
        membership.Status = MembershipStatus.Active;
        await db.SaveChangesAsync();
        using var revoked = await ChangeWorkspace(owner, HttpMethod.Delete, path + "/access/support-grants/" + grant.Id);
        revoked.EnsureSuccessStatusCode();
        using var afterRevocation = await support.GetAsync(path + "/support/estrutura");
        Assert.Equal(HttpStatusCode.Forbidden, afterRevocation.StatusCode);
        db.SupportAccessGrants.Add(new SupportAccessGrant(Guid.NewGuid(), tenant.Id, grant.Id, "Expirada", "estrutura", DateTimeOffset.UtcNow.AddMinutes(-1)));
        await db.SaveChangesAsync();
        using var expired = await support.GetAsync(path + "/support/estrutura");
        Assert.Equal(HttpStatusCode.Forbidden, expired.StatusCode);
        using var anotherTenant = await support.GetAsync($"/api/v1/tenants/{Guid.NewGuid()}/support/estrutura");
        Assert.Equal(HttpStatusCode.Forbidden, anotherTenant.StatusCode);
        Assert.True(await db.AuditEntries.AnyAsync(item => item.TenantId == tenant.Id && item.ActorUserId == supportUser.Id
            && item.Action == "support.read" && item.ResourceId == grant.Id.ToString()));
    }
}
