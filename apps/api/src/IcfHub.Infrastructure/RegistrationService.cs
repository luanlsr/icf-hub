using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;

namespace IcfHub.Infrastructure;

public sealed class AccountEmailMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string Purpose { get; set; } = "confirm-email";
    public string ProtectedToken { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class RegistrationService(AccountDbContext db, UserManager<HubIdentityUser> users,
    IDataProtectionProvider protection, IOptions<DataProtectionTokenProviderOptions> tokenOptions)
{
    public const string MessageProtectionPurpose = "ICFHub.AccountEmail.Outbox.v1";

    public async Task<bool> RegisterAsync(string email, string password, CancellationToken cancellationToken)
    {
        email = email.Trim();
        var candidate = new HubIdentityUser { UserName = email, Email = email };
        foreach (var validator in users.PasswordValidators)
            if (!(await validator.ValidateAsync(users, candidate, password)).Succeeded) return false;

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            // Serialize registration and renewal for the same normalized address across instances.
            var lockKey = $"registration:{users.NormalizeEmail(email)}";
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"SELECT pg_advisory_xact_lock(hashtextextended({lockKey}, 0))", cancellationToken);
            var user = await users.FindByEmailAsync(email);
            if (user is null)
            {
                var result = await users.CreateAsync(candidate, password);
                if (!result.Succeeded)
                    return result.Errors.All(error => error.Code is "DuplicateEmail" or "DuplicateUserName");
                user = candidate;
            }
            else if (!await CanRenewConfirmationAsync(user, password, cancellationToken))
            {
                return true;
            }

            var token = await users.GenerateEmailConfirmationTokenAsync(user);
            db.AccountEmailMessages.Add(new AccountEmailMessage
            {
                UserId = user.Id,
                ProtectedToken = protection.CreateProtector(MessageProtectionPurpose).Protect(token)
            });
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException error) when (error.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "UserNameIndex" })
        {
            return true; // Concurrent duplicate signup; uncommitted transaction is rolled back.
        }
    }

    private async Task<bool> CanRenewConfirmationAsync(HubIdentityUser user, string password,
        CancellationToken cancellationToken)
    {
        if (user.EmailConfirmed || await users.IsLockedOutAsync(user)) return false;
        var cutoff = DateTimeOffset.UtcNow.Subtract(tokenOptions.Value.TokenLifespan);
        var pending = await db.AccountEmailMessages.AnyAsync(message => message.UserId == user.Id &&
            message.Purpose == "confirm-email" && message.CreatedAt > cutoff, cancellationToken);
        // A repeated signup may renew the link for its original account without replacing its password.
        return !pending && await users.CheckPasswordAsync(user, password);
    }
}
