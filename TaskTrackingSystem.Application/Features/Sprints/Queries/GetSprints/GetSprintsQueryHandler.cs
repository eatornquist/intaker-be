using MediatR;
using TaskTrackingSystem.Application.Common;
using TaskTrackingSystem.Application.Common.Interfaces;
using TaskTrackingSystem.Application.Features.Sprints.DTOs;
using TaskTrackingSystem.Domain.Repositories;

namespace TaskTrackingSystem.Application.Features.Sprints.Queries.GetSprints;

public class GetSprintsQueryHandler : IRequestHandler<GetSprintsQuery, IReadOnlyList<SprintListDto>>
{
    private readonly ISprintRepository _sprintRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly ICacheService _cacheService;

    public GetSprintsQueryHandler(
        ISprintRepository sprintRepository,
        ICurrentUserService currentUserService,
        ICacheService cacheService)
    {
        _sprintRepository = sprintRepository;
        _currentUserService = currentUserService;
        _cacheService = cacheService;
    }

    public async Task<IReadOnlyList<SprintListDto>> Handle(GetSprintsQuery request, CancellationToken cancellationToken)
    {
        IReadOnlyList<Domain.Entities.Sprint> sprints;

        if (_currentUserService.IsAdmin)
        {
            sprints = await _sprintRepository.GetAllAsync(cancellationToken);
        }
        else
        {
            var teamIds = await _currentUserService.GetTeamIdsAsync(cancellationToken);
            if (teamIds.Count == 0)
                throw new InvalidOperationException("User does not belong to any team.");

            sprints = await _sprintRepository.GetByTeamIdsAsync(teamIds, cancellationToken);

            var now = DateTime.UtcNow;
            var result = sprints
                .Select(s => new SprintListDto(
                    s.Id,
                    s.Name,
                    s.Goals,
                    s.StartDate,
                    s.EndDate,
                    IsActive: s.StartDate <= now && s.EndDate >= now,
                    TaskCount: s.Tasks?.Count ?? 0,
                    TeamId: s.TeamId,
                    TeamName: s.Team.Name))
                .ToList();

            // Cache is skipped for multi-team members to keep cache keys simple.
            return result.AsReadOnly();
        }

        var nowUtc = DateTime.UtcNow;
        return sprints
            .Select(s => new SprintListDto(
                s.Id,
                s.Name,
                s.Goals,
                s.StartDate,
                s.EndDate,
                IsActive: s.StartDate <= nowUtc && s.EndDate >= nowUtc,
                TaskCount: s.Tasks?.Count ?? 0,
                TeamId: s.TeamId,
                TeamName: s.Team.Name))
            .ToList()
            .AsReadOnly();
    }
}
