using System.Text.Json.Serialization;

namespace Taskflow.Api.Models;

[JsonConverter(typeof(JsonStringEnumConverter<TaskItemStatus>))]
public enum TaskItemStatus
{
    Pending,
    InProgress,
    Completed,
    Cancelled
}
