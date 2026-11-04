using Taskflow.Api.Services.Interfaces;

namespace Taskflow.Api.Services;

public class ProjectService : IProjectService
{
    private static readonly List<object> Projects = new()
    {
        new
        {
            Id = 1,
            Name = "Taskflow API",
            Status = "Active"
        },
        new
        {
            Id = 2,
            Name = "Taskflow Web",
            Status = "Planning"
        },
        new
        {
            Id = 3,
            Name = "Taskflow Mobile",
            Status = "Active"
        }
    };

    public List<object> GetAll()
    {
        return Projects;
    }
}