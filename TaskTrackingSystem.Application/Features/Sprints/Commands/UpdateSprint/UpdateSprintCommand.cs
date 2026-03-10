using MediatR;
using TaskTrackingSystem.Application.Features.Sprints.DTOs;

namespace TaskTrackingSystem.Application.Features.Sprints.Commands.UpdateSprint;

public record UpdateSprintCommand(Guid Id, string Name, string Goals, DateTime StartDate, DateTime EndDate) : IRequest<SprintDto>;
