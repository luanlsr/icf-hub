using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;

namespace IcfHub.Infrastructure;

public sealed class PasswordRecoveryService(AccountDbContext db, UserManager<HubIdentityUser> users,
    IDataProtectionProvider protection)
{
    public async Task RequestAsync(string email, CancellationToken cancellationToken)
    {
        var user = await users.FindByEmailAsync(email.Trim());
        if (user is null || !user.EmailConfirmed) return;
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var token = await users.GeneratePasswordResetTokenAsync(user);
        db.AccountEmailMessages.Add(new AccountEmailMessage
        {
            UserId = user.Id,
            Purpose = "reset-password",
            ProtectedToken = protection.CreateProtector(RegistrationService.MessageProtectionPurpose).Protect(token)
        });
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<bool> ResetAsync(Guid userId, string token, string newPassword)
    {
        var user = await users.FindByIdAsync(userId.ToString());
        if (user is null || !user.EmailConfirmed) return false;
        // Identity verifies the token/purpose and changes the security stamp atomically.
        return (await users.ResetPasswordAsync(user, token, newPassword)).Succeeded;
    }
}
