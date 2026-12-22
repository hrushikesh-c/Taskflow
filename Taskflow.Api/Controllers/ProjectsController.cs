using Microsoft.AspNetCore.Mvc;
using Taskflow.Api.DTOs.Common;
using Taskflow.Api.DTOs.Projects;
using Taskflow.Api.DTOs.Tasks;
using Taskflow.Api.Helpers;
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
    public async Task<ActionResult<ApiResponse<ProjectResponse>>> Create([FromBody] CreateProjectRequest request)
    {
        var project = new Project
        {
            Name = request.Name,
            Description = request.Description,
            Status = request.Status
        };

        var createdProject = await _projectService.CreateAsync(project);

        var response = MapToResponse(createdProject);

        var apiResponse = ApiResponseHelper.CreateSuccessResponse(response, "Project created successfully.");

        return CreatedAtAction(
            nameof(GetById),
            new { id = response.Id },
            apiResponse);
    }

    // GET: api/projects
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResponse<ProjectResponse>>>> GetAll([FromQuery] ProjectQueryParameters query)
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

        var apiResponse = ApiResponseHelper.CreateSuccessResponse(pagedResponse, "Projects retrieved successfully.");

        return Ok(apiResponse);
    }

    // GET: api/projects/{id}
    [HttpGet("{id:int:min(1)}")]
    public async Task<ActionResult<ApiResponse<ProjectResponse>>> GetById([FromRoute] int id)
    {
        var project = await _projectService.GetByIdAsync(id);

        if (project is null)
        {
            var errorResponse = ApiResponseHelper.CreateErrorResponse<ProjectResponse>("Project not found.");

            return NotFound(errorResponse);
        }

        var response = MapToResponse(project);

        var apiResponse = ApiResponseHelper.CreateSuccessResponse(response, "Project retrieved successfully.");

        return Ok(apiResponse);
    }

    // GET: api/projects/{id}/with-taskItems
    [HttpGet("{id:int:min(1)}/with-taskItems")]
    public async Task<ActionResult<ApiResponse<ProjectWithTasksResponse>>> GetProjectWithTaskItems([FromRoute] int id)
    {
        var project = await _projectService.GetProjectWithTaskItemsAsync(id);

        if (project == null)
        {
            var errorResponse = ApiResponseHelper.CreateErrorResponse<ProjectWithTasksResponse>("Project not found.");

            return NotFound(errorResponse);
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

        var apiResponse = ApiResponseHelper.CreateSuccessResponse(response, "Project with task items retrieved successfully.");

        return Ok(apiResponse);
    }

    // PUT: api/projects/{id}
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<ProjectResponse>>> Update([FromRoute] int id, [FromBody] UpdateProjectRequest request)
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
            var errorResponse = ApiResponseHelper.CreateErrorResponse<ProjectResponse>("Project not found.");

            return NotFound(errorResponse);
        }

        var response = MapToResponse(updatedProject);

        var apiResponse = ApiResponseHelper.CreateSuccessResponse(response, "Project updated successfully.");

        return Ok(apiResponse);
    }

    // DELETE: api/projects/{id}
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete([FromRoute] int id)
    {
        bool isDeleted = await _projectService.DeleteAsync(id);

        if (!isDeleted)
        {
            var errorResponse = ApiResponseHelper.CreateErrorResponse<bool>("Project not found.");

            return NotFound(errorResponse);
        }

        var apiResponse = ApiResponseHelper.CreateSuccessResponse(true, "Project deleted successfully.");

        return Ok(apiResponse);
    }
}
