using System.Net;
using System.Net.Http.Json;
using IcfHub.Api.Controllers;
using IcfHub.Api;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace IcfHub.Api.Tests;

public sealed partial class IdentityHttpTests
{
    [PostgresFact]
    public async Task Privacy_requires_independent_review_and_scopes_exports_to_tenant()
    {
        using var factory = Factory();
        using var owner = Client(factory);
        using var reviewer = Client(factory);
        using var outsider = Client(factory);
        using var viewer = Client(factory);
        await SignInWorkspaceAccount(factory, owner);
        var second = await SignInWorkspaceAccount(factory, reviewer);
        await SignInWorkspaceAccount(factory, outsider);
        var viewerUser = await SignInWorkspaceAccount(factory, viewer);
        var (_, path) = await BootstrapWorkspace(owner);
        using var createUnit = await Post(owner, path + "/units", new { Name = "Unidade fictícia", Owner = "Pessoa fictícia" });
        createUnit.EnsureSuccessStatusCode();
        var unit = (await createUnit.Content.ReadFromJsonAsync<UnitResponse>())!;
        using var invitation = await Post(owner, path + "/access/invitations", new {
            second.Email, Role = "Administrator", UnitIds = new[] { unit.Id }, ExpiresAt = DateTimeOffset.UtcNow.AddDays(1) });
        invitation.EnsureSuccessStatusCode();
        var invite = (await invitation.Content.ReadFromJsonAsync<InvitationResponse>())!;
        using var accept = await Post(reviewer, path + $"/access/invitations/{invite.Id}/accept", new { });
        accept.EnsureSuccessStatusCode();
        var privacy = path + "/privacy";
        using var viewerInvite = await Post(owner, path + "/access/invitations", new {
            viewerUser.Email, Role = "Viewer", UnitIds = new[] { unit.Id }, ExpiresAt = DateTimeOffset.UtcNow.AddDays(1) });
        viewerInvite.EnsureSuccessStatusCode();
        var viewerInviteId = (await viewerInvite.Content.ReadFromJsonAsync<InvitationResponse>())!.Id;
        using var viewerAccept = await Post(viewer, path + $"/access/invitations/{viewerInviteId}/accept", new { });
        viewerAccept.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Forbidden, (await viewer.GetAsync(privacy + "/cases")).StatusCode);
        Assert.NotEmpty((await owner.GetFromJsonAsync<List<DenialView>>(privacy + "/denials"))!);
        Assert.Equal(HttpStatusCode.Forbidden, (await outsider.GetAsync(privacy + "/cases")).StatusCode);
        using var request = await Post(owner, privacy + "/cases", new PrivacyRequestInput("export", "unit", unit.Id, null,
            "Solicitação de teste", "Base informada para teste", "Justificativa fictícia"));
        request.EnsureSuccessStatusCode();
        var id = (await request.Content.ReadFromJsonAsync<PrivacyId>())!.Id;
        var cases = (await owner.GetFromJsonAsync<List<PrivacyCaseRow>>(privacy + "/cases"))!;
        Assert.Equal(unit.Id, Assert.Single(cases).TargetId);
        Assert.Equal(HttpStatusCode.Conflict, (await Post(owner, privacy + $"/cases/{id}/review", new PrivacyReview("approved", "Teste"))).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await Post(owner, privacy + $"/cases/{id}/execute", new { })).StatusCode);
        using var approval = await Post(reviewer, privacy + $"/cases/{id}/review", new PrivacyReview("approved", "Revisado"));
        approval.EnsureSuccessStatusCode();
        using var execution = await Post(owner, privacy + $"/cases/{id}/execute", new { });
        execution.EnsureSuccessStatusCode();
        var result = await owner.GetFromJsonAsync<UnitResponse>(privacy + $"/cases/{id}/result");
        Assert.Equal(unit.Id, result!.Id);
        using var deletion = await Post(owner, privacy + "/cases", new PrivacyRequestInput("delete", "export", id, null,
            "Teste", "Base de teste", "Excluir cópia fictícia"));
        deletion.EnsureSuccessStatusCode();
        var deletionId = (await deletion.Content.ReadFromJsonAsync<PrivacyId>())!.Id;
        using var deleteApproval = await Post(reviewer, privacy + $"/cases/{deletionId}/review", new PrivacyReview("approved", "Revisado"));
        deleteApproval.EnsureSuccessStatusCode();
        using var deleted = await Post(owner, privacy + $"/cases/{deletionId}/execute", new { });
        deleted.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync(privacy + $"/cases/{id}/result")).StatusCode);
        using var policy = await Post(owner, privacy + "/retention", new RetentionInput("unit-export", "Teste", 1));
        policy.EnsureSuccessStatusCode();
        var policyId = (await policy.Content.ReadFromJsonAsync<PrivacyId>())!.Id;
        using var disposal = await Post(owner, privacy + $"/retention/{policyId}/dispose", new { });
        disposal.EnsureSuccessStatusCode();
        using var scheduled = await Post(owner, privacy + "/cases", new PrivacyRequestInput("export", "unit", unit.Id, null,
            "Teste", "Base de teste", "Cópia para retenção"));
        scheduled.EnsureSuccessStatusCode();
        var scheduledId = (await scheduled.Content.ReadFromJsonAsync<PrivacyId>())!.Id;
        using var scheduledReview = await Post(reviewer, privacy + $"/cases/{scheduledId}/review", new PrivacyReview("approved", "Revisado"));
        scheduledReview.EnsureSuccessStatusCode();
        using var scheduledExecute = await Post(owner, privacy + $"/cases/{scheduledId}/execute", new { });
        scheduledExecute.EnsureSuccessStatusCode();
        await using (var db = DatabaseFixture.Admin())
            await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE hub_client.privacy_cases SET completed_at = now() - interval '2 days' WHERE id = {scheduledId}");
        var worker = factory.Services.GetServices<IHostedService>().OfType<PrivacyRetentionWorker>().Single();
        Assert.Equal(1, await worker.Process(new PrivacyRetentionTarget(Guid.Parse(path.Split('/').Last()), policyId), default));
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync(privacy + $"/cases/{scheduledId}/result")).StatusCode);
        using var ownerPolicy = await Post(owner, privacy + "/retention", new RetentionInput("unit-owner", "Teste", 1));
        ownerPolicy.EnsureSuccessStatusCode();
        using var erase = await Post(owner, privacy + "/cases", new PrivacyRequestInput("delete", "unit-owner", unit.Id, null,
            "Teste", "Base de teste", "Remover campo fictício"));
        erase.EnsureSuccessStatusCode();
        var eraseId = (await erase.Content.ReadFromJsonAsync<PrivacyId>())!.Id;
        using var eraseReview = await Post(reviewer, privacy + $"/cases/{eraseId}/review", new PrivacyReview("approved", "Revisado"));
        eraseReview.EnsureSuccessStatusCode();
        using var restricted = await Post(owner, privacy + $"/cases/{eraseId}/execute", new { });
        restricted.EnsureSuccessStatusCode();
        await using (var db = DatabaseFixture.Admin())
            await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE hub_client.privacy_unit_owner_clock SET changed_at = now() - interval '2 days' WHERE unit_id = {unit.Id}");
        using var eraseAgain = await Post(owner, privacy + "/cases", new PrivacyRequestInput("anonymize", "unit-owner", unit.Id, null,
            "Teste", "Base de teste", "Remover campo fictício"));
        eraseAgain.EnsureSuccessStatusCode();
        var againId = (await eraseAgain.Content.ReadFromJsonAsync<PrivacyId>())!.Id;
        using var againReview = await Post(reviewer, privacy + $"/cases/{againId}/review", new PrivacyReview("approved", "Revisado"));
        againReview.EnsureSuccessStatusCode();
        using var erased = await Post(owner, privacy + $"/cases/{againId}/execute", new { });
        erased.EnsureSuccessStatusCode();
        Assert.Equal("", (await owner.GetFromJsonAsync<List<UnitResponse>>(path + "/units"))!.Single().Owner);
        using var incident = await Post(owner, privacy + "/incidents", new IncidentInput("Teste", "low", "Contexto fictício"));
        incident.EnsureSuccessStatusCode();
        Assert.NotEmpty((await owner.GetFromJsonAsync<List<IncidentView>>(privacy + "/incidents"))!);
        Assert.NotEmpty((await owner.GetFromJsonAsync<List<PrivacyAuditTest>>(privacy + "/audit"))!);
    }
    private sealed record PrivacyId(Guid Id);
    private sealed record PrivacyAuditTest(Guid Id, string Action);
}
