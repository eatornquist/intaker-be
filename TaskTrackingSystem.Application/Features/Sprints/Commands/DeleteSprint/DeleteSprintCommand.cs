using MediatR;

namespace TaskTrackingSystem.Application.Features.Sprints.Commands.DeleteSprint;

public record DeleteSprintCommand(Guid Id) : IRequest<Unit>;