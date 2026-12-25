using System.ComponentModel.DataAnnotations;

namespace Taskflow.Api.DTOs.Common;

public class PaginationParameters
{
    // The upper limit keeps (PageNumber - 1) * PageSize within the range of an int
    [Range(1, 1_000_000, ErrorMessage = "Page number must be between 1 and 1,000,000.")]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "Page size must be between 1 and 100.")]
    public int PageSize { get; set; } = 10;
}
