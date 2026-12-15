using IcfHub.Domain;

namespace IcfHub.Application;

public interface ICurrentUserContext
{
    Guid UserId { get; }
    bool IsAuthenticated { get; }
}

public interface IAccessRepository
{
    Task<Membership?> FindMembershipAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken);
    Task<Tenant?> FindTenantAsync(Guid tenantId, CancellationToken cancellationToken);
    Task AddTenantAsync(Tenant tenant, UserAccount owner, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}

public sealed class AccessService(IAccessRepository repository)
{
    public async Task<Tenant> CreateTenantAsync(Guid ownerId, string ownerEmail, string name, string sector, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("O nome da empresa é obrigatório.", nameof(name));
        if (string.IsNullOrWhiteSpace(sector)) throw new ArgumentException("O segmento da empresa é obrigatório.", nameof(sector));

        var owner = new UserAccount(ownerId, ownerEmail, "Administrador demonstrativo");
        var tenant = new Tenant(Guid.NewGuid(), name.Trim(), sector.Trim());
        tenant.Memberships.Add(new Membership(tenant.Id, owner.Id, MembershipRole.Owner));
        await repository.AddTenantAsync(tenant, owner, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return tenant;
    }

    public async Task<Membership> RequireMembershipAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken)
    {
        var membership = await repository.FindMembershipAsync(tenantId, userId, cancellationToken);
        if (membership is null || membership.TenantId != tenantId || membership.UserId != userId || membership.Status != MembershipStatus.Active)
            throw new UnauthorizedAccessException("O usuário não possui uma associação ativa com esta empresa.");
        return membership;
    }

    public async Task RequireTenantManagerAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken)
    {
        var membership = await RequireMembershipAsync(tenantId, userId, cancellationToken);
        if (!AccessPolicy.CanManageTenant(membership))
            throw new UnauthorizedAccessException("A operação exige uma role administrativa da empresa.");
    }

    public async Task RequireUnitAccessAsync(Guid tenantId, Guid userId, Guid unitId, CancellationToken cancellationToken)
    {
        var membership = await RequireMembershipAsync(tenantId, userId, cancellationToken);
        if (!AccessPolicy.CanAccessUnit(membership, unitId))
            throw new UnauthorizedAccessException("O usuário não possui escopo para esta filial.");
    }

    public Task<Tenant?> GetTenantAsync(Guid tenantId, CancellationToken cancellationToken) =>
        repository.FindTenantAsync(tenantId, cancellationToken);
}
