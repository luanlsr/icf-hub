using System.Security.Claims;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace IcfHub.Api;

public sealed class HubPrincipalFactory(UserManager<HubIdentityUser> users, RoleManager<IdentityRole<Guid>> roles,
    IOptions<IdentityOptions> options) : UserClaimsPrincipalFactory<HubIdentityUser, IdentityRole<Guid>>(users, roles, options)
{
    public const string ConfirmedEmailClaim = "icf:email-confirmed";
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(HubIdentityUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        identity.AddClaim(new Claim(ConfirmedEmailClaim, user.EmailConfirmed ? "true" : "false"));
        return identity;
    }
}
