using Taskflow.Api.Models;

namespace Taskflow.Api.DTOs.Projects;

public class ProjectResponse
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public ProjectStatus Status { get; set; } = ProjectStatus.Planning;

    public DateTime CreatedAtUtc { get; set; }
}
