namespace IcfHub.Api;

// Only the dedicated support read action validates staff membership and the grant instead of tenant membership.
[AttributeUsage(AttributeTargets.Method)]
public sealed class SupportReadAttribute : Attribute { }
