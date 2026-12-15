namespace IcfHub.Api;

// Server-owned marker: only acceptance validates invitation instead of existing membership.
[AttributeUsage(AttributeTargets.Method)]
public sealed class InvitationAcceptanceAttribute : Attribute { }
