using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Tests;

[Trait("Category", "PostgresIntegration")]
[Collection("Postgres")]
public sealed partial class IdentityHttpTests(PostgresFixture fixture)
{
    private PostgresFixture DatabaseFixture => fixture;
    private const string TestPassword = "Ficticio!Password-9284";

    private WebApplicationFactory<Program> Factory() => new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
    {
        builder.UseEnvironment("Production");
        builder.UseSetting("ConnectionStrings:IcfHub", fixture.RuntimeConnectionString);
        builder.ConfigureServices(services => services.AddDataProtection().UseEphemeralDataProtectionProvider());
    });

    private static HttpClient Client(WebApplicationFactory<Program> factory) => factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false, HandleCookies = true
    });

    private static async Task<HubIdentityUser> CreateUser(WebApplicationFactory<Program> factory, bool confirmed = true)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var manager = scope.ServiceProvider.GetRequiredService<UserManager<HubIdentityUser>>();
        var email = $"{Guid.NewGuid():N}@example.test";
        var user = new HubIdentityUser { UserName = email, Email = email, EmailConfirmed = confirmed };
        var result = await manager.CreateAsync(user, TestPassword);
        Assert.True(result.Succeeded, string.Join(';', result.Errors.Select(error => error.Code)));
        Assert.NotEqual(TestPassword, user.PasswordHash);
        return user;
    }

    private static async Task<string> Csrf(HttpClient client)
    {
        using var response = await client.GetAsync("/api/v1/auth/csrf");
        response.EnsureSuccessStatusCode();
        var payload = await response.Content.ReadFromJsonAsync<JsonElement>();
        return payload.GetProperty("token").GetString()!;
    }

    private static async Task<HttpResponseMessage> Post(HttpClient client, string path, object body, string? token = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(body) };
        request.Headers.Add("X-CSRF-TOKEN", token ?? await Csrf(client));
        return await client.SendAsync(request);
    }

    private static async Task<string> RecoveryToken(WebApplicationFactory<Program> factory, Guid userId)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var message = await scope.ServiceProvider.GetRequiredService<AccountDbContext>().AccountEmailMessages
            .SingleAsync(item => item.UserId == userId && item.Purpose == "reset-password");
        var token = scope.ServiceProvider.GetRequiredService<IDataProtectionProvider>()
            .CreateProtector(RegistrationService.MessageProtectionPurpose).Unprotect(message.ProtectedToken);
        Assert.NotEqual(token, message.ProtectedToken);
        return token;
    }

    [PostgresFact]
    public async Task Password_reset_changes_password_rejects_replay_and_revokes_previous_session()
    {
        using var factory = Factory();
        using var oldSession = Client(factory);
        using var recoveryClient = Client(factory);
        var user = await CreateUser(factory);
        using var login = await Post(oldSession, "/api/v1/auth/login", new { user.Email, Password = TestPassword });
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);
        using var requested = await Post(recoveryClient, "/api/v1/auth/forgot-password", new { user.Email });
        Assert.Equal(HttpStatusCode.Accepted, requested.StatusCode);
        var token = await RecoveryToken(factory, user.Id);
        Assert.DoesNotContain(token, await requested.Content.ReadAsStringAsync());
        const string changed = "Nova!Senha-Ficticia9284";
        using var reset = await Post(recoveryClient, "/api/v1/auth/reset-password", new { UserId = user.Id, Token = token, Password = changed });
        Assert.Equal(HttpStatusCode.NoContent, reset.StatusCode);
        using var revoked = await oldSession.GetAsync("/api/v1/auth/session");
        Assert.Equal(HttpStatusCode.Unauthorized, revoked.StatusCode);
        using var replay = await Post(recoveryClient, "/api/v1/auth/reset-password", new { UserId = user.Id, Token = token, Password = TestPassword });
        Assert.Equal(HttpStatusCode.BadRequest, replay.StatusCode);
        using var previousPassword = await Post(recoveryClient, "/api/v1/auth/login", new { user.Email, Password = TestPassword });
        Assert.Equal(HttpStatusCode.Unauthorized, previousPassword.StatusCode);
        using var nextLogin = await Post(recoveryClient, "/api/v1/auth/login", new { user.Email, Password = changed });
        Assert.Equal(HttpStatusCode.NoContent, nextLogin.StatusCode);
    }

    [PostgresFact]
    public async Task Forgot_password_does_not_disclose_unknown_or_unconfirmed_accounts()
    {
        using var factory = Factory();
        using var client = Client(factory);
        var confirmed = await CreateUser(factory);
        var pending = await CreateUser(factory, confirmed: false);
        using var known = await Post(client, "/api/v1/auth/forgot-password", new { confirmed.Email });
        using var unknown = await Post(client, "/api/v1/auth/forgot-password", new { Email = "absent@example.test" });
        using var unconfirmed = await Post(client, "/api/v1/auth/forgot-password", new { pending.Email });
        Assert.Equal(HttpStatusCode.Accepted, known.StatusCode);
        Assert.Equal(known.StatusCode, unknown.StatusCode);
        Assert.Equal(known.StatusCode, unconfirmed.StatusCode);
        Assert.Equal(await known.Content.ReadAsStringAsync(), await unknown.Content.ReadAsStringAsync());
        Assert.Equal(await known.Content.ReadAsStringAsync(), await unconfirmed.Content.ReadAsStringAsync());
        await using var scope = factory.Services.CreateAsyncScope();
        Assert.False(await scope.ServiceProvider.GetRequiredService<AccountDbContext>().AccountEmailMessages.AnyAsync(item => item.UserId == pending.Id));
    }

    [PostgresFact]
    public async Task Invalid_swapped_or_expired_reset_tokens_cannot_change_password()
    {
        using var factory = Factory();
        using var client = Client(factory);
        var user = await CreateUser(factory);
        var other = await CreateUser(factory);
        using var requested = await Post(client, "/api/v1/auth/forgot-password", new { user.Email });
        var token = await RecoveryToken(factory, user.Id);
        using var forged = await Post(client, "/api/v1/auth/reset-password", new { UserId = user.Id, Token = "forged", Password = TestPassword });
        using var swapped = await Post(client, "/api/v1/auth/reset-password", new { UserId = other.Id, Token = token, Password = TestPassword });
        Assert.Equal(HttpStatusCode.BadRequest, forged.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, swapped.StatusCode);
        await using var scope = factory.Services.CreateAsyncScope();
        var options = scope.ServiceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<DataProtectionTokenProviderOptions>>();
        options.Value.TokenLifespan = TimeSpan.FromTicks(-1); // Expire the provider token without sleeping.
        using var expired = await Post(client, "/api/v1/auth/reset-password", new { UserId = user.Id, Token = token, Password = TestPassword });
        Assert.Equal(HttpStatusCode.BadRequest, expired.StatusCode);
    }

    [PostgresFact]
    public async Task Weak_password_or_missing_csrf_does_not_consume_a_valid_reset_token()
    {
        using var factory = Factory();
        using var client = Client(factory);
        var user = await CreateUser(factory);
        using var requested = await Post(client, "/api/v1/auth/forgot-password", new { user.Email });
        var token = await RecoveryToken(factory, user.Id);
        using var missing = await client.PostAsJsonAsync("/api/v1/auth/reset-password", new { UserId = user.Id, Token = token, Password = TestPassword });
        using var weak = await Post(client, "/api/v1/auth/reset-password", new { UserId = user.Id, Token = token, Password = "weak" });
        Assert.Equal(HttpStatusCode.BadRequest, missing.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, weak.StatusCode);
        using var valid = await Post(client, "/api/v1/auth/reset-password", new { UserId = user.Id, Token = token, Password = "Outra!SenhaFicticia9284" });
        Assert.Equal(HttpStatusCode.NoContent, valid.StatusCode);
    }

    [PostgresFact]
    public async Task Registration_confirmation_and_login_form_a_complete_backend_flow()
    {
        using var factory = Factory();
        using var client = Client(factory);
        var email = $"{Guid.NewGuid():N}@example.test";
        using var register = await Post(client, "/api/v1/auth/register", new { Email = email, Password = TestPassword });
        Assert.Equal(HttpStatusCode.Accepted, register.StatusCode);
        var responseBody = await register.Content.ReadAsStringAsync();
        await using var scope = factory.Services.CreateAsyncScope();
        var manager = scope.ServiceProvider.GetRequiredService<UserManager<HubIdentityUser>>();
        var user = (await manager.FindByEmailAsync(email))!;
        Assert.False(user.EmailConfirmed);
        var db = scope.ServiceProvider.GetRequiredService<AccountDbContext>();
        var message = await db.AccountEmailMessages.SingleAsync(item => item.UserId == user.Id);
        var token = scope.ServiceProvider.GetRequiredService<IDataProtectionProvider>()
            .CreateProtector(RegistrationService.MessageProtectionPurpose).Unprotect(message.ProtectedToken);
        Assert.NotEqual(token, message.ProtectedToken);
        Assert.DoesNotContain(token, responseBody);
        Assert.DoesNotContain(user.Id.ToString(), responseBody);
        using var blocked = await Post(client, "/api/v1/auth/login", new { Email = email, Password = TestPassword });
        Assert.Equal(HttpStatusCode.Unauthorized, blocked.StatusCode);
        using var confirm = await Post(client, "/api/v1/auth/confirm-email", new { UserId = user.Id, Token = token });
        Assert.Equal(HttpStatusCode.NoContent, confirm.StatusCode);
        using var replay = await Post(client, "/api/v1/auth/confirm-email", new { UserId = user.Id, Token = token });
        Assert.Equal(HttpStatusCode.BadRequest, replay.StatusCode);
        using var login = await Post(client, "/api/v1/auth/login", new { Email = email, Password = TestPassword });
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);
    }

    [PostgresFact]
    public async Task Duplicate_registration_has_same_response_without_duplicate_account_or_message()
    {
        using var factory = Factory();
        using var client = Client(factory);
        var email = $"{Guid.NewGuid():N}@example.test";
        using var first = await Post(client, "/api/v1/auth/register", new { Email = email, Password = TestPassword });
        using var second = await Post(client, "/api/v1/auth/register", new { Email = email.ToUpperInvariant(), Password = TestPassword });
        Assert.Equal(HttpStatusCode.Accepted, first.StatusCode);
        Assert.Equal(first.StatusCode, second.StatusCode);
        Assert.Equal(await first.Content.ReadAsStringAsync(), await second.Content.ReadAsStringAsync());
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AccountDbContext>();
        var user = await db.Users.SingleAsync(item => item.NormalizedEmail == email.ToUpperInvariant());
        Assert.Equal(1, await db.AccountEmailMessages.CountAsync(item => item.UserId == user.Id));
    }

    [PostgresFact]
    public async Task Expired_confirmation_can_be_renewed_once_without_changing_the_account_password()
    {
        using var factory = Factory();
        using var firstTab = Client(factory);
        using var secondTab = Client(factory);
        var email = $"{Guid.NewGuid():N}@example.test";
        const string otherPassword = "Diferente!Password-6821";
        using var first = await Post(firstTab, "/api/v1/auth/register", new { email, password = TestPassword });
        Assert.Equal(HttpStatusCode.Accepted, first.StatusCode);
        var genericResponse = await first.Content.ReadAsStringAsync();

        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AccountDbContext>();
        var account = await db.Users.AsNoTracking().SingleAsync(user => user.NormalizedEmail == email.ToUpperInvariant());
        var messages = db.AccountEmailMessages.Where(item => item.UserId == account.Id && item.Purpose == "confirm-email");
        var initial = await messages.AsNoTracking().SingleAsync();
        var lifetime = scope.ServiceProvider.GetRequiredService<IOptions<DataProtectionTokenProviderOptions>>().Value.TokenLifespan;
        var expiredAt = DateTimeOffset.UtcNow.Subtract(lifetime).AddMinutes(-1);
        Assert.Equal(1, await messages.ExecuteUpdateAsync(update => update.SetProperty(item => item.CreatedAt, expiredAt)));

        using var refused = await Post(firstTab, "/api/v1/auth/register", new { email, password = otherPassword });
        Assert.Equal(HttpStatusCode.Accepted, refused.StatusCode);
        Assert.Equal(genericResponse, await refused.Content.ReadAsStringAsync());
        Assert.Equal(1, await messages.CountAsync());

        var responses = await Task.WhenAll(
            Post(firstTab, "/api/v1/auth/register", new { email, password = TestPassword }),
            Post(secondTab, "/api/v1/auth/register", new { email = email.ToUpperInvariant(), password = TestPassword }));
        foreach (var response in responses)
        {
            using (response)
            {
                Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
                Assert.Equal(genericResponse, await response.Content.ReadAsStringAsync());
            }
        }

        Assert.Equal(2, await messages.CountAsync());
        var renewal = await messages.AsNoTracking().SingleAsync(item => item.Id != initial.Id);
        var token = scope.ServiceProvider.GetRequiredService<IDataProtectionProvider>()
            .CreateProtector(RegistrationService.MessageProtectionPurpose).Unprotect(renewal.ProtectedToken);
        using var confirmation = await Post(firstTab, "/api/v1/auth/confirm-email", new { userId = account.Id, token });
        Assert.Equal(HttpStatusCode.NoContent, confirmation.StatusCode);
        using var login = await Post(firstTab, "/api/v1/auth/login", new { email, password = TestPassword });
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);
    }

    [PostgresFact]
    public async Task Forged_or_other_account_confirmation_token_does_not_confirm_email()
    {
        using var factory = Factory();
        using var client = Client(factory);
        var first = await CreateUser(factory, confirmed: false);
        var other = await CreateUser(factory, confirmed: false);
        await using var scope = factory.Services.CreateAsyncScope();
        var manager = scope.ServiceProvider.GetRequiredService<UserManager<HubIdentityUser>>();
        var token = await manager.GenerateEmailConfirmationTokenAsync(first);
        using var forged = await Post(client, "/api/v1/auth/confirm-email", new { UserId = first.Id, Token = "invalid" });
        using var swapped = await Post(client, "/api/v1/auth/confirm-email", new { UserId = other.Id, Token = token });
        Assert.Equal(HttpStatusCode.BadRequest, forged.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, swapped.StatusCode);
        Assert.False((await manager.FindByIdAsync(other.Id.ToString()))!.EmailConfirmed);
    }

    [PostgresFact]
    public async Task Missing_csrf_or_weak_password_does_not_create_account()
    {
        using var factory = Factory();
        using var client = Client(factory);
        var email = $"{Guid.NewGuid():N}@example.test";
        using var missing = await client.PostAsJsonAsync("/api/v1/auth/register", new { Email = email, Password = TestPassword });
        using var weak = await Post(client, "/api/v1/auth/register", new { Email = email, Password = "weak" });
        Assert.Equal(HttpStatusCode.BadRequest, missing.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, weak.StatusCode);
        await using var scope = factory.Services.CreateAsyncScope();
        Assert.Null(await scope.ServiceProvider.GetRequiredService<UserManager<HubIdentityUser>>().FindByEmailAsync(email));
    }

    [PostgresFact]
    public async Task Failure_to_protect_outbox_rolls_back_account_creation()
    {
        using var factory = Factory();
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AccountDbContext>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<HubIdentityUser>>();
        var email = $"{Guid.NewGuid():N}@example.test";
        var tokenOptions = scope.ServiceProvider.GetRequiredService<IOptions<DataProtectionTokenProviderOptions>>();
        var service = new RegistrationService(db, users, new UnavailableProtection(), tokenOptions);
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.RegisterAsync(email, TestPassword, default));
        await using var verify = factory.Services.CreateAsyncScope();
        Assert.Null(await verify.ServiceProvider.GetRequiredService<UserManager<HubIdentityUser>>().FindByEmailAsync(email));
    }

    private sealed class UnavailableProtection : IDataProtectionProvider
    {
        public IDataProtector CreateProtector(string purpose) => throw new InvalidOperationException("Falha fictícia de proteção.");
    }

    [PostgresFact]
    public async Task Login_rate_limit_returns_429_after_twenty_attempts()
    {
        using var factory = Factory();
        using var client = Client(factory);
        var token = await Csrf(client);
        for (var attempt = 0; attempt < 20; attempt++)
        {
            using var failed = await Post(client, "/api/v1/auth/login", new { Email = "missing@example.test", Password = TestPassword }, token);
            Assert.Equal(HttpStatusCode.Unauthorized, failed.StatusCode);
        }
        using var limited = await Post(client, "/api/v1/auth/login", new { Email = "missing@example.test", Password = TestPassword }, token);
        Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
    }

    [PostgresFact]
    public async Task Confirmed_account_logs_in_with_secure_cookie_and_logs_out()
    {
        using var factory = Factory();
        using var client = Client(factory);
        var user = await CreateUser(factory);
        using var login = await Post(client, "/api/v1/auth/login", new { user.Email, Password = TestPassword });
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);
        var cookie = Assert.Single(login.Headers.GetValues("Set-Cookie"), value => value.StartsWith("__Host-icfhub-session="));
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=lax", cookie, StringComparison.OrdinalIgnoreCase);
        using var session = await client.GetAsync("/api/v1/auth/session");
        Assert.Equal(HttpStatusCode.OK, session.StatusCode);
        var payload = await session.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(user.Id, payload.GetProperty("id").GetGuid());
        using var logout = await Post(client, "/api/v1/auth/logout", new { });
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        using var after = await client.GetAsync("/api/v1/auth/session");
        Assert.Equal(HttpStatusCode.Unauthorized, after.StatusCode);
    }

    [PostgresFact]
    public async Task Login_without_csrf_is_rejected_before_password_check()
    {
        using var factory = Factory();
        using var client = Client(factory);
        var user = await CreateUser(factory);
        using var response = await client.PostAsJsonAsync("/api/v1/auth/login", new { user.Email, Password = TestPassword });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var session = await client.GetAsync("/api/v1/auth/session");
        Assert.Equal(HttpStatusCode.Unauthorized, session.StatusCode);
    }

    [PostgresFact]
    public async Task Unconfirmed_email_cannot_create_session()
    {
        using var factory = Factory();
        using var client = Client(factory);
        var user = await CreateUser(factory, confirmed: false);
        using var response = await Post(client, "/api/v1/auth/login", new { user.Email, Password = TestPassword });
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        using var session = await client.GetAsync("/api/v1/auth/session");
        Assert.Equal(HttpStatusCode.Unauthorized, session.StatusCode);
    }

    [PostgresFact]
    public async Task Unknown_account_and_wrong_password_have_the_same_failure()
    {
        using var factory = Factory();
        using var client = Client(factory);
        var user = await CreateUser(factory);
        using var wrong = await Post(client, "/api/v1/auth/login", new { user.Email, Password = "Wrong!Password9284" });
        using var unknown = await Post(client, "/api/v1/auth/login", new { Email = "missing@example.test", Password = TestPassword });
        Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
        Assert.Equal(wrong.StatusCode, unknown.StatusCode);
        var wrongBody = await wrong.Content.ReadFromJsonAsync<JsonElement>();
        var unknownBody = await unknown.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(wrongBody.GetProperty("title").GetString(), unknownBody.GetProperty("title").GetString());
    }

    [PostgresFact]
    public async Task Repeated_bad_password_locks_account_even_when_next_password_is_correct()
    {
        using var factory = Factory();
        using var client = Client(factory);
        var user = await CreateUser(factory);
        for (var attempt = 0; attempt < 5; attempt++)
        {
            using var failed = await Post(client, "/api/v1/auth/login", new { user.Email, Password = "Wrong!Password9284" });
            Assert.Equal(HttpStatusCode.Unauthorized, failed.StatusCode);
        }
        using var correct = await Post(client, "/api/v1/auth/login", new { user.Email, Password = TestPassword });
        Assert.Equal(HttpStatusCode.Unauthorized, correct.StatusCode);
        await using var scope = factory.Services.CreateAsyncScope();
        var manager = scope.ServiceProvider.GetRequiredService<UserManager<HubIdentityUser>>();
        Assert.True(await manager.IsLockedOutAsync((await manager.FindByIdAsync(user.Id.ToString()))!));
    }

    [PostgresFact]
    public async Task Demo_header_is_not_an_authenticated_identity_in_account_endpoints()
    {
        using var factory = Factory();
        using var client = Client(factory);
        client.DefaultRequestHeaders.Add("X-Demo-User-Id", fixture.UserA.ToString());
        using var response = await client.GetAsync("/api/v1/auth/session");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Null(response.Headers.Location);
    }

    [PostgresFact]
    public async Task Authenticated_identity_without_membership_cannot_read_tenant()
    {
        using var factory = Factory();
        using var client = Client(factory);
        var user = await CreateUser(factory);
        using var login = await Post(client, "/api/v1/auth/login", new { user.Email, Password = TestPassword });
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);
        using var tenant = await client.GetAsync($"/api/v1/tenants/{fixture.TenantA}");
        Assert.Equal(HttpStatusCode.Forbidden, tenant.StatusCode);
    }

    [PostgresFact]
    public async Task Logout_with_forged_csrf_preserves_session()
    {
        using var factory = Factory();
        using var client = Client(factory);
        var user = await CreateUser(factory);
        using var login = await Post(client, "/api/v1/auth/login", new { user.Email, Password = TestPassword });
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);
        using var forged = await Post(client, "/api/v1/auth/logout", new { }, token: "forged-token");
        Assert.Equal(HttpStatusCode.BadRequest, forged.StatusCode);
        using var session = await client.GetAsync("/api/v1/auth/session");
        Assert.Equal(HttpStatusCode.OK, session.StatusCode);
    }
}
