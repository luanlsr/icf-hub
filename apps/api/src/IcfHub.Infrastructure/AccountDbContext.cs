using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace IcfHub.Infrastructure;

public sealed class HubIdentityUser : IdentityUser<Guid>
{
    public HubIdentityUser() => Id = Guid.NewGuid();
}

// Separate schema and migration history: never mix password hashes into domain users.
public sealed class AccountDbContext(DbContextOptions<AccountDbContext> options)
    : IdentityDbContext<HubIdentityUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<AccountEmailMessage> AccountEmailMessages => Set<AccountEmailMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema("identity");
        builder.Entity<AccountEmailMessage>(entity =>
        {
            entity.ToTable("AccountEmailMessages");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Purpose).HasMaxLength(64).IsRequired();
            entity.Property(item => item.ProtectedToken).HasMaxLength(8192).IsRequired();
            entity.HasOne<HubIdentityUser>().WithMany().HasForeignKey(item => item.UserId);
            entity.HasIndex(item => new { item.UserId, item.Purpose });
        });
    }
}

public sealed class AccountDbContextFactory : IDesignTimeDbContextFactory<AccountDbContext>
{
    public AccountDbContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__IcfHubMigrations")
            ?? throw new InvalidOperationException("Defina ConnectionStrings__IcfHubMigrations para as migrations de identidade.");
        return new(new DbContextOptionsBuilder<AccountDbContext>()
            .UseNpgsql(connection, options => options.MigrationsHistoryTable("__EFMigrationsHistory", "identity")).Options);
    }
}
