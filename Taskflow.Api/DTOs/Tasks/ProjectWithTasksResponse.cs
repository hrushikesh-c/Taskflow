using Taskflow.Api.Models;

namespace Taskflow.Api.DTOs.Tasks;

public class ProjectWithTasksResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public List<TaskItemResponse> TaskItems { get; set; } = new();
}