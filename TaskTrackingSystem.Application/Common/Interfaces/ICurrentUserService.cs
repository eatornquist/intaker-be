namespace TaskTrackingSystem.Application.Common.Interfaces;

public interface ICurrentUserService
{
    Guid UserId { get; }
    bool IsAdmin { get; }
    Task<IReadOnlyList<Guid>> GetTeamIdsAsync(CancellationToken cancellationToken = default);
}
