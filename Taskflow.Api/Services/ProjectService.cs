using Taskflow.Api.Models;
using Taskflow.Api.Services.Interfaces;

namespace Taskflow.Api.Services;

public class ProjectService : IProjectService
{
    private static readonly List<Project> _projects = new()
    {
        new Project
        {
            Id = 1,
            Name = "Taskflow API",
            Description = "Backend API development",
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        },
        new Project
        {
            Id = 2,
            Name = "Taskflow Web",
            Description = "Frontend application",
            Status = "Planning",
            CreatedAtUtc = DateTime.UtcNow
        },
        new Project
        {
            Id = 3,
            Name = "Taskflow Mobile",
            Description = "Mobile application",
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        }
    };

    public Project Create(Project project)
    {
        int nextId = _projects.Count == 0 ? 1 : _projects.Max(p => p.Id) + 1;
        project.Id = nextId;
        project.CreatedAtUtc = DateTime.UtcNow;
        _projects.Add(project);
        return project;
    }

    public List<Project> GetAll()
    {
        return _projects.ToList();
    }

    public Project? GetById(int id)
    {
        return _projects.FirstOrDefault(p => p.Id == id);
    }

    public Project? Update(int id, Project updatedProject)
    {
        var existingProject = _projects.FirstOrDefault(p => p.Id == id);
        if (existingProject is null)
        {
            return null;
        }

        existingProject.Name = updatedProject.Name;
        existingProject.Description = updatedProject.Description;
        existingProject.Status = updatedProject.Status;

        return existingProject;
    }

    public bool Delete(int id)
    {
        var project = _projects.FirstOrDefault(p => p.Id == id);
        if (project is null)
        {
            return false;
        }

        _projects.Remove(project);
        return true;
    }
}
