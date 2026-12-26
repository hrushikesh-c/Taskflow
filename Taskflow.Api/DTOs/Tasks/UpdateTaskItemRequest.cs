using System.ComponentModel.DataAnnotations;
using Taskflow.Api.Models;

namespace Taskflow.Api.DTOs.Tasks;

public class UpdateTaskItemRequest
{
    [Required]
    [StringLength(150, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(1000, MinimumLength = 5)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public TaskItemStatus? Status { get; set; }

    public DateOnly? DueDate { get; set; }
}
