using System.ComponentModel.DataAnnotations;

namespace Taskflow.Api.DTOs.Tasks;

public class UpdateTaskItemResponse
{
    [Required]
    [StringLength(150, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(1000, MinimumLength = 5)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(Pending|InProgress|Completed|Cancelled)$", ErrorMessage = "Status must be Pending, InProgress, Completed or Cancelled.")]
    public string Status { get; set; } = "Pending";

    public DateTime? DueDate {get; set; }
}