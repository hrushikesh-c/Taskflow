using Taskflow.Api.DTOs.Common;
using Taskflow.Api.DTOs.Projects;
using Taskflow.Api.Models;

namespace Taskflow.Api.Services.Interfaces;

public interface IProjectService
{
    public PagedResponse<Project> GetAll(ProjectQueryParameters query);

    public Project? GetById(int id);

    public Project Create(Project project);

    public Project? Update(int id, Project updatedProject);

    public bool Delete(int id);
}
