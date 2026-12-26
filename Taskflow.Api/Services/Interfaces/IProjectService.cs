using Taskflow.Api.DTOs.Common;
using Taskflow.Api.DTOs.Projects;
using Taskflow.Api.Models;

namespace Taskflow.Api.Services.Interfaces;

public interface IProjectService
{
    public Task<PagedResponse<Project>> GetAllFromDatabaseAsync(ProjectQueryParameters query);

    public Task<Project> CreateAsync(Project project);

    public Task<Project?> GetByIdAsync(Guid id);

    public Task<Project?> UpdateAsync(Guid id, Project updatedProject);

    public Task<bool> DeleteAsync(Guid id);
}
