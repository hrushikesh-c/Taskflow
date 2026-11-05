namespace Taskflow.Api.DTOs.Projects;

public class ProjectResponse
{
    public int Id
    {
        get; set;
    }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "Planning";
    public DateTime CreatedAtUtc
    {
        get; set;
    }
}