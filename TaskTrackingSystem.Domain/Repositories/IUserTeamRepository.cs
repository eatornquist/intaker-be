using TaskTrackingSystem.Domain.Entities;

namespace TaskTrackingSystem.Domain.Repositories;

public interface IUserTeamRepository
{
    Task<bool> ExistsAsync(Guid userId, Guid teamId, CancellationToken cancellationToken = default);
    Task AddAsync(UserTeam userTeam, CancellationToken cancellationToken = default);
    Task<UserTeam?> GetAsync(Guid userId, Guid teamId, CancellationToken cancellationToken = default);
    void Remove(UserTeam userTeam);
    Task<IReadOnlyList<Guid>> GetTeamIdsForUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
