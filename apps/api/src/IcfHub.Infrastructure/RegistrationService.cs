using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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

public sealed class RegistrationService(AccountDbContext db, UserManager<HubIdentityUser> users, IDataProtectionProvider protection)
{
    public const string MessageProtectionPurpose = "ICFHub.AccountEmail.Outbox.v1";

    public async Task<bool> RegisterAsync(string email, string password, CancellationToken cancellationToken)
    {
        var user = new HubIdentityUser { UserName = email.Trim(), Email = email.Trim() };
        foreach (var validator in users.PasswordValidators)
            if (!(await validator.ValidateAsync(users, user, password)).Succeeded) return false;
        // Keep the same public response for existing and newly registered addresses.
        if (await users.FindByEmailAsync(user.Email) is not null) return true;
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var result = await users.CreateAsync(user, password);
            if (!result.Succeeded)
                return result.Errors.All(error => error.Code is "DuplicateEmail" or "DuplicateUserName");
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
}
