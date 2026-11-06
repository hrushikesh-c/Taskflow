using System.ComponentModel.DataAnnotations;

namespace Taskflow.Api.DTOs.Projects
{
    public class UpdateProjectRequest
    {
        [Required(ErrorMessage = "Project name is required.")]
        [StringLength(100, ErrorMessage = "Project name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Project description cannot exceed 1000 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Project status is required.")]
        [RegularExpression("^(Planning|Active)$", ErrorMessage = "Project Status must be either 'Planning' or 'Active'.")]
        public string Status { get; set; } = null!;
    }
}