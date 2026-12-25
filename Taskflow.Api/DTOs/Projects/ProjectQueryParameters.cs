using System.ComponentModel.DataAnnotations;
using Taskflow.Api.DTOs.Common;
using Taskflow.Api.Models;

namespace Taskflow.Api.DTOs.Projects;

public class ProjectQueryParameters
{
    public ProjectStatus? Status { get; set; }

    public ProjectSortBy? SortBy { get; set; }

    public SortOrder SortOrder { get; set; } = SortOrder.Asc;

    [Range(1, int.MaxValue, ErrorMessage = "Page number must be at least 1.")]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "Page size must be between 1 and 100.")]
    public int PageSize { get; set; } = 10;
}
