namespace TaskTrackingSystem.Domain.Entities;

public class UserTeam
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public Guid TeamId { get; set; }
    public Team Team { get; set; } = null!;
}
