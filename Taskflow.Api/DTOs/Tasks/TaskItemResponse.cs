using Taskflow.Api.Models;

namespace Taskflow.Api.DTOs.Tasks;

public class TaskItemResponse
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;

    public DateOnly? DueDate { get; set; }
}
