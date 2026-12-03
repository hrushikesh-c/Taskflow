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


    // POST: api/projects
    [HttpPost]
    public async Task<ActionResult<ApiResponse<ProjectResponse>>> Create([FromBody] CreateProjectRequest request)
    {
        var project = new Project {
            Name = request.Name,
            Description = request.Description,
            Status = request.Status
        };

        var createdProject = await _projectService.CreateAsync(project);

        var response = new ProjectResponse {
            Id = createdProject.Id,
            Name = createdProject.Name,
            Description = createdProject.Description,
            Status = createdProject.Status,
            CreatedAtUtc = createdProject.CreatedAtUtc
        };

        var apiResponse = new ApiResponse<ProjectResponse> {
            Success = true,
            Message = "Project created successfully.",
            Data = response
        };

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

        var pagedResponse = new PagedResponse<ProjectResponse> {
            Items = pagedProjects.Items.Select(project => new ProjectResponse {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                Status = project.Status,
                CreatedAtUtc = project.CreatedAtUtc
            }).ToList(),

            PageNumber = pagedProjects.PageNumber,
            PageSize = pagedProjects.PageSize,
            TotalRecords = pagedProjects.TotalRecords,
            TotalPages = pagedProjects.TotalPages
        };

        var apiResponse = new ApiResponse<PagedResponse<ProjectResponse>> {
            Success = true,
            Message = "Projects retrieved successfully.",
            Data = pagedResponse
        };

        return Ok(apiResponse);
    }


    // GET: api/projects/{id}
    [HttpGet("{id:int:min(1)}")]
    public async Task<ActionResult<ApiResponse<ProjectResponse>>> GetById([FromRoute] int id)
    {
        var project = await _projectService.GetByIdAsync(id);
        if (project is null)
        {
            var errorResponse = new ApiResponse<ProjectResponse> {
                Success = false,
                Message = "Project not found.",
                Data = null
            };
            return NotFound(errorResponse);
        }

        var response = new ProjectResponse {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            Status = project.Status,
            CreatedAtUtc = project.CreatedAtUtc
        };

        var apiResponse = new ApiResponse<ProjectResponse> {
            Success = true,
            Message = "Project retrieved successfully.",
            Data = response
        };

        return Ok(apiResponse);
    }


    // GET: api/projects/{id}/with-taskItems
    [HttpGet("{id:int:min(1)}/with-taskItems")]
    public async Task<ActionResult<ApiResponse<ProjectWithTasksResponse>>> GetProjectWithTaskItems([FromRoute] int id)
    {
        var project = await _projectService.GetProjectWithTaskItemsAsync(id);

        if(project == null)
        {
            var errorResponse = new ApiResponse<ProjectWithTasksResponse> {
                Success = false,
                Message = "Project not found",
                Data = null
            };

            return NotFound(errorResponse);
        }

        var response = new ProjectWithTasksResponse {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            Status = project.Status,
            CreatedAtUtc = project.CreatedAtUtc,
            TaskItems = project.TaskItems.Select(task => new TaskItemResponse {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                DueDate = task.DueDate
            }).ToList()
        };

        var apiResponse = new ApiResponse<ProjectWithTasksResponse> {
            Success = true,
            Message = "Project and TaskItems retrieved successfully.",
            Data = response
        };

        return Ok(apiResponse);
    }


    // PUT: api/projects/{id}
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<ProjectResponse>>> Update([FromRoute] int id, [FromBody] UpdateProjectRequest request)
    {
        var projectToUpdate = new Project {
            Name = request.Name,
            Description = request.Description,
            Status = request.Status
        };

        var updatedProject = await _projectService.UpdateAsync(id, projectToUpdate);
        if (updatedProject is null)
        {
            var errorResponse = new ApiResponse<ProjectResponse> {
                Success = false,
                Message = "Project not found.",
                Data = null
            };

            return NotFound(errorResponse);
        }

        var response = new ProjectResponse {
            Id = updatedProject.Id,
            Name = updatedProject.Name,
            Description = updatedProject.Description,
            Status = updatedProject.Status,
            CreatedAtUtc = updatedProject.CreatedAtUtc
        };

        var apiResponse = new ApiResponse<ProjectResponse> {
            Success = true,
            Message = "Project updated successfully.",
            Data = response
        };

        return Ok(apiResponse);
    }


    // DELETE: api/projects/{id}
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete([FromRoute] int id)
    {
        bool isDeleted = await _projectService.DeleteAsync(id);
        if (!isDeleted)
        {
            var errorResponse = new ApiResponse<bool> {
                Success = false,
                Message = "Project not found.",
                Data = false
            };

            return NotFound(errorResponse);
        }

        return NoContent();
    }
}
