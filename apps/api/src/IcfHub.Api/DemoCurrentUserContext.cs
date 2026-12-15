using IcfHub.Application;
using System.Security.Claims;

namespace IcfHub.Api;

public sealed class DemoCurrentUserContext(IHttpContextAccessor accessor, IHostEnvironment environment) : ICurrentUserContext
{
    private static readonly Guid DefaultUser = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public Guid UserId
    {
        get
        {
            var principal = accessor.HttpContext?.User;
            var claimValue = principal?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? principal?.FindFirstValue("sub");
            if (principal?.Identity?.IsAuthenticated == true && Guid.TryParse(claimValue, out var authenticatedUserId)) return authenticatedUserId;
            if (!environment.IsDevelopment()) return Guid.Empty;
            var value = accessor.HttpContext?.Request.Headers["X-Demo-User-Id"].FirstOrDefault();
            return Guid.TryParse(value, out var userId) ? userId : DefaultUser;
        }
    }

    public bool IsAuthenticated => UserId != Guid.Empty &&
        (environment.IsDevelopment() || accessor.HttpContext?.User.Identity?.IsAuthenticated == true);
}
