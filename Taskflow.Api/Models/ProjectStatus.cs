using System.Text.Json.Serialization;

namespace Taskflow.Api.Models;

[JsonConverter(typeof(JsonStringEnumConverter<ProjectStatus>))]
public enum ProjectStatus
{
    Planning,
    Active,
    Completed,
    OnHold,
    Archived
}
