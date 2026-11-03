using Microsoft.AspNetCore.Mvc;

namespace Taskflow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProjects()
        {
            return Ok(new[]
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
                }
            });
        }

        [HttpGet("test-error")]
        public IActionResult TestError()
        {
            throw new InvalidOperationException("Something went wrong while processing the project.");
        }
    }
}
