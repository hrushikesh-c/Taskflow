using Taskflow.Api.DTOs.Common;
using Taskflow.Api.DTOs.Projects;
using Taskflow.Api.Models;

namespace Taskflow.Api.Services.Interfaces;

public interface IProjectService
{
    public Task<PagedResponse<Project>> GetAllFromDatabaseAsync(ProjectQueryParameters query);

    public Task<Project> CreateAsync(Project project);

    public Task<Project?> GetByIdAsync(int id);

    public Task<Project?> GetProjectWithTaskItemsAsync(int id);

    public Task<Project?> UpdateAsync(int id, Project updatedProject);

    public Task<bool> DeleteAsync(int id);
}
