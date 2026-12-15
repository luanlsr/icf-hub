using IcfHub.Application;
using IcfHub.Domain;

namespace IcfHub.Api.Tests;

public sealed class AccessPolicyTests
{
    [Fact]
    public async Task User_without_membership_in_requested_tenant_is_rejected()
    {
        var requestedTenant = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var repository = new TestAccessRepository
        {
            Membership = new Membership(Guid.NewGuid(), userId, MembershipRole.Administrator)
        };
        var service = new AccessService(repository);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.RequireMembershipAsync(requestedTenant, userId, CancellationToken.None));
    }

    [Fact]
    public void Suspended_membership_cannot_access_even_when_role_is_administrator()
    {
        var membership = new Membership(Guid.NewGuid(), Guid.NewGuid(), MembershipRole.Administrator, MembershipStatus.Suspended);

        Assert.False(AccessPolicy.CanManageTenant(membership));
        Assert.False(AccessPolicy.CanAccessUnit(membership, Guid.NewGuid()));
    }

    [Fact]
    public void Viewer_can_access_only_explicitly_scoped_unit()
    {
        var unit = Guid.NewGuid();
        var membership = new Membership(Guid.NewGuid(), Guid.NewGuid(), MembershipRole.Viewer);
        membership.UnitScopes.Add(new MembershipUnit(membership.TenantId, membership.UserId, unit));

        Assert.True(AccessPolicy.CanAccessUnit(membership, unit));
        Assert.False(AccessPolicy.CanAccessUnit(membership, Guid.NewGuid()));
    }

    private sealed class TestAccessRepository : IAccessRepository
    {
        public Membership? Membership { get; init; }

        public Task<Membership?> FindMembershipAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken)
        {
            var result = Membership is not null && Membership.TenantId == tenantId && Membership.UserId == userId
                ? Membership
                : null;
            return Task.FromResult(result);
        }

        public Task<Tenant?> FindTenantAsync(Guid tenantId, CancellationToken cancellationToken) =>
            Task.FromResult<Tenant?>(null);

        public Task AddTenantAsync(Tenant tenant, UserAccount owner, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
