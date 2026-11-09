using Taskflow.Api.DTOs.Common;
using Taskflow.Api.DTOs.Projects;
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

    public PagedResponse<Project> GetAll(ProjectQueryParameters query)
    {
        var projects = _projects.AsEnumerable();

        // 1. Filtering
        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            projects = projects.Where(project => project.Status.Equals(query.Status, StringComparison.OrdinalIgnoreCase));
        }

        // 2. Sorting
        projects = query.SortBy?.ToLowerInvariant() switch {
            "name" => query.SortOrder.Equals(
                "desc", StringComparison.OrdinalIgnoreCase)
                    ? projects.OrderByDescending(p => p.Name)
                    : projects.OrderBy(p => p.Name),
            "status" => query.SortOrder.Equals(
                "desc", StringComparison.OrdinalIgnoreCase)
                    ? projects.OrderByDescending(p => p.Status)
                    : projects.OrderBy(p => p.Status),
            "createdatutc" => query.SortOrder.Equals(
                "desc", StringComparison.OrdinalIgnoreCase)
                    ? projects.OrderByDescending(p => p.CreatedAtUtc)
                    : projects.OrderBy(p => p.CreatedAtUtc),

            _ => projects
        };

        // 3. Calculating total record count before pagination
        int totalRecords = projects.Count();

        // 4. Calculate total pages
        int totalPages = (int)Math.Ceiling(totalRecords / (double)query.PageSize);

        // 5. Apply pagination
        var pagedProjects = projects
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToList();

        // 6. Return the paged response
        return new PagedResponse<Project> {
            Items = pagedProjects,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalRecords = totalRecords,
            TotalPages = totalPages
        };
    }

    public Project Create(Project project)
    {
        int nextId = _projects.Count == 0 ? 1 : _projects.Max(p => p.Id) + 1;
        project.Id = nextId;
        project.CreatedAtUtc = DateTime.UtcNow;
        _projects.Add(project);
        return project;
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
