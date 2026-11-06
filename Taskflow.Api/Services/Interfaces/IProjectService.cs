using Taskflow.Api.Models;

namespace Taskflow.Api.Services.Interfaces;

public interface IProjectService
{
    List<Project> GetAll();

    Project? GetById(int id);

    Project Create(Project project);

    Project? Update(int id, Project updatedProject);

    bool Delete(int id);
}