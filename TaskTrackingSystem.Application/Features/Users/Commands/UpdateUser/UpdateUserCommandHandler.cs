using MediatR;
using TaskTrackingSystem.Application.Common;
using TaskTrackingSystem.Application.Common.Exceptions;
using TaskTrackingSystem.Application.Common.Interfaces;
using TaskTrackingSystem.Application.Features.Users.DTOs;
using TaskTrackingSystem.Domain.Entities;
using TaskTrackingSystem.Domain.Repositories;

namespace TaskTrackingSystem.Application.Features.Users.Commands.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
{
    private readonly IUserRepository _userRepository;
    private readonly ITeamRepository _teamRepository;
    private readonly IUserTeamRepository _userTeamRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public UpdateUserCommandHandler(
        IUserRepository userRepository,
        ITeamRepository teamRepository,
        IUserTeamRepository userTeamRepository,
        IUnitOfWork unitOfWork,
        ICacheService cacheService)
    {
        _userRepository = userRepository;
        _teamRepository = teamRepository;
        _userTeamRepository = userTeamRepository;
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(User), request.Id);

        // Validate that every requested team actually exists before making any changes.
        // A null TeamIds is treated the same as an empty list — removes the user from all teams.
        var requestedTeamIds = (request.TeamIds ?? []).ToHashSet();
        foreach (var teamId in requestedTeamIds)
        {
            var team = await _teamRepository.GetByIdAsync(teamId, cancellationToken);
            if (team is null)
                throw new NotFoundException(nameof(Team), teamId);
        }

        // Update scalar fields.
        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        _userRepository.Update(user);

        // Diff team memberships: add new ones, remove dropped ones.
        var currentTeamIds = (await _userTeamRepository.GetTeamIdsForUserAsync(request.Id, cancellationToken)).ToHashSet();
        var toAdd = requestedTeamIds.Except(currentTeamIds);
        var toRemove = currentTeamIds.Except(requestedTeamIds);

        foreach (var teamId in toAdd)
            await _userTeamRepository.AddAsync(new UserTeam { UserId = request.Id, TeamId = teamId }, cancellationToken);

        foreach (var teamId in toRemove)
        {
            var membership = await _userTeamRepository.GetAsync(request.Id, teamId, cancellationToken);
            if (membership is not null)
                _userTeamRepository.Remove(membership);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Invalidate team-members cache for every team that was added or removed.
        var affectedTeams = requestedTeamIds.Union(currentTeamIds);
        await Task.WhenAll(affectedTeams.Select(t => _cacheService.RemoveAsync(CacheKeys.TeamMembers(t), cancellationToken)));

        return new UserDto(
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName,
            user.Role.ToString(),
            requestedTeamIds.ToList().AsReadOnly(),
            user.CreatedAtUtc);
    }
}
