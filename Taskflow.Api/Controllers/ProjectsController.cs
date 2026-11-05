using Microsoft.AspNetCore.Mvc;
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

        [HttpGet]
        public IActionResult GetAll()
        {
            var projects = _projectService.GetAll();
            return Ok(projects);
        }

        [HttpGet("{id:int:min(1)}")]
        public IActionResult GetById(int id)
        {
            var project = _projectService.GetById(id);
            if (project is null)
            {
                return NotFound();
            }
            return Ok(project);
        }

        [HttpPost]
        public IActionResult Create(Project project)
        {
            var createdProject = _projectService.Create(project);
            return CreatedAtAction(
                nameof(GetById),
                new
                {
                    id = createdProject.Id
                },
                createdProject);
        }
    }
}
