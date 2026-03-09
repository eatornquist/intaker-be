using MediatR;
using TaskTrackingSystem.Application.Common;
using TaskTrackingSystem.Application.Common.Exceptions;
using TaskTrackingSystem.Application.Common.Interfaces;
using TaskTrackingSystem.Domain.Repositories;

namespace TaskTrackingSystem.Application.Features.Teams.Commands.RemoveTeamMember;

public class RemoveTeamMemberCommandHandler : IRequestHandler<RemoveTeamMemberCommand, Unit>
{
    private readonly IUserTeamRepository _userTeamRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public RemoveTeamMemberCommandHandler(
        IUserTeamRepository userTeamRepository,
        IUnitOfWork unitOfWork,
        ICacheService cacheService)
    {
        _userTeamRepository = userTeamRepository;
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<Unit> Handle(RemoveTeamMemberCommand request, CancellationToken cancellationToken)
    {
        var membership = await _userTeamRepository.GetAsync(request.UserId, request.TeamId, cancellationToken)
            ?? throw new NotFoundException("TeamMembership", $"User {request.UserId} / Team {request.TeamId}");

        _userTeamRepository.Remove(membership);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _cacheService.RemoveAsync(CacheKeys.TeamMembers(request.TeamId), cancellationToken);

        return Unit.Value;
    }
}
