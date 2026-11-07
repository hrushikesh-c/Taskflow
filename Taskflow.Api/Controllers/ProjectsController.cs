using Microsoft.AspNetCore.Mvc;
using Taskflow.Api.DTOs.Common;
using Taskflow.Api.DTOs.Projects;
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


    // GET: api/projects
    [HttpGet]
    public ActionResult<ApiResponse<List<ProjectResponse>>> GetAll([FromQuery] string? status)
    {
        var projects = _projectService.GetAll();

        if (!string.IsNullOrWhiteSpace(status))
        {
            projects = projects.Where(project => project.Status.Equals(status, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        var response = projects.Select(project => new ProjectResponse {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            Status = project.Status,
            CreatedAtUtc = project.CreatedAtUtc
        }).ToList();

        var apiResponse = new ApiResponse<List<ProjectResponse>> {
            Success = true,
            Message = "Projects retrieved successfully.",
            Data = response
        };

        return Ok(apiResponse);
    }


    // GET: api/projects/{id}
    [HttpGet("{id:int:min(1)}")]
    public ActionResult<ApiResponse<ProjectResponse>> GetById([FromRoute] int id)
    {
        var project = _projectService.GetById(id);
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


    // POST: api/projects
    [HttpPost]
    public ActionResult<ApiResponse<ProjectResponse>> Create([FromBody] CreateProjectRequest request)
    {
        var project = new Project {
            Name = request.Name,
            Description = request.Description,
            Status = request.Status
        };

        var createdProject = _projectService.Create(project);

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


    // PUT: api/projects/{id}
    [HttpPut("{id:int}")]
    public ActionResult<ApiResponse<ProjectResponse>> Update([FromRoute] int id, [FromBody] UpdateProjectRequest request)
    {
        var projectToUpdate = new Project {
            Name = request.Name,
            Description = request.Description,
            Status = request.Status
        };

        var updatedProject = _projectService.Update(id, projectToUpdate);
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
    public ActionResult<bool> Delete([FromRoute] int id)
    {
        bool isDeleted = _projectService.Delete(id);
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
