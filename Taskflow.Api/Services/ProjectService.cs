using Microsoft.EntityFrameworkCore;
using Taskflow.Api.Data;
using Taskflow.Api.DTOs.Common;
using Taskflow.Api.DTOs.Projects;
using Taskflow.Api.Models;
using Taskflow.Api.Services.Interfaces;

namespace Taskflow.Api.Services;

public class ProjectService : IProjectService
{
    private readonly TaskFlowDbContext _context;

    public ProjectService(TaskFlowDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResponse<Project>> GetAllFromDatabaseAsync(ProjectQueryParameters query)
    {
        IQueryable<Project> projects = _context.Projects.AsNoTracking();

        // 1. Filtering
        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            string normalizedStatus = query.Status.Trim().ToLowerInvariant();
            projects = projects.Where(project => project.Status.ToLower() == normalizedStatus);
        }

        // 2. Sorting
        projects = query.SortBy?.ToLowerInvariant() switch {
            "name" => string.Equals(
                query.SortOrder, "desc", StringComparison.OrdinalIgnoreCase)
                    ? projects.OrderByDescending(p => p.Name).ThenBy(p => p.Id)
                    : projects.OrderBy(p => p.Name).ThenBy(p => p.Id),
            "status" => string.Equals(
                query.SortOrder, "desc", StringComparison.OrdinalIgnoreCase)
                    ? projects.OrderByDescending(p => p.Status).ThenBy(p => p.Id)
                    : projects.OrderBy(p => p.Status).ThenBy(p => p.Id),
            "createdatutc" => string.Equals(
                query.SortOrder, "desc", StringComparison.OrdinalIgnoreCase)
                    ? projects.OrderByDescending(p => p.CreatedAtUtc).ThenBy(p => p.Id)
                    : projects.OrderBy(p => p.CreatedAtUtc).ThenBy(p => p.Id),

            _ => projects.OrderBy(p => p.Id)
        };

        // 3. Count total records before pagination
        int totalRecords = await projects.CountAsync();

        // 4. Calculate total pages
        int totalPages = (int)Math.Ceiling(totalRecords / (double)query.PageSize);

        // 5. Apply pagination
        var pagedProjects = await projects
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return new PagedResponse<Project> {
            Items = pagedProjects,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalRecords = totalRecords,
            TotalPages = totalPages
        };
    }

    public async Task<Project> CreateAsync(Project project)
    {
        project.CreatedAtUtc = DateTime.UtcNow;

        await _context.Projects.AddAsync(project);
        await _context.SaveChangesAsync();

        return project;
    }

    public async Task<Project?> GetByIdAsync(int id) => await _context.Projects.FindAsync(id);

    public async Task<Project?> GetProjectWithTaskItemsAsync(int id)
    {
        return  await _context.Projects
            .AsNoTracking()
            .Include(p => p.TaskItems)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Project?> UpdateAsync(int id, Project updatedProject)
    {
        var existingProject = await _context.Projects.FindAsync(id);
        if (existingProject is null)
        {
            return null;
        }

        existingProject.Name = updatedProject.Name;
        existingProject.Description = updatedProject.Description;
        existingProject.Status = updatedProject.Status;

        await _context.SaveChangesAsync();

        return existingProject;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project is null)
        {
            return false;
        }

        _context.Projects.Remove(project);

        await _context.SaveChangesAsync();

        return true;
    }
}
