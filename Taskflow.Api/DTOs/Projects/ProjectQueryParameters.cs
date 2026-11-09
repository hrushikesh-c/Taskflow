using System.ComponentModel.DataAnnotations;

namespace Taskflow.Api.DTOs.Projects;

public class ProjectQueryParameters
{
    public string? Status { get; set; }

    public string? SortBy { get; set; }

    public string SortOrder { get; set; } = "asc";

    [Range(1, int.MaxValue, ErrorMessage = "Page number must be at least 1.")]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "Page size must be between 1 and 100.")]
    public int PageSize { get; set; } = 10;
}