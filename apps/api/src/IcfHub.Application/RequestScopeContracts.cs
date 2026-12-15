namespace IcfHub.Application;

public interface IRequestDataScope : IAsyncDisposable
{
    Task BeginAsync(Guid? tenantId, Guid actorUserId, CancellationToken cancellationToken);
    Task CommitAsync(CancellationToken cancellationToken);
}
