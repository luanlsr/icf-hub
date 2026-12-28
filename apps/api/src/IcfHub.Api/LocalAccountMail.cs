using System.Text.Json;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace IcfHub.Api;

internal sealed class LocalAccountMail(Uri frontend, string directory)
{
    internal static Uri ParseFrontend(string? value)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) || !uri.IsLoopback ||
            uri.Scheme is not ("http" or "https") || uri.UserInfo.Length != 0 ||
            uri.AbsolutePath != "/" || uri.Query.Length != 0 || uri.Fragment.Length != 0)
            throw new InvalidOperationException("AccountMail:FrontendUrl deve ser uma origem HTTP(S) local.");
        return uri;
    }

    internal async Task CaptureAsync(Guid id, string email, string route, Guid userId, string token,
        CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, $"{id:N}.json");

        var fragment = QueryHelpers.AddQueryString(route, new Dictionary<string, string?>
        {
            ["userId"] = userId.ToString(),
            ["token"] = token
        });
        var link = new UriBuilder(new Uri(frontend, "/login")) { Fragment = fragment }.Uri.AbsoluteUri;
        var pending = Path.Combine(directory, $"{id:N}.{Guid.NewGuid():N}.tmp");
        try
        {
            await File.WriteAllTextAsync(pending, JsonSerializer.Serialize(new { email, link }), cancellationToken);
            File.Move(pending, path, overwrite: true);
        }
        finally
        {
            File.Delete(pending);
        }
    }

    internal bool HasCapture(Guid id) => File.Exists(Path.Combine(directory, $"{id:N}.json"));
}

internal sealed class LocalAccountMailWorker(IServiceScopeFactory scopes, LocalAccountMail mailbox,
    ILogger<LocalAccountMailWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
        do
        {
            try
            {
                await CapturePendingAsync(stoppingToken);
            }
            catch (Exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning("Não foi possível ler a fila local de e-mails. A leitura será repetida.");
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task CapturePendingAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var db = services.GetRequiredService<AccountDbContext>();
        var lifetime = services.GetRequiredService<IOptions<DataProtectionTokenProviderOptions>>().Value.TokenLifespan;
        var cutoff = DateTimeOffset.UtcNow.Subtract(lifetime);
        var messages = await db.AccountEmailMessages.AsNoTracking().Where(message => message.CreatedAt > cutoff)
            .OrderBy(message => message.CreatedAt).ToListAsync(cancellationToken);

        foreach (var message in messages)
        {
            if (mailbox.HasCapture(message.Id)) continue;
            try
            {
                await CaptureIfValidAsync(services, message, cancellationToken);
            }
            catch (Exception) when (!cancellationToken.IsCancellationRequested)
            {
                // Never include the exception, address or token in the log.
                logger.LogWarning("Não foi possível processar a mensagem local {MessageId}. A captura será repetida.", message.Id);
            }
        }
    }

    private async Task CaptureIfValidAsync(IServiceProvider services, AccountEmailMessage message,
        CancellationToken cancellationToken)
    {
        var users = services.GetRequiredService<UserManager<HubIdentityUser>>();
        var user = await users.FindByIdAsync(message.UserId.ToString());
        if (user?.Email is not { } email || !email.EndsWith(".test", StringComparison.OrdinalIgnoreCase)) return;

        var (route, provider, purpose) = message.Purpose switch
        {
            "confirm-email" when !user.EmailConfirmed => ("confirmar-email", users.Options.Tokens.EmailConfirmationTokenProvider, UserManager<HubIdentityUser>.ConfirmEmailTokenPurpose),
            "reset-password" when user.EmailConfirmed => ("redefinir-senha", users.Options.Tokens.PasswordResetTokenProvider, UserManager<HubIdentityUser>.ResetPasswordTokenPurpose),
            _ => (null, null, null)
        };
        if (route is null || provider is null || purpose is null) return;

        var protector = services.GetRequiredService<IDataProtectionProvider>()
            .CreateProtector(RegistrationService.MessageProtectionPurpose);
        var token = protector.Unprotect(message.ProtectedToken);
        if (await users.VerifyUserTokenAsync(user, provider, purpose, token))
            await mailbox.CaptureAsync(message.Id, email, route, user.Id, token, cancellationToken);
    }
}
