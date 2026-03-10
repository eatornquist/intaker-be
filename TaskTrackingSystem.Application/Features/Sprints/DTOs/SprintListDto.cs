namespace TaskTrackingSystem.Application.Features.Sprints.DTOs;

public record SprintListDto(
    Guid Id,
    string Name,
    string Goals,
    DateTime StartDate,
    DateTime EndDate,
    bool IsActive,
    int TaskCount,
    Guid TeamId,
    string TeamName);
