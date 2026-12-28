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
    public async Task Work_intelligence_requires_portfolio_scope_and_preserves_internal_links()
    {
        using var factory=Factory();
        using var owner=Client(factory);
        using var manager=Client(factory);
        using var outsider=Client(factory);
        var ownerUser=await SignInWorkspaceAccount(factory,owner);
        var managerUser=await SignInWorkspaceAccount(factory,manager);
        await SignInWorkspaceAccount(factory,outsider);
        var (tenant,path)=await BootstrapWorkspace(owner);
        (await Post(owner,path+"/ilimit-link",new {})).EnsureSuccessStatusCode();
        Guid orgId, accountId;
        var version=new MethodologyVersion { Code=Guid.NewGuid().ToString(),Status="draft" };
        var dimension=new Dimension { Code=Guid.NewGuid().ToString(),Name="Dimensão fictícia" };
        var mapping=new MethodologyDimension { MethodologyVersionId=version.Id,DimensionId=dimension.Id,Position=1 };
        var template=new DiagnosticTemplate { MethodologyVersionId=version.Id,Name="Modelo fictício",Version=1,Status="draft" };
        var question=new DiagnosticQuestion { DiagnosticTemplateId=template.Id,DimensionId=dimension.Id,
            Prompt="Pergunta fictícia",Position=1 };
        var diagnostic=new Diagnostic { TenantId=tenant.Id,DiagnosticTemplateId=template.Id,Status="completed",
            StartedByUserId=ownerUser.Id,PeriodStart=new DateOnly(2026,1,1),PeriodEnd=new DateOnly(2026,1,31) };
        await using(var db=DatabaseFixture.Admin())
        {
            var account=await db.Set<ClientAccount>().SingleAsync(a=>a.TenantId==tenant.Id);
            orgId=account.OrganizationId; accountId=account.Id;
            // Portfolio authorization also requires a recognized management role.
            var managerRole=await db.StaffRoles.SingleOrDefaultAsync(r=>r.OrganizationId==orgId && r.Code=="Manager");
            if(managerRole is null) { managerRole=new StaffRole { OrganizationId=orgId,Code="Manager",Name="Gestor" }; db.Add(managerRole); }
            db.Add(new StaffMembership { OrganizationId=orgId,UserId=managerUser.Id,RoleId=managerRole.Id,Status=MembershipStatus.Active });
            var caps=await db.Set<StaffCapability>().Where(c=>c.Code=="work.read" || c.Code=="work.write" || c.Code=="work.all").ToListAsync();
            foreach(var cap in caps)
                if(!await db.Set<StaffRoleCapability>().AnyAsync(r=>r.OrganizationId==orgId && r.StaffRoleId==managerRole.Id && r.StaffCapabilityId==cap.Id))
                    db.Add(new StaffRoleCapability { OrganizationId=orgId,StaffRoleId=managerRole.Id,StaffCapabilityId=cap.Id });
            db.AddRange(version,dimension,mapping,template,question,diagnostic);
            await db.SaveChangesAsync();
            await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE hub_catalog.methodology_versions SET \"Status\"='published' WHERE \"Id\"={version.Id}");
            await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE hub_catalog.diagnostic_templates SET \"Status\"='published' WHERE \"Id\"={template.Id}");
        }
        var workPath=$"/api/v1/management/organizations/{orgId}/work";
        var created=await Post(manager,workPath+"/projects",new WorkProjectInput("Projeto fictício",accountId,null,null,managerUser.Id,"active",null,null));
        created.EnsureSuccessStatusCode();
        var project=(await created.Content.ReadFromJsonAsync<CrmId>())!.Id;
        var intel=$"/api/v1/tenants/{tenant.Id}/management/work-intelligence";
        Assert.Equal(HttpStatusCode.Forbidden,(await outsider.GetAsync(intel+"/options")).StatusCode);
        var link=await Post(manager,intel+"/links",new WorkIntelInput(project,null,diagnostic.Id,dimension.Id,null,null,null));
        link.EnsureSuccessStatusCode();
        var id=(await link.Content.ReadFromJsonAsync<CrmId>())!.Id;
        var result=await manager.GetFromJsonAsync<JsonElement>(intel+$"/results?linkId={id}&start=2026-01-01&end=2026-01-31");
        Assert.Empty(result.GetProperty("metrics").EnumerateArray());
        Assert.Equal(HttpStatusCode.Conflict,(await Post(manager,intel+"/links",new WorkIntelInput(project,null,diagnostic.Id,dimension.Id,null,null,null))).StatusCode);
        (await Post(manager,intel+$"/links/{id}/revoke",new {})).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.NotFound,(await manager.GetAsync(intel+$"/results?linkId={id}&start=2026-01-01&end=2026-01-31")).StatusCode);
        Assert.Empty((await owner.GetFromJsonAsync<JsonElement>(path+"/shared-work")).EnumerateArray());
    }
}
