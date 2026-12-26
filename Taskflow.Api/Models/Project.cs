namespace Taskflow.Api.Models;

public class Project
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public ProjectStatus Status { get; set; } = ProjectStatus.Planning;

    public DateTime CreatedAtUtc { get; set; }

    public ICollection<TaskItem> TaskItems { get; set; } = new List<TaskItem>();
}
