using Microsoft.EntityFrameworkCore;
using TaskTrackingSystem.Domain.Entities;
using TaskTrackingSystem.Domain.Repositories;

namespace TaskTrackingSystem.Infrastructure.Persistence.Repositories;

public class SprintRepository : Repository<Sprint>, ISprintRepository
{
    public SprintRepository(ApplicationDbContext context) : base(context) { }

    public override async Task<IReadOnlyList<Sprint>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(s => s.Tasks)
            .Include(s => s.Team)
            .OrderBy(s => s.StartDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Sprint>> GetByTeamIdAsync(Guid teamId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(s => s.Tasks)
            .Include(s => s.Team)
            .Where(s => s.TeamId == teamId)
            .OrderBy(s => s.StartDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Sprint>> GetByTeamIdsAsync(IReadOnlyList<Guid> teamIds, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(s => s.Tasks)
            .Include(s => s.Team)
            .Where(s => teamIds.Contains(s.TeamId))
            .OrderBy(s => s.StartDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Sprint?> GetWithTasksAsync(Guid sprintId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(s => s.Tasks)
                .ThenInclude(t => t.Assignee)
            .FirstOrDefaultAsync(s => s.Id == sprintId, cancellationToken);
    }

    public async Task<IReadOnlyList<Sprint>> GetLatestSprintsForTeamsNeedingAutoCreationAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        // Exclude teams that already have an active or future sprint.
        var teamIdsWithOngoingOrFutureSprint = await DbSet
            .Where(s => s.EndDate >= now)
            .Select(s => s.TeamId)
            .Distinct()
            .ToListAsync(cancellationToken);

        // For eligible teams, load all their sprints and pick the latest one per team in memory.
        var sprintsForEligibleTeams = await DbSet
            .Include(s => s.Team)
            .Where(s => !teamIdsWithOngoingOrFutureSprint.Contains(s.TeamId))
            .OrderByDescending(s => s.EndDate)
            .ToListAsync(cancellationToken);

        return sprintsForEligibleTeams
            .GroupBy(s => s.TeamId)
            .Select(g => g.First())
            .ToList()
            .AsReadOnly();
    }

    public async Task<int> CountByTeamIdAsync(Guid teamId, CancellationToken cancellationToken = default)
    {
        return await DbSet.CountAsync(s => s.TeamId == teamId, cancellationToken);
    }
}
