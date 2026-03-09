using Microsoft.EntityFrameworkCore;
using TaskTrackingSystem.Domain.Entities;
using TaskTrackingSystem.Domain.Repositories;

namespace TaskTrackingSystem.Infrastructure.Persistence.Repositories;

public class UserTeamRepository : IUserTeamRepository
{
    private readonly ApplicationDbContext _context;

    public UserTeamRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsAsync(Guid userId, Guid teamId, CancellationToken cancellationToken = default)
    {
        return await _context.UserTeams
            .AnyAsync(ut => ut.UserId == userId && ut.TeamId == teamId, cancellationToken);
    }

    public async Task AddAsync(UserTeam userTeam, CancellationToken cancellationToken = default)
    {
        await _context.UserTeams.AddAsync(userTeam, cancellationToken);
    }

    public async Task<UserTeam?> GetAsync(Guid userId, Guid teamId, CancellationToken cancellationToken = default)
    {
        return await _context.UserTeams
            .FirstOrDefaultAsync(ut => ut.UserId == userId && ut.TeamId == teamId, cancellationToken);
    }

    public void Remove(UserTeam userTeam)
    {
        _context.UserTeams.Remove(userTeam);
    }

    public async Task<IReadOnlyList<Guid>> GetTeamIdsForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.UserTeams
            .Where(ut => ut.UserId == userId)
            .Select(ut => ut.TeamId)
            .ToListAsync(cancellationToken);
    }
}
