using TaskTrackingSystem.Domain.Common;

namespace TaskTrackingSystem.Domain.Entities;

public class Team : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? SprintPrefix { get; set; }

    public ICollection<UserTeam> Memberships { get; set; } = new List<UserTeam>();
    public ICollection<Sprint> Sprints { get; set; } = new List<Sprint>();
}
