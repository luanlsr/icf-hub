using IcfHub.Domain;

namespace IcfHub.Application;

public sealed record AuditRequestContext(string? IpAddress, string? UserAgent, string? TraceId);

public interface IAuditWriter
{
    Task WriteAsync(AuditEntry entry, CancellationToken cancellationToken);
}

public sealed class AuditService(IAuditWriter writer)
{
    public Task RecordAsync(Guid tenantId, Guid actorUserId, string action, string resourceType,
        string? resourceId, AuditRequestContext context, string? metadataJson, CancellationToken cancellationToken) =>
        writer.WriteAsync(new AuditEntry(Guid.NewGuid(), tenantId, actorUserId, action, resourceType,
            resourceId, context.IpAddress, context.UserAgent, context.TraceId, metadataJson), cancellationToken);
}
