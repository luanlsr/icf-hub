using System.Net;
using System.Net.Http.Json;
using IcfHub.Api.Controllers;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Tests;

public sealed partial class IdentityHttpTests
{
    [PostgresFact]
    public async Task Manual_metrics_preserve_versions_and_reject_cross_tenant_access()
    {
        using var factory = Factory();
        using var owner = Client(factory);
        using var other = Client(factory);
        var actor = await SignInWorkspaceAccount(factory, owner);
        await SignInWorkspaceAccount(factory, other);
        var (tenant, path) = await BootstrapWorkspace(owner);
        var (_, otherPath) = await BootstrapWorkspace(other);
        using var unitResponse = await Post(owner, path + "/units", new { Name = "Matriz fictícia" });
        unitResponse.EnsureSuccessStatusCode();
        var unit = (await unitResponse.Content.ReadFromJsonAsync<UnitResponse>())!;
        using var foreignResponse = await Post(other, otherPath + "/units", new { Name = "Filial fictícia" });
        foreignResponse.EnsureSuccessStatusCode();
        var foreign = (await foreignResponse.Content.ReadFromJsonAsync<UnitResponse>())!;

        var input = new ManualMetricRequest("Pedidos", "Comercial", "pedidos", unit.Id, 10,
            new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), "Relatório fictício", 0);
        using var created = await Post(owner, path + "/metrics", input);
        created.EnsureSuccessStatusCode();
        var first = (await created.Content.ReadFromJsonAsync<MetricResponse>())!;
        var catalogPath=path+"/metric-interpretations";
        using var approved=await Post(owner,catalogPath,new InterpretationInput(first.DefinitionId,"service","unit",
            "Relatório fictício","Pedidos registrados",null));
        approved.EnsureSuccessStatusCode();
        var interpretation=(await approved.Content.ReadFromJsonAsync<CrmId>())!.Id;
        using var rule=await Post(owner,catalogPath+"/alerts",new AlertInput(interpretation,"target-risk","lt",8,
            "Abaixo do limite aprovado","Conferir a origem"));
        rule.EnsureSuccessStatusCode();
        var observation=new CommercialObservationInput(first.DefinitionId,unit.Id,"seller","seller-01","Vendedor 01",
            "Relatório fictício",7,new DateOnly(2026,1,1),new DateOnly(2026,1,31),0);
        var observationsPath=path+"/commercial-observations";
        (await Post(owner,observationsPath,observation)).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Conflict,(await Post(owner,observationsPath,observation)).StatusCode);
        (await Post(owner,observationsPath,observation with { Value=8,ExpectedVersion=1 })).EnsureSuccessStatusCode();
        (await Post(owner,observationsPath,observation with { Grain="product",SubjectKey="product-01",SubjectLabel="Produto 01" })).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.NotFound,(await Post(owner,observationsPath,observation with { UnitId=foreign.Id })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,(await other.GetAsync(observationsPath)).StatusCode);
        Assert.Empty((await other.GetFromJsonAsync<List<CommercialObservation>>(otherPath+"/commercial-observations"))!);
        (await Post(owner,catalogPath,new InterpretationInput(first.DefinitionId,"seller","seller","Relatório fictício","Pedidos por vendedor",null))).EnsureSuccessStatusCode();
        var observations=(await owner.GetFromJsonAsync<List<CommercialObservation>>(observationsPath))!;
        Assert.Equal(3,observations.Count);
        Assert.Equal(HttpStatusCode.Forbidden,(await other.GetAsync(catalogPath)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,(await Post(other,catalogPath+"/alerts",
            new AlertInput(interpretation,"target-risk","lt",8,"Teste","Revisar"))).StatusCode);
        Assert.Equal(1, first.Version);
        Assert.Equal(actor.Id, first.EnteredByUserId);
        var provenance = (await owner.GetFromJsonAsync<MetricProvenance>(path + "/metrics/" + first.Id + "/provenance"))!;
        Assert.Equal(actor.Id, provenance.EnteredByUserId);
        Assert.Equal("Relatório fictício", provenance.Source);
        Assert.Null(provenance.ImportBatchId);
        using var foreignProvenance = await other.GetAsync(path + "/metrics/" + first.Id + "/provenance");
        Assert.Equal(HttpStatusCode.Forbidden, foreignProvenance.StatusCode);
        using var foreignSnapshot = await other.GetAsync(otherPath + "/metrics/" + first.Id + "/provenance");
        Assert.Equal(HttpStatusCode.NotFound, foreignSnapshot.StatusCode);
        using var duplicate = await Post(owner, path + "/metrics", input);
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        using var updated = await Post(owner, path + "/metrics", input with { Value = 12, ExpectedVersion = 1 });
        updated.EnsureSuccessStatusCode();
        using var invalidUnit = await Post(owner, path + "/metrics", input with { UnitId = foreign.Id });
        Assert.Equal(HttpStatusCode.BadRequest, invalidUnit.StatusCode);
        using var denied = await other.GetAsync(path + "/metrics");
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        using var deniedWrite = await Post(other, path + "/metrics", input);
        Assert.Equal(HttpStatusCode.Forbidden, deniedWrite.StatusCode);
        var rows = (await owner.GetFromJsonAsync<List<MetricResponse>>(path + "/metrics"))!;
        Assert.Equal(new[] { 1, 2 }, rows.OrderBy(row => row.Version).Select(row => row.Version));
        Assert.Equal(10, rows.Single(row => row.Version == 1).Value);
        Assert.Empty((await other.GetFromJsonAsync<List<MetricResponse>>(otherPath + "/metrics"))!);
        await using var db = DatabaseFixture.Admin();
        Assert.Equal(2, await db.AuditEntries.CountAsync(item => item.TenantId == tenant.Id && item.Action == "metric.version_created"));
    }
}
