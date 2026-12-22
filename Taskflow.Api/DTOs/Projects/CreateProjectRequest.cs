using System.ComponentModel.DataAnnotations;
using Taskflow.Api.Models;

namespace Taskflow.Api.DTOs.Projects;

public class CreateProjectRequest
{
    [Required(ErrorMessage = "Project name is required.")]
    [StringLength(100, ErrorMessage = "Project name cannot exceed 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Project description cannot exceed 1000 characters.")]
    public string Description { get; set; } = string.Empty;

    public ProjectStatus Status { get; set; } = ProjectStatus.Planning;
}
