namespace IcfHub.Api;

// Actions using this attribute must resolve the iLimit portfolio scope before accessing tenant data.
[AttributeUsage(AttributeTargets.Method)]
public sealed class ManagementAccessAttribute : Attribute { }
