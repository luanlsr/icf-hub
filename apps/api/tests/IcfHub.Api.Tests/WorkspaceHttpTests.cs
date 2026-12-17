using System.Net;
using System.Net.Http.Json;
using IcfHub.Api.Controllers;
using IcfHub.Domain;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Tests;

public sealed partial class IdentityHttpTests
{
    [PostgresFact]
    public async Task Client_owner_and_internal_staff_have_independent_workspace_access()
    {
        using var factory = Factory();
        using var anonymous = Client(factory);
        using var client = Client(factory);
        using var staff = Client(factory);
        var clientUser = await CreateUser(factory);
        var staffUser = await CreateUser(factory);
        var companyId = Guid.NewGuid();

        await using var admin = DatabaseFixture.Admin();
        var company = new Tenant(companyId, "Empresa fictícia", "Varejo");
        company.Memberships.Add(new Membership(companyId, clientUser.Id, MembershipRole.Owner));
        admin.Users.Add(new UserAccount(clientUser.Id, clientUser.Email!, "Proprietário fictício"));
        admin.Tenants.Add(company);

        var organization = await admin.ManagementOrganizations.SingleOrDefaultAsync(item => item.Slug == "ilimit");
        if (organization is null)
        {
            organization = new ManagementOrganization { Slug = "ilimit", Name = "iLimit" };
            admin.ManagementOrganizations.Add(organization);
        }
        var role = new StaffRole { OrganizationId = organization.Id, Code = Guid.NewGuid().ToString("N"), Name = "Papel fictício" };
        var staffMembership = new StaffMembership
        {
            OrganizationId = organization.Id, UserId = staffUser.Id,
            RoleId = role.Id, Status = MembershipStatus.Active
        };
        admin.StaffRoles.Add(role);
        admin.StaffMemberships.Add(staffMembership);
        await admin.SaveChangesAsync();

        const string managementPath = "/api/v1/management/workspace";
        var companyPath = $"/api/v1/tenants/{companyId}";
        using var anonymousManagement = await anonymous.GetAsync(managementPath);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousManagement.StatusCode);
        using var clientLogin = await Post(client, "/api/v1/auth/login", new { clientUser.Email, Password = TestPassword });
        using var staffLogin = await Post(staff, "/api/v1/auth/login", new { staffUser.Email, Password = TestPassword });
        Assert.Equal(HttpStatusCode.NoContent, clientLogin.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, staffLogin.StatusCode);

        using var clientManagement = await client.GetAsync(managementPath);
        Assert.Equal(HttpStatusCode.Forbidden, clientManagement.StatusCode);
        var clientWorkspace = await client.GetFromJsonAsync<TenantResponse>(companyPath);
        Assert.Equal("Owner", clientWorkspace!.Role);
        Assert.True(clientWorkspace.CanManageAccess);
        using var otherCompany = await staff.GetAsync(companyPath);
        Assert.Equal(HttpStatusCode.Forbidden, otherCompany.StatusCode);
        var staffWorkspace = await staff.GetFromJsonAsync<ManagementWorkspaceResponse>(managementPath);
        Assert.Equal(role.Code, staffWorkspace!.RoleCode);

        staffMembership.Status = MembershipStatus.Suspended;
        await admin.SaveChangesAsync();
        using var suspendedManagement = await staff.GetAsync(managementPath);
        Assert.Equal(HttpStatusCode.Forbidden, suspendedManagement.StatusCode);
    }
}
