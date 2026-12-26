using Taskflow.Api.DTOs.Common;
using Taskflow.Api.Models;

namespace Taskflow.Api.DTOs.Projects;

public class ProjectQueryParameters : PaginationParameters
{
    public ProjectStatus? Status { get; set; }

    public ProjectSortBy? SortBy { get; set; }

    public SortOrder SortOrder { get; set; } = SortOrder.Asc;
}
