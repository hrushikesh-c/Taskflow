using Microsoft.AspNetCore.Mvc;

namespace Taskflow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private static readonly List<object> Projects = new()
        {
            new
            {
                Id = 1,
                Name = "Taskflow API",
                Status = "Active"
            },
            new
            {
                Id = 2,
                Name = "Taskflow Web",
                Status = "Planning"
            },
            new
            {
                Id = 3,
                Name = "Taskflow Mobile",
                Status = "Active"
            }
        };

        [HttpGet("test-error")]
        public IActionResult TestError()
        {
            throw new InvalidOperationException("Something went wrong while processing the project.");
        }

        // GET: api/projects
        [HttpGet]
        public IActionResult GetProjects()
        {
            return Ok(Projects);
        }

        // GET: api/projects/{id}
        [HttpGet("{id:int:min(1)}")]
        public IActionResult GetProject(int id)
        {
            return Ok(new
            {
                Id = id,
                Name = $"Project {id}"
            });
        }

        // GET: api/projects/search?status=Active
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string status)
        {
            return Ok(new
            {
                SearchStatus = status,
                Results = Projects
            });
        }

        // GET: api/projects/paginated?page=1&pageSize=10
        [HttpGet("paginated")]
        public IActionResult GetPaginated([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            return Ok(new
            {
                Page = page,
                PageSize = pageSize,
                Results = Projects
            });
        }

        // GET: api/projects/status/Active
        [HttpGet("status/{status:alpha}")]
        public IActionResult GetProjectsByStatus(string status)
        {
            return Ok(new
            {
                Status = status,
                Results = Projects
            });
        }
    }
}
