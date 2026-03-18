using MediatR;
using TaskTrackingSystem.Application.Features.Tasks.DTOs;

namespace TaskTrackingSystem.Application.Features.Tasks.Commands.CreateTask;

public record CreateTaskCommand(string Title, string? Description, Guid? AssigneeId, string? Priority, string? Type, int? StoryPoints, Guid SprintId) : IRequest<TaskDto>;
