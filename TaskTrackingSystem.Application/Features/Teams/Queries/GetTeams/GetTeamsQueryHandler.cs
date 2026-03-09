using MediatR;
using TaskTrackingSystem.Application.Common.Interfaces;
using TaskTrackingSystem.Application.Features.Teams.DTOs;
using TaskTrackingSystem.Domain.Repositories;

namespace TaskTrackingSystem.Application.Features.Teams.Queries.GetTeams;

public class GetTeamsQueryHandler : IRequestHandler<GetTeamsQuery, IReadOnlyList<TeamDto>>
{
    private readonly ITeamRepository _teamRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetTeamsQueryHandler(
        ITeamRepository teamRepository,
        ICurrentUserService currentUserService)
    {
        _teamRepository = teamRepository;
        _currentUserService = currentUserService;
    }

    public async Task<IReadOnlyList<TeamDto>> Handle(GetTeamsQuery request, CancellationToken cancellationToken)
    {
        if (_currentUserService.IsAdmin)
        {
            // Admin sees all teams
            var allTeams = await _teamRepository.GetAllAsync(cancellationToken);
            return allTeams
                .Select(t => new TeamDto(t.Id, t.Name, t.Description, t.CreatedAtUtc))
                .ToList()
                .AsReadOnly();
        }

        // Member sees only teams they belong to
        var teamIds = await _currentUserService.GetTeamIdsAsync(cancellationToken);
        if (teamIds.Count == 0)
            return new List<TeamDto>().AsReadOnly();

        var teams = new List<TeamDto>();
        foreach (var teamId in teamIds)
        {
            var team = await _teamRepository.GetByIdAsync(teamId, cancellationToken);
            if (team is not null)
                teams.Add(new(team.Id, team.Name, team.Description, team.CreatedAtUtc));
        }

        return teams.AsReadOnly();
    }
}
