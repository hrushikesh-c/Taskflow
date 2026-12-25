using Microsoft.AspNetCore.Mvc;
using Taskflow.Api.DTOs.Common;
using Taskflow.Api.DTOs.Projects;
using Taskflow.Api.DTOs.Tasks;
using Taskflow.Api.Models;
using Taskflow.Api.Services.Interfaces;

namespace Taskflow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    private static ProjectResponse MapToResponse(Project project)
    {
        return new ProjectResponse
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            Status = project.Status,
            CreatedAtUtc = project.CreatedAtUtc
        };
    }

    // POST: api/projects
    [HttpPost]
    public async Task<ActionResult<ProjectResponse>> Create([FromBody] CreateProjectRequest request)
    {
        var project = new Project
        {
            Name = request.Name,
            Description = request.Description,
            Status = request.Status
        };

        var createdProject = await _projectService.CreateAsync(project);

        var response = MapToResponse(createdProject);

        return CreatedAtAction(
            nameof(GetById),
            new { id = response.Id },
            response);
    }

    // GET: api/projects
    [HttpGet]
    public async Task<ActionResult<PagedResponse<ProjectResponse>>> GetAll([FromQuery] ProjectQueryParameters query)
    {
        var pagedProjects = await _projectService.GetAllFromDatabaseAsync(query);

        var pagedResponse = new PagedResponse<ProjectResponse>
        {
            Items = pagedProjects.Items.Select(MapToResponse).ToList(),
            PageNumber = pagedProjects.PageNumber,
            PageSize = pagedProjects.PageSize,
            TotalRecords = pagedProjects.TotalRecords,
            TotalPages = pagedProjects.TotalPages
        };

        return Ok(pagedResponse);
    }

    // GET: api/projects/{id}
    [HttpGet("{id:int:min(1)}")]
    public async Task<ActionResult<ProjectResponse>> GetById([FromRoute] int id)
    {
        var project = await _projectService.GetByIdAsync(id);

        if (project is null)
        {
            return Problem(detail: "Project not found.", statusCode: StatusCodes.Status404NotFound);
        }

        var response = MapToResponse(project);

        return Ok(response);
    }

    // GET: api/projects/{id}/with-taskItems
    [HttpGet("{id:int:min(1)}/with-taskItems")]
    public async Task<ActionResult<ProjectWithTasksResponse>> GetProjectWithTaskItems([FromRoute] int id)
    {
        var project = await _projectService.GetProjectWithTaskItemsAsync(id);

        if (project == null)
        {
            return Problem(detail: "Project not found.", statusCode: StatusCodes.Status404NotFound);
        }

        var response = new ProjectWithTasksResponse
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            Status = project.Status,
            CreatedAtUtc = project.CreatedAtUtc,
            TaskItems = project.TaskItems.Select(task => new TaskItemResponse
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                DueDate = task.DueDate
            }).ToList()
        };

        return Ok(response);
    }

    // PUT: api/projects/{id}
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProjectResponse>> Update([FromRoute] int id, [FromBody] UpdateProjectRequest request)
    {
        var projectToUpdate = new Project
        {
            Name = request.Name,
            Description = request.Description,
            Status = request.Status!.Value
        };

        var updatedProject = await _projectService.UpdateAsync(id, projectToUpdate);

        if (updatedProject is null)
        {
            return Problem(detail: "Project not found.", statusCode: StatusCodes.Status404NotFound);
        }

        var response = MapToResponse(updatedProject);

        return Ok(response);
    }

    // DELETE: api/projects/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        bool isDeleted = await _projectService.DeleteAsync(id);

        if (!isDeleted)
        {
            return Problem(detail: "Project not found.", statusCode: StatusCodes.Status404NotFound);
        }

        return NoContent();
    }
}
