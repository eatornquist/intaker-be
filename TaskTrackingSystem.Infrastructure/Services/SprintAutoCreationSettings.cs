namespace TaskTrackingSystem.Infrastructure.Services;

public class SprintAutoCreationSettings
{
    public int DefaultDurationDays { get; set; } = 14;
    public int CheckIntervalHours { get; set; } = 24;
}
