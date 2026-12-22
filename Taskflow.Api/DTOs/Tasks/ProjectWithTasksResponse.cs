using Taskflow.Api.Models;

namespace Taskflow.Api.DTOs.Tasks;

public class ProjectWithTasksResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public ProjectStatus Status { get; set; } = ProjectStatus.Planning;

    public DateTime CreatedAtUtc { get; set; }

    public List<TaskItemResponse> TaskItems { get; set; } = new();
}
