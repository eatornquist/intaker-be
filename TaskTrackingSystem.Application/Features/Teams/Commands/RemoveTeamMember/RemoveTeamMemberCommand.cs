using MediatR;

namespace TaskTrackingSystem.Application.Features.Teams.Commands.RemoveTeamMember;

public record RemoveTeamMemberCommand(Guid TeamId, Guid UserId) : IRequest<Unit>;
