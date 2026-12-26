using Microsoft.AspNetCore.Mvc;
using Taskflow.Api.DTOs.Common;
using Taskflow.Api.DTOs.Projects;
using Taskflow.Api.Models;
using Taskflow.Api.Services.Interfaces;

namespace Taskflow.Api.Controllers;

[ApiController]
[Route("api/v1/projects")]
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

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProjectResponse>> GetById([FromRoute] Guid id)
    {
        var project = await _projectService.GetByIdAsync(id);

        if (project is null)
        {
            return Problem(detail: "Project not found.", statusCode: StatusCodes.Status404NotFound);
        }

        var response = MapToResponse(project);

        return Ok(response);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProjectResponse>> Update([FromRoute] Guid id, [FromBody] UpdateProjectRequest request)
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

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        bool isDeleted = await _projectService.DeleteAsync(id);

        if (!isDeleted)
        {
            return Problem(detail: "Project not found.", statusCode: StatusCodes.Status404NotFound);
        }

        return NoContent();
    }
}
