using System.Net;
using System.Net.Http.Json;
using IcfHub.Api.Controllers;
using IcfHub.Domain;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Tests;

public sealed partial class IdentityHttpTests
{
    [PostgresFact]
    public async Task Portfolio_requires_opt_in_staff_scope_and_active_assignment()
    {
        using var factory = Factory();
        using var owner = Client(factory);
        using var manager = Client(factory);
        using var consultant = Client(factory);
        using var outsider = Client(factory);
        var ownerUser = await SignInWorkspaceAccount(factory, owner);
        var managerUser = await SignInWorkspaceAccount(factory, manager);
        var consultantUser = await SignInWorkspaceAccount(factory, consultant);
        await SignInWorkspaceAccount(factory, outsider);
        var (tenant, path) = await BootstrapWorkspace(owner);
        var (otherTenant, otherPath) = await BootstrapWorkspace(outsider);
        await using var admin = DatabaseFixture.Admin();
        var org = await admin.ManagementOrganizations.SingleOrDefaultAsync(x => x.Slug == "ilimit");
        if (org is null) { org = new ManagementOrganization { Slug = "ilimit", Name = "iLimit" }; admin.Add(org); }
        var managerRole = new StaffRole { OrganizationId = org.Id, Code = "Manager", Name = "Gestor" };
        var existingManagerRole = await admin.StaffRoles.SingleOrDefaultAsync(x => x.OrganizationId == org.Id && x.Code == "Manager");
        if (existingManagerRole is null) admin.Add(managerRole); else managerRole = existingManagerRole;
        var role = await admin.StaffRoles.SingleOrDefaultAsync(x => x.OrganizationId == org.Id && x.Code == "Consultant");
        if (role is null) { role = new StaffRole { OrganizationId = org.Id, Code = "Consultant", Name = "Consultor" }; admin.Add(role); }
        admin.Add(new StaffMembership { OrganizationId = org.Id, UserId = managerUser.Id, RoleId = managerRole.Id, Status = MembershipStatus.Active });
        admin.Add(new StaffMembership { OrganizationId = org.Id, UserId = consultantUser.Id, RoleId = role.Id, Status = MembershipStatus.Active });
        var person = new Consultant { OrganizationId = org.Id, UserId = consultantUser.Id, DisplayName = "Consultor fictício", Status = "active" };
        admin.Add(person);
        await admin.SaveChangesAsync();

        using var before = await consultant.GetAsync(path + "/management/overview");
        Assert.Equal(HttpStatusCode.Forbidden, before.StatusCode);
        using var link = await Post(owner, path + "/ilimit-link", new { });
        link.EnsureSuccessStatusCode();
        using var otherLink = await Post(outsider, otherPath + "/ilimit-link", new { });
        otherLink.EnsureSuccessStatusCode();
        var portfolio = (await manager.GetFromJsonAsync<List<PortfolioEntry>>("/api/v1/management/portfolio"))!;
        Assert.Contains(portfolio, x => x.TenantId == tenant.Id);
        Assert.Empty((await consultant.GetFromJsonAsync<List<PortfolioEntry>>("/api/v1/management/portfolio"))!);
        using var clientDenied = await owner.GetAsync(path + "/management/overview");
        Assert.Equal(HttpStatusCode.Forbidden, clientDenied.StatusCode);
        using var assign = await Post(manager, path + "/management/assignment", new AssignConsultant(person.Id, "Cobertura fictícia"));
        assign.EnsureSuccessStatusCode();
        var assigned = (await consultant.GetFromJsonAsync<List<PortfolioEntry>>("/api/v1/management/portfolio"))!;
        Assert.Equal(tenant.Id, Assert.Single(assigned).TenantId);
        using var foreign = await consultant.GetAsync(otherPath + "/management/overview");
        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        using var forbiddenAssignment = await Post(consultant, path + "/management/assignment", new AssignConsultant(person.Id, "Teste"));
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenAssignment.StatusCode);
        using var health = await Post(manager, path + "/management/health", new RecordHealth("Em acompanhamento", "Avaliação fictícia"));
        health.EnsureSuccessStatusCode();
        using var capacity = await Post(consultant, path + "/management/capacity", new DeclareCapacity(person.Id, 4, "Declaração fictícia"));
        capacity.EnsureSuccessStatusCode();
        var capacities = (await manager.GetFromJsonAsync<List<ConsultantCapacity>>(path + "/management/capacity"))!;
        Assert.Contains(capacities, x => x.ConsultantId == person.Id && x.DeclaredLimit == 4 && x.AssignedClients == 1);
        var history = (await manager.GetFromJsonAsync<List<AssignmentHistory>>(path + "/management/assignments"))!;
        Assert.Single(history);
        using var outsiderRead = await outsider.GetAsync($"/api/v1/tenants/{tenant.Id}/management/overview");
        Assert.Equal(HttpStatusCode.Forbidden, outsiderRead.StatusCode);
        using var normalClientRead = await consultant.GetAsync(path + "/units");
        Assert.Equal(HttpStatusCode.Forbidden, normalClientRead.StatusCode);
        var version = new MethodologyVersion { Code = Guid.NewGuid().ToString(), Status = "draft" };
        var dimension = new Dimension { Code = Guid.NewGuid().ToString(), Name = "Dimensão fictícia" };
        var mapping = new MethodologyDimension { MethodologyVersionId = version.Id, DimensionId = dimension.Id, Position = 1 };
        var template = new DiagnosticTemplate { MethodologyVersionId = version.Id, Name = "Modelo fictício", Version = 1, Status = "draft" };
        var question = new DiagnosticQuestion { DiagnosticTemplateId = template.Id, DimensionId = dimension.Id, Prompt = "Pergunta fictícia", Position = 1 };
        var diagnostic = new Diagnostic { TenantId = tenant.Id, DiagnosticTemplateId = template.Id, Status = "draft",
            StartedByUserId = ownerUser.Id, PeriodStart = new DateOnly(2026, 1, 1), PeriodEnd = new DateOnly(2026, 1, 31) };
        var support = new SupportRequest { TenantId = tenant.Id, DiagnosticId = diagnostic.Id, RequestedByUserId = ownerUser.Id,
            Title = "Apoio fictício", Context = "Contexto", Status = "requested" };
        admin.AddRange(version, dimension, mapping, template, question, diagnostic, support);
        await admin.SaveChangesAsync();
        await admin.Database.ExecuteSqlInterpolatedAsync($"UPDATE hub_catalog.methodology_versions SET \"Status\" = 'published' WHERE \"Id\" = {version.Id}");
        await admin.Database.ExecuteSqlInterpolatedAsync($"UPDATE hub_catalog.diagnostic_templates SET \"Status\" = 'published' WHERE \"Id\" = {template.Id}");
        var overview = (await consultant.GetFromJsonAsync<PortfolioOverview>(path + "/management/overview"))!;
        Assert.Equal(diagnostic.Id, Assert.Single(overview.Diagnostics).Id);
        Assert.Equal(1, overview.PendingSupport);
        var context = (await consultant.GetFromJsonAsync<ConsultativeContext>(path + "/management/diagnostics/" + diagnostic.Id + "/context"))!;
        Assert.Equal(diagnostic.Id, context.Diagnostic.Id);
        var notePath = path + "/management/diagnostics/" + diagnostic.Id + "/notes";
        using var note = await Post(consultant, notePath, new CreateConsultativeNote("review", "Revisão fictícia", null));
        note.EnsureSuccessStatusCode();
        var clientNotes = (await owner.GetFromJsonAsync<List<ConsultativeNote>>(path + "/diagnostics/" + diagnostic.Id + "/consultative-notes"))!;
        Assert.Equal(consultantUser.Id, Assert.Single(clientNotes).AuthorId);
        using var foreignNote = await Post(outsider, otherPath + "/management/diagnostics/" + diagnostic.Id + "/notes",
            new CreateConsultativeNote("review", "Teste", null));
        Assert.Equal(HttpStatusCode.Forbidden, foreignNote.StatusCode);
        using var reviewed = await Post(manager, path + "/management/support/" + support.Id, new ChangeSupport("in_review", "requested"));
        reviewed.EnsureSuccessStatusCode();
        var queue = (await manager.GetFromJsonAsync<List<ManagedSupport>>(path + "/management/support"))!;
        Assert.Equal("in_review", Assert.Single(queue).Status);
        using var resolved = await Post(consultant, path + "/management/support/" + support.Id, new ChangeSupport("resolved", "in_review"));
        resolved.EnsureSuccessStatusCode();
        var clientSupport = (await owner.GetFromJsonAsync<List<ManagedSupport>>(path + "/diagnostics/" + diagnostic.Id + "/support-status"))!;
        Assert.Equal("resolved", Assert.Single(clientSupport).Status);
        var events = (await manager.GetFromJsonAsync<List<SupportEvent>>(path + "/management/support/" + support.Id + "/history"))!;
        Assert.Equal(2, events.Count);
        using var revoked = await Post(owner, path + "/ilimit-unlink", new { });
        revoked.EnsureSuccessStatusCode();
        using var afterRevocation = await consultant.GetAsync(path + "/management/overview");
        Assert.Equal(HttpStatusCode.Forbidden, afterRevocation.StatusCode);
        using var relink = await Post(owner, path + "/ilimit-link", new { });
        Assert.Equal(HttpStatusCode.Conflict, relink.StatusCode);
        Assert.NotEqual(tenant.Id, otherTenant.Id);
    }
}
