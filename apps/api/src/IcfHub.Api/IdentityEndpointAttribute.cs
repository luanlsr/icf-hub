namespace IcfHub.Api;

// Only server-declared identity endpoints use AccountDbContext before tenant resolution.
[AttributeUsage(AttributeTargets.Class)]
public sealed class IdentityEndpointAttribute : Attribute { }
