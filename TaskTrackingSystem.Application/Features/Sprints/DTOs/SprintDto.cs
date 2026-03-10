namespace TaskTrackingSystem.Application.Features.Sprints.DTOs;

public record SprintDto(Guid Id, string Name, string Goals, DateTime StartDate, DateTime EndDate, Guid TeamId, DateTime CreatedAtUtc);
