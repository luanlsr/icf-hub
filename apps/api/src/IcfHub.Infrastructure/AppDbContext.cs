using IcfHub.Domain;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Infrastructure;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<UserAccount> Users => Set<UserAccount>();
    public DbSet<Membership> Memberships => Set<Membership>();
    public DbSet<MembershipUnit> MembershipUnits => Set<MembershipUnit>();
    public DbSet<BusinessUnit> BusinessUnits => Set<BusinessUnit>();
    public DbSet<AccessInvitation> AccessInvitations => Set<AccessInvitation>();
    public DbSet<InvitationUnitScope> InvitationUnitScopes => Set<InvitationUnitScope>();
    public DbSet<SupportAccessGrant> SupportAccessGrants => Set<SupportAccessGrant>();
    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();
    public DbSet<ManagementOrganization> ManagementOrganizations => Set<ManagementOrganization>();
    public DbSet<StaffRole> StaffRoles => Set<StaffRole>();
    public DbSet<StaffMembership> StaffMemberships => Set<StaffMembership>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ManagementOrganization>(entity =>
        {
            entity.ToTable("organizations", "hub_management");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Slug).HasMaxLength(80);
            entity.Property(item => item.Name).HasMaxLength(160);
            entity.HasIndex(item => item.Slug).IsUnique();
        });
        modelBuilder.Entity<StaffRole>(entity =>
        {
            entity.ToTable("staff_roles", "hub_management");
            entity.HasKey(item => new { item.OrganizationId, item.Id });
            entity.Property(item => item.Code).HasMaxLength(80);
            entity.Property(item => item.Name).HasMaxLength(120);
            entity.HasIndex(item => new { item.OrganizationId, item.Code }).IsUnique();
            entity.HasOne<ManagementOrganization>().WithMany()
                .HasForeignKey(item => item.OrganizationId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<StaffMembership>(entity =>
        {
            entity.ToTable("staff_memberships", "hub_management");
            entity.HasKey(item => new { item.OrganizationId, item.UserId });
            entity.Property(item => item.Status).HasConversion<string>().HasMaxLength(32);
            entity.HasIndex(item => item.UserId);
            entity.HasOne<StaffRole>().WithMany()
                .HasForeignKey(item => new { item.OrganizationId, item.RoleId }).OnDelete(DeleteBehavior.Restrict);
        });
        BusinessDomainMapping.Configure(modelBuilder);

        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.ToTable("tenants");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Name).HasMaxLength(160).IsRequired();
            entity.Property(item => item.Sector).HasMaxLength(120).IsRequired();
            entity.Property(item => item.Objective).HasMaxLength(500);
            entity.Property(item => item.SetupRevision).IsConcurrencyToken();
        });

        modelBuilder.Entity<UserAccount>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Email).HasMaxLength(320).IsRequired();
            entity.HasIndex(item => item.Email).IsUnique();
            entity.Property(item => item.DisplayName).HasMaxLength(160).IsRequired();
        });

        modelBuilder.Entity<Membership>(entity =>
        {
            entity.ToTable("memberships");
            entity.HasKey(item => new { item.TenantId, item.UserId });
            entity.Property(item => item.Role).HasConversion<string>().HasMaxLength(32);
            entity.Property(item => item.Status).HasConversion<string>().HasMaxLength(32);
            entity.HasIndex(item => new { item.UserId, item.Status });
            entity.HasMany(item => item.UnitScopes).WithOne()
                .HasForeignKey(item => new { item.TenantId, item.UserId });
        });

        modelBuilder.Entity<BusinessUnit>(entity =>
        {
            entity.ToTable("business_units");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Name).HasMaxLength(120).IsRequired();
            entity.Property(item => item.Location).HasMaxLength(160).IsRequired();
            entity.Property(item => item.Owner).HasMaxLength(160).IsRequired();
            entity.HasIndex(item => new { item.TenantId, item.Name }).IsUnique();
            entity.HasAlternateKey(item => new { item.TenantId, item.Id });
        });

        modelBuilder.Entity<MembershipUnit>(entity =>
        {
            entity.ToTable("membership_units");
            entity.HasKey(item => new { item.TenantId, item.UserId, item.UnitId });
            entity.HasIndex(item => new { item.TenantId, item.UnitId });
            entity.HasOne<BusinessUnit>().WithMany()
                .HasForeignKey(item => new { item.TenantId, item.UnitId })
                .HasPrincipalKey(item => new { item.TenantId, item.Id });
        });

        modelBuilder.Entity<AccessInvitation>(entity =>
        {
            entity.ToTable("access_invitations");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Email).HasMaxLength(320).IsRequired();
            entity.Property(item => item.Role).HasConversion<string>().HasMaxLength(32);
            entity.Property(item => item.RevocationReason).HasMaxLength(1000);
            entity.HasIndex(item => new { item.TenantId, item.Email });
            entity.HasAlternateKey(item => new { item.TenantId, item.Id });
            entity.HasMany(item => item.UnitScopes).WithOne()
                .HasForeignKey(item => new { item.TenantId, item.InvitationId })
                .HasPrincipalKey(item => new { item.TenantId, item.Id });
        });

        modelBuilder.Entity<InvitationUnitScope>(entity =>
        {
            entity.ToTable("invitation_unit_scopes");
            entity.HasKey(item => new { item.InvitationId, item.UnitId });
            entity.HasIndex(item => new { item.TenantId, item.UnitId });
            entity.HasOne<BusinessUnit>().WithMany()
                .HasForeignKey(item => new { item.TenantId, item.UnitId })
                .HasPrincipalKey(item => new { item.TenantId, item.Id });
        });

        modelBuilder.Entity<SupportAccessGrant>(entity =>
        {
            entity.ToTable("support_access_grants");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Reason).HasMaxLength(1000).IsRequired();
            entity.Property(item => item.Scope).HasMaxLength(500).IsRequired();
            entity.HasIndex(item => new { item.TenantId, item.ExpiresAt });
        });

        modelBuilder.Entity<AuditEntry>(entity =>
        {
            entity.ToTable("audit_entries");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Action).HasMaxLength(120).IsRequired();
            entity.Property(item => item.ResourceType).HasMaxLength(120).IsRequired();
            entity.Property(item => item.ResourceId).HasMaxLength(120);
            entity.Property(item => item.IpAddress).HasMaxLength(64);
            entity.Property(item => item.UserAgent).HasMaxLength(1000);
            entity.Property(item => item.TraceId).HasMaxLength(128);
            entity.Property(item => item.MetadataJson).HasMaxLength(4000);
            entity.HasIndex(item => new { item.TenantId, item.CreatedAt });
            entity.HasIndex(item => new { item.ActorUserId, item.CreatedAt });
        });
    }
}

public sealed class EfAccessRepository(AppDbContext db) : IcfHub.Application.IAccessRepository
{
    public Task<Membership?> FindMembershipAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken) =>
        db.Memberships.AsNoTracking().Include(item => item.UnitScopes).SingleOrDefaultAsync(item => item.TenantId == tenantId && item.UserId == userId, cancellationToken);

    public Task<Tenant?> FindTenantAsync(Guid tenantId, CancellationToken cancellationToken) =>
        db.Tenants.SingleOrDefaultAsync(item => item.Id == tenantId, cancellationToken);

    public async Task AddTenantAsync(Tenant tenant, UserAccount owner, CancellationToken cancellationToken)
    {
        if (db.Database.CurrentTransaction is null)
            throw new InvalidOperationException("A criação da empresa exige uma transação de requisição.");
        // Tenant ID is generated by AccessService, never accepted from the request body.
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT set_config('app.tenant_id', {tenant.Id.ToString()}, true)", cancellationToken);
        if (!await db.Users.AnyAsync(item => item.Id == owner.Id, cancellationToken))
            await db.Users.AddAsync(owner, cancellationToken);
        await db.Tenants.AddAsync(tenant, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}

public sealed class EfAuditWriter(AppDbContext db) : IcfHub.Application.IAuditWriter
{
    public async Task WriteAsync(AuditEntry entry, CancellationToken cancellationToken)
    {
        db.AuditEntries.Add(entry);
        await db.SaveChangesAsync(cancellationToken);
    }
}
