using Taskflow.Api.Models;

namespace Taskflow.Api.Services.Interfaces;

public interface IProjectService
{
    public List<Project> GetAll();

    public Project? GetById(int id);

    public Project Create(Project project);

    public Project? Update(int id, Project updatedProject);

    public bool Delete(int id);
}
