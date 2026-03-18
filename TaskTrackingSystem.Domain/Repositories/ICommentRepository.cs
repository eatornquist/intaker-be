using TaskTrackingSystem.Domain.Entities;

namespace TaskTrackingSystem.Domain.Repositories;

public interface ICommentRepository : IRepository<Comment>
{
    Task<IReadOnlyList<Comment>> GetByTaskIdAsync(Guid taskId, CancellationToken cancellationToken = default);
    Task<Comment?> GetByIdWithAuthorAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Comment>> GetRepliesByParentIdAsync(Guid parentCommentId, CancellationToken cancellationToken = default);
    Task<IReadOnlyDictionary<Guid, int>> GetCommentCountsByTaskIdsAsync(IEnumerable<Guid> taskIds, CancellationToken cancellationToken = default);
}
