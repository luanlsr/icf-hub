using IcfHub.Api;
using IcfHub.Application;
using IcfHub.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;

namespace IcfHub.Api.Tests;

public sealed class TenantRequestFilterTests
{
    private readonly Guid tenant = Guid.NewGuid();
    private readonly Guid user = Guid.NewGuid();

    [Fact]
    public async Task Anonymous_request_is_rejected_before_opening_transaction()
    {
        var scope = new RecordingScope();
        var context = Context(tenant);
        var filter = Filter(scope, authenticated: false);
        await filter.OnActionExecutionAsync(context, () => throw new Exception("Ação não deveria executar."));
        Assert.IsType<UnauthorizedResult>(context.Result);
        Assert.False(scope.Begun);
    }

    [Theory]
    [InlineData("other-tenant")]
    [InlineData("other-user")]
    [InlineData("suspended")]
    [InlineData("missing")]
    public async Task Invalid_membership_cannot_execute_action_and_discards_lookup_transaction(string failure)
    {
        var membership = failure switch
        {
            "other-tenant" => new Membership(Guid.NewGuid(), user, MembershipRole.Administrator),
            "other-user" => new Membership(tenant, Guid.NewGuid(), MembershipRole.Administrator),
            "suspended" => new Membership(tenant, user, MembershipRole.Administrator, MembershipStatus.Suspended),
            _ => null
        };
        var scope = new RecordingScope();
        var context = Context(tenant);
        var filter = Filter(scope, membership: membership);
        await filter.OnActionExecutionAsync(context, () => throw new Exception("Ação não deveria executar."));
        Assert.Equal(403, Assert.IsType<StatusCodeResult>(context.Result).StatusCode);
        Assert.True(scope.Begun);
        Assert.False(scope.Committed);
        Assert.True(scope.Disposed);
    }

    [Fact]
    public async Task Authorized_route_controls_context_even_with_conflicting_header()
    {
        var scope = new RecordingScope();
        var context = Context(tenant);
        context.HttpContext.Request.Headers["X-Tenant-Id"] = Guid.NewGuid().ToString();
        var filter = Filter(scope, membership: new Membership(tenant, user, MembershipRole.Administrator));
        await filter.OnActionExecutionAsync(context, () => Task.FromResult(Executed(context, new NoContentResult())));
        Assert.Equal(tenant, scope.TenantId);
        Assert.Equal(user, scope.UserId);
        Assert.True(scope.Committed);
        Assert.True(scope.Disposed);
    }

    [Fact]
    public async Task Bad_request_rolls_back_the_whole_scope()
    {
        var scope = new RecordingScope();
        var context = Context(tenant);
        var filter = Filter(scope, membership: new Membership(tenant, user, MembershipRole.Administrator));
        await filter.OnActionExecutionAsync(context, () => Task.FromResult(Executed(context, new BadRequestResult())));
        Assert.True(scope.Begun);
        Assert.False(scope.Committed);
        Assert.True(scope.Disposed);
    }

    [Fact]
    public async Task Unhandled_audit_failure_does_not_commit_business_changes()
    {
        var scope = new RecordingScope();
        var context = Context(tenant);
        var filter = Filter(scope, membership: new Membership(tenant, user, MembershipRole.Administrator));
        await Assert.ThrowsAsync<InvalidOperationException>(() => filter.OnActionExecutionAsync(context,
            () => throw new InvalidOperationException("Falha de persistência da auditoria.")));
        Assert.False(scope.Committed);
        Assert.True(scope.Disposed);
    }

    [Fact]
    public async Task Captured_action_exception_rolls_back()
    {
        var scope = new RecordingScope();
        var context = Context(tenant);
        var filter = Filter(scope, membership: new Membership(tenant, user, MembershipRole.Administrator));
        var result = Executed(context, new NoContentResult());
        result.Exception = new InvalidOperationException("Falha capturada pelo MVC.");
        await filter.OnActionExecutionAsync(context, () => Task.FromResult(result));
        Assert.False(scope.Committed);
        Assert.True(scope.Disposed);
    }

    [Fact]
    public async Task Tenant_bootstrap_still_uses_authenticated_transaction()
    {
        var scope = new RecordingScope();
        var context = Context(null);
        var filter = Filter(scope);
        await filter.OnActionExecutionAsync(context, () => Task.FromResult(Executed(context, new StatusCodeResult(201))));
        Assert.Null(scope.TenantId);
        Assert.Equal(user, scope.UserId);
        Assert.True(scope.Committed);
    }

    private TenantRequestFilter Filter(RecordingScope scope, bool authenticated = true, Membership? membership = null) =>
        new(new TestUser(user, authenticated), new AccessService(new TestRepository(membership)), scope);

    private static ActionExecutingContext Context(Guid? tenantId)
    {
        var route = new RouteData();
        if (tenantId.HasValue) route.Values["tenantId"] = tenantId.Value.ToString();
        var action = new ActionContext(new DefaultHttpContext(), route, new ActionDescriptor(), new ModelStateDictionary());
        return new ActionExecutingContext(action, new List<IFilterMetadata>(), new Dictionary<string, object?>(), new object());
    }

    private static ActionExecutedContext Executed(ActionExecutingContext context, IActionResult result) =>
        new(context, context.Filters, context.Controller) { Result = result };

    private sealed record TestUser(Guid UserId, bool IsAuthenticated) : ICurrentUserContext;

    private sealed class TestRepository(Membership? membership) : IAccessRepository
    {
        // Intentionally returns mismatched records too: the application must validate ownership.
        public Task<Membership?> FindMembershipAsync(Guid tenantId, Guid userId, CancellationToken token) => Task.FromResult(membership);
        public Task<Tenant?> FindTenantAsync(Guid tenantId, CancellationToken token) => Task.FromResult<Tenant?>(null);
        public Task AddTenantAsync(Tenant tenant, UserAccount owner, CancellationToken token) => Task.CompletedTask;
        public Task SaveChangesAsync(CancellationToken token) => Task.CompletedTask;
    }

    private sealed class RecordingScope : IRequestDataScope
    {
        public bool Begun { get; private set; }
        public bool Committed { get; private set; }
        public bool Disposed { get; private set; }
        public Guid? TenantId { get; private set; }
        public Guid UserId { get; private set; }
        public Task BeginAsync(Guid? tenantId, Guid userId, CancellationToken token)
        {
            Begun = true;
            TenantId = tenantId;
            UserId = userId;
            return Task.CompletedTask;
        }
        public Task CommitAsync(CancellationToken token) { Committed = true; return Task.CompletedTask; }
        public ValueTask DisposeAsync() { Disposed = true; return ValueTask.CompletedTask; }
    }
}
