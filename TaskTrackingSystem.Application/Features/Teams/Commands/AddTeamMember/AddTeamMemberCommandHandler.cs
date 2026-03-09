using MediatR;
using TaskTrackingSystem.Application.Common;
using TaskTrackingSystem.Application.Common.Exceptions;
using TaskTrackingSystem.Application.Common.Interfaces;
using TaskTrackingSystem.Domain.Entities;
using TaskTrackingSystem.Domain.Repositories;

namespace TaskTrackingSystem.Application.Features.Teams.Commands.AddTeamMember;

public class AddTeamMemberCommandHandler : IRequestHandler<AddTeamMemberCommand, Unit>
{
    private readonly ITeamRepository _teamRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUserTeamRepository _userTeamRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public AddTeamMemberCommandHandler(
        ITeamRepository teamRepository,
        IUserRepository userRepository,
        IUserTeamRepository userTeamRepository,
        IUnitOfWork unitOfWork,
        ICacheService cacheService)
    {
        _teamRepository = teamRepository;
        _userRepository = userRepository;
        _userTeamRepository = userTeamRepository;
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<Unit> Handle(AddTeamMemberCommand request, CancellationToken cancellationToken)
    {
        var team = await _teamRepository.GetByIdAsync(request.TeamId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Team), request.TeamId);

        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.User), request.Email);

        var alreadyMember = await _userTeamRepository.ExistsAsync(user.Id, team.Id, cancellationToken);
        if (alreadyMember)
            throw new InvalidOperationException($"User '{request.Email}' is already a member of this team.");

        await _userTeamRepository.AddAsync(new UserTeam { UserId = user.Id, TeamId = team.Id }, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _cacheService.RemoveAsync(CacheKeys.TeamMembers(request.TeamId), cancellationToken);

        return Unit.Value;
    }
}
