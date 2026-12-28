using System.Net;
using System.Text.Json;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IcfHub.Api.Tests;

public sealed partial class IdentityHttpTests
{
    [PostgresFact]
    public async Task Development_mailbox_captures_usable_links_without_removing_queue_records()
    {
        var root = Directory.CreateTempSubdirectory("icfhub-account-mail-");
        var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.UseContentRoot(root.FullName);
            builder.UseSetting("ConnectionStrings:IcfHub", DatabaseFixture.RuntimeConnectionString);
            builder.UseSetting("AccountMail:LocalCapture", "true");
            builder.UseSetting("AccountMail:FrontendUrl", "http://localhost:3000");
            builder.ConfigureServices(services => services.AddDataProtection().UseEphemeralDataProtectionProvider());
        });
        try
        {
            using var client = Client(factory);
            var email = $"{Guid.NewGuid():N}@example.test";
            using var registration = await Post(client, "/api/v1/auth/register", new { email, password = TestPassword });
            Assert.Equal(HttpStatusCode.Accepted, registration.StatusCode);

            await using var scope = factory.Services.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<AccountDbContext>();
            var user = await db.Users.AsNoTracking().SingleAsync(user => user.Email == email);
            var confirmation = await ReadLocalLinkAsync(db, root.FullName, user.Id, email, "confirm-email", "confirmar-email");
            using var confirmed = await Post(client, "/api/v1/auth/confirm-email", new { userId = user.Id, token = confirmation });
            Assert.Equal(HttpStatusCode.NoContent, confirmed.StatusCode);

            using var recovery = await Post(client, "/api/v1/auth/forgot-password", new { email });
            Assert.Equal(HttpStatusCode.Accepted, recovery.StatusCode);
            var reset = await ReadLocalLinkAsync(db, root.FullName, user.Id, email, "reset-password", "redefinir-senha");
            var password = "Ficticio!Password-91212";
            using var changed = await Post(client, "/api/v1/auth/reset-password", new { userId = user.Id, token = reset, password });
            Assert.Equal(HttpStatusCode.NoContent, changed.StatusCode);
            using var login = await Post(client, "/api/v1/auth/login", new { email, password });
            Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);
            Assert.Equal(2, await db.AccountEmailMessages.CountAsync(message => message.UserId == user.Id));
        }
        finally
        {
            await factory.DisposeAsync();
            root.Delete(recursive: true);
        }
    }

    private static async Task<string> ReadLocalLinkAsync(AccountDbContext db, string root, Guid userId, string email,
        string purpose, string route)
    {
        var message = await db.AccountEmailMessages.AsNoTracking()
            .SingleAsync(item => item.UserId == userId && item.Purpose == purpose);
        var path = Path.Combine(root, ".account-mail", $"{message.Id:N}.json");
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while (!File.Exists(path))
            await Task.Delay(100, deadline.Token);

        string content;
        while (true)
        {
            try { content = await File.ReadAllTextAsync(path, deadline.Token); break; }
            catch (IOException) when (!deadline.IsCancellationRequested) { await Task.Delay(100, deadline.Token); }
        }
        using var capture = JsonDocument.Parse(content);
        Assert.Equal(email, capture.RootElement.GetProperty("email").GetString());
        var link = new Uri(capture.RootElement.GetProperty("link").GetString()!);
        Assert.Equal("http://localhost:3000/login", link.GetLeftPart(UriPartial.Path));
        Assert.Empty(link.Query);
        var fragment = link.Fragment.Split('?', 2);
        Assert.Equal($"#{route}", fragment[0]);
        var parameters = QueryHelpers.ParseQuery(fragment[1]);
        Assert.Equal(userId.ToString(), parameters["userId"].ToString());
        return parameters["token"].ToString();
    }
}

public sealed class AccountMailConfigurationTests
{
    [Fact]
    public async Task Production_ignores_the_development_mailbox_configuration()
    {
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production");
            builder.UseSetting("ConnectionStrings:IcfHub", "Host=localhost;Database=unused");
            builder.UseSetting("AccountMail:LocalCapture", "true");
            builder.UseSetting("AccountMail:FrontendUrl", "invalid");
        });
        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/health/live");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
