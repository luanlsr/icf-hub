using System.Net;
using System.Net.Http.Json;
using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;

namespace IcfHub.Api.Tests;

public sealed partial class IdentityHttpTests
{
    private async Task<AccessInvitation> Invite(string email, MembershipRole role = MembershipRole.Viewer, bool expired = false)
    {
        await using var db = DatabaseFixture.Admin();
        var invitation = new AccessInvitation(Guid.NewGuid(), DatabaseFixture.TenantA, email, role,
            expired ? DateTimeOffset.UtcNow.AddMinutes(-1) : DateTimeOffset.UtcNow.AddDays(1));
        invitation.UnitScopes.Add(new InvitationUnitScope(invitation.Id, DatabaseFixture.TenantA, DatabaseFixture.UnitA));
        db.AccessInvitations.Add(invitation);
        await db.SaveChangesAsync();
        return invitation;
    }

    private static string AcceptancePath(AccessInvitation invite) => $"/api/v1/tenants/{invite.TenantId}/access/invitations/{invite.Id}/accept";

    [PostgresFact]
    public async Task Loss_of_email_confirmation_cannot_accept_using_a_previous_cookie()
    {
        using var factory = Factory();
        using var client = Client(factory);
        var user = await CreateUser(factory);
        var invite = await Invite(user.Email!);
        using var login = await Post(client, "/api/v1/auth/login", new { user.Email, Password = TestPassword });
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var manager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<HubIdentityUser>>();
            var stored = (await manager.FindByIdAsync(user.Id.ToString()))!;
            stored.EmailConfirmed = false;
            Assert.True((await manager.UpdateAsync(stored)).Succeeded);
        }
        using var response = await Post(client, AcceptancePath(invite), new { });
        Assert.True(response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden);
        await using var db = DatabaseFixture.Admin();
        Assert.False(await db.Memberships.AnyAsync(item => item.TenantId == invite.TenantId && item.UserId == user.Id));
    }

    [PostgresFact]
    public async Task Invitation_creation_rejects_invalid_roles_foreign_units_and_ambiguous_global_scope()
    {
        using var factory = Factory();
        using var client = Client(factory);
        var user = await CreateUser(factory);
        await using (var db = DatabaseFixture.Admin())
        {
            db.Memberships.Add(new Membership(DatabaseFixture.TenantA, user.Id, MembershipRole.Owner));
            db.BusinessUnits.Add(new BusinessUnit(Guid.NewGuid(), DatabaseFixture.TenantA, $"Unidade {Guid.NewGuid():N}", "Fictícia", "Responsável fictício"));
            await db.SaveChangesAsync();
        }
        using var login = await Post(client, "/api/v1/auth/login", new { user.Email, Password = TestPassword });
        var path = $"/api/v1/tenants/{DatabaseFixture.TenantA}/access/invitations";
        foreach (var role in new[] { "999", "Owner", "Support", "Manager" })
        {
            using var rejected = await Post(client, path, new { Email = "invite@example.test", Role = role, UnitIds = new[] { DatabaseFixture.UnitA }, ExpiresAt = DateTimeOffset.UtcNow.AddDays(1) });
            Assert.Equal(HttpStatusCode.BadRequest, rejected.StatusCode);
        }
        using var foreign = await Post(client, path, new { Email = "invite@example.test", Role = "Viewer", UnitIds = new[] { DatabaseFixture.UnitB }, ExpiresAt = DateTimeOffset.UtcNow.AddDays(1) });
        Assert.Equal(HttpStatusCode.BadRequest, foreign.StatusCode);
        using var empty = await Post(client, path, new { Email = "invite@example.test", Role = "Viewer", UnitIds = Array.Empty<Guid>(), ExpiresAt = DateTimeOffset.UtcNow.AddDays(1) });
        Assert.Equal(HttpStatusCode.BadRequest, empty.StatusCode);
        using var valid = await Post(client, path, new { Email = "invite@example.test", Role = "Viewer", UnitIds = new[] { DatabaseFixture.UnitA }, ExpiresAt = DateTimeOffset.UtcNow.AddDays(1) });
        Assert.Equal(HttpStatusCode.Created, valid.StatusCode);
    }

    [PostgresFact]
    public async Task Invitation_acceptance_uses_stored_role_scopes_and_is_idempotent()
    {
        using var factory = Factory();
        using var client = Client(factory);
        var user = await CreateUser(factory);
        var invite = await Invite(user.Email!);
        using var login = await Post(client, "/api/v1/auth/login", new { user.Email, Password = TestPassword });
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);
        // Submitted permissions are not an acceptance contract; only the saved invitation is used.
        using var accepted = await Post(client, AcceptancePath(invite), new { Role = "Owner", UnitIds = new[] { DatabaseFixture.UnitB } });
        Assert.Equal(HttpStatusCode.NoContent, accepted.StatusCode);
        using var replay = await Post(client, AcceptancePath(invite), new { });
        Assert.Equal(HttpStatusCode.NoContent, replay.StatusCode);
        using var units = await client.GetAsync($"/api/v1/tenants/{invite.TenantId}/units");
        Assert.Equal(HttpStatusCode.OK, units.StatusCode);
        var visible = await units.Content.ReadFromJsonAsync<List<IcfHub.Api.Controllers.UnitResponse>>();
        Assert.Equal(DatabaseFixture.UnitA, Assert.Single(visible!).Id);
        await using var db = DatabaseFixture.Admin();
        var member = await db.Memberships.Include(item => item.UnitScopes).SingleAsync(item => item.TenantId == invite.TenantId && item.UserId == user.Id);
        Assert.Equal(MembershipRole.Viewer, member.Role);
        Assert.Equal(DatabaseFixture.UnitA, Assert.Single(member.UnitScopes).UnitId);
        var stored = await db.AccessInvitations.SingleAsync(item => item.Id == invite.Id);
        Assert.Equal(user.Id, stored.AcceptedByUserId);
        Assert.NotNull(stored.AcceptedAt);
        Assert.Equal(1, await db.AuditEntries.CountAsync(item => item.ResourceId == invite.Id.ToString() && item.Action == "access.invitation_accepted"));
    }

    [PostgresFact]
    public async Task Wrong_email_expiration_or_foreign_route_cannot_grant_membership()
    {
        using var factory = Factory();
        using var client = Client(factory);
        var user = await CreateUser(factory);
        var wrong = await Invite("different@example.test");
        var expired = await Invite(user.Email!, expired: true);
        var own = await Invite(user.Email!);
        using var login = await Post(client, "/api/v1/auth/login", new { user.Email, Password = TestPassword });
        using var denied = await Post(client, AcceptancePath(wrong), new { });
        using var gone = await Post(client, AcceptancePath(expired), new { });
        using var foreign = await Post(client, $"/api/v1/tenants/{DatabaseFixture.TenantB}/access/invitations/{own.Id}/accept", new { });
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Gone, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        await using var db = DatabaseFixture.Admin();
        Assert.False(await db.Memberships.AnyAsync(item => item.TenantId == own.TenantId && item.UserId == user.Id));
    }

    [PostgresFact]
    public async Task Acceptance_rejects_anonymous_request_and_missing_csrf()
    {
        using var factory = Factory();
        using var client = Client(factory);
        var user = await CreateUser(factory);
        var invite = await Invite(user.Email!);
        client.DefaultRequestHeaders.Add("X-Demo-User-Id", user.Id.ToString());
        using var anonymous = await client.PostAsJsonAsync(AcceptancePath(invite), new { });
        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        using var login = await Post(client, "/api/v1/auth/login", new { user.Email, Password = TestPassword });
        using var missing = await client.PostAsJsonAsync(AcceptancePath(invite), new { });
        Assert.Equal(HttpStatusCode.BadRequest, missing.StatusCode);
    }

    [PostgresFact]
    public async Task Replaying_or_new_invitation_does_not_reactivate_suspended_membership()
    {
        using var factory = Factory();
        using var client = Client(factory);
        var user = await CreateUser(factory);
        var invite = await Invite(user.Email!);
        using var login = await Post(client, "/api/v1/auth/login", new { user.Email, Password = TestPassword });
        using var accepted = await Post(client, AcceptancePath(invite), new { });
        Assert.Equal(HttpStatusCode.NoContent, accepted.StatusCode);
        await using (var db = DatabaseFixture.Admin())
        {
            var member = await db.Memberships.SingleAsync(item => item.TenantId == invite.TenantId && item.UserId == user.Id);
            member.Suspend();
            await db.SaveChangesAsync();
        }
        var next = await Invite(user.Email!);
        using var replay = await Post(client, AcceptancePath(invite), new { });
        using var fresh = await Post(client, AcceptancePath(next), new { });
        Assert.Equal(HttpStatusCode.Conflict, replay.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, fresh.StatusCode);
        using var blocked = await client.GetAsync($"/api/v1/tenants/{invite.TenantId}");
        Assert.Equal(HttpStatusCode.Forbidden, blocked.StatusCode);
    }

    [PostgresFact]
    public async Task Concurrent_acceptance_creates_one_membership_and_one_audit_event()
    {
        var connection = new NpgsqlConnectionStringBuilder(DatabaseFixture.RuntimeConnectionString) { MaxPoolSize = 4 }.ConnectionString;
        using var factory = Factory().WithWebHostBuilder(builder => builder.UseSetting("ConnectionStrings:IcfHub", connection));
        using var first = Client(factory);
        using var second = Client(factory);
        var user = await CreateUser(factory);
        var invite = await Invite(user.Email!);
        using var firstLogin = await Post(first, "/api/v1/auth/login", new { user.Email, Password = TestPassword });
        using var secondLogin = await Post(second, "/api/v1/auth/login", new { user.Email, Password = TestPassword });
        var tokens = await Task.WhenAll(Csrf(first), Csrf(second));
        var responses = await Task.WhenAll(Post(first, AcceptancePath(invite), new { }, tokens[0]), Post(second, AcceptancePath(invite), new { }, tokens[1]));
        foreach (var response in responses) { using (response) Assert.Equal(HttpStatusCode.NoContent, response.StatusCode); }
        await using var db = DatabaseFixture.Admin();
        Assert.Equal(1, await db.Memberships.CountAsync(item => item.TenantId == invite.TenantId && item.UserId == user.Id));
        Assert.Equal(1, await db.AuditEntries.CountAsync(item => item.ResourceId == invite.Id.ToString() && item.Action == "access.invitation_accepted"));
    }

    [PostgresFact]
    public async Task Audit_failure_rolls_back_acceptance_membership_and_scopes()
    {
        using var factory = Factory().WithWebHostBuilder(builder => builder.ConfigureServices(services =>
        {
            services.RemoveAll<IAuditWriter>();
            services.AddScoped<IAuditWriter, UnavailableAuditWriter>();
        }));
        using var client = Client(factory);
        var user = await CreateUser(factory);
        var invite = await Invite(user.Email!);
        using var login = await Post(client, "/api/v1/auth/login", new { user.Email, Password = TestPassword });
        await Assert.ThrowsAsync<InvalidOperationException>(() => Post(client, AcceptancePath(invite), new { }));
        await using var db = DatabaseFixture.Admin();
        Assert.False(await db.Memberships.AnyAsync(item => item.TenantId == invite.TenantId && item.UserId == user.Id));
        Assert.False(await db.MembershipUnits.AnyAsync(item => item.TenantId == invite.TenantId && item.UserId == user.Id));
        Assert.Null((await db.AccessInvitations.SingleAsync(item => item.Id == invite.Id)).AcceptedAt);
    }

    private sealed class UnavailableAuditWriter : IAuditWriter
    {
        public Task WriteAsync(AuditEntry entry, CancellationToken cancellationToken) => throw new InvalidOperationException("Falha fictícia na auditoria.");
    }
}
