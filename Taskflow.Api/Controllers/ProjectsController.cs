using Microsoft.AspNetCore.Mvc;
using Taskflow.Api.DTOs.Projects;
using Taskflow.Api.Models;
using Taskflow.Api.Services.Interfaces;

namespace Taskflow.Api.Controllers
{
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
        public ActionResult<List<ProjectResponse>> GetAll([FromQuery] string? status)
        {
            var projects = _projectService.GetAll();

            if (!string.IsNullOrWhiteSpace(status))
            {
                projects = projects.Where(project => project.Status.Equals(status, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var response = projects.Select(project => new ProjectResponse
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                Status = project.Status,
                CreatedAtUtc = project.CreatedAtUtc
            }).ToList();

            return Ok(response);
        }


        // GET: api/projects/{id}
        [HttpGet("{id:int:min(1)}")]
        public ActionResult<ProjectResponse> GetById([FromRoute] int id)
        {
            var project = _projectService.GetById(id);
            if (project is null)
            {
                return NotFound();
            }

            var response = new ProjectResponse
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                Status = project.Status,
                CreatedAtUtc = project.CreatedAtUtc
            };
            return Ok(response);
        }


        // POST: api/projects
        [HttpPost]
        public ActionResult<ProjectResponse> Create([FromBody] CreateProjectRequest request)
        {
            var project = new Project
            {
                Name = request.Name,
                Description = request.Description,
                Status = request.Status
            };

            var createdProject = _projectService.Create(project);

            var response = new ProjectResponse
            {
                Id = createdProject.Id,
                Name = createdProject.Name,
                Description = createdProject.Description,
                Status = createdProject.Status,
                CreatedAtUtc = createdProject.CreatedAtUtc
            };

            return CreatedAtAction(
                nameof(GetById),
                new
                {
                    id = response.Id
                },
                response);
        }


        // PUT: api/projects/{id}
        [HttpPut("{id:int}")]
        public ActionResult<ProjectResponse> Update([FromRoute] int id, [FromBody] UpdateProjectRequest request)
        {
            var projectToUpdate = new Project
            {
                Name = request.Name,
                Description = request.Description,
                Status = request.Status
            };

            var updatedProject = _projectService.Update(id, projectToUpdate);
            if (updatedProject is null)
            {
                return NotFound();
            }

            var response = new ProjectResponse
            {
                Id = updatedProject.Id,
                Name = updatedProject.Name,
                Description = updatedProject.Description,
                Status = updatedProject.Status,
                CreatedAtUtc = updatedProject.CreatedAtUtc
            };

            return Ok(response);
        }


        // DELETE: api/projects/{id}
        [HttpDelete("{id:int}")]
        public ActionResult<bool> Delete([FromRoute] int id)
        {
            var isDeleted = _projectService.Delete(id);
            if (!isDeleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
