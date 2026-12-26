using Microsoft.AspNetCore.Mvc;
using Taskflow.Api.DTOs.Common;
using Taskflow.Api.DTOs.Tasks;
using Taskflow.Api.Models;
using Taskflow.Api.Services.Interfaces;

namespace Taskflow.Api.Controllers;

[ApiController]
[Route("api/v1/projects/{projectId:int:min(1)}/tasks")]
public class TaskItemsController : ControllerBase
{
    private readonly ITaskItemService _taskItemService;

    public TaskItemsController(ITaskItemService taskItemService)
    {
        _taskItemService = taskItemService;
    }

    private static TaskItemResponse MapToResponse(TaskItem taskItem)
    {
        return new TaskItemResponse
        {
            Id = taskItem.Id,
            Title = taskItem.Title,
            Description = taskItem.Description,
            Status = taskItem.Status,
            DueDate = taskItem.DueDate
        };
    }

    [HttpPost]
    public async Task<ActionResult<TaskItemResponse>> Create([FromRoute] int projectId, [FromBody] CreateTaskItemRequest request)
    {
        var taskItem = new TaskItem()
        {
            Title = request.Title,
            Description = request.Description,
            Status = request.Status,
            DueDate = request.DueDate
        };

        var createdTaskItem = await _taskItemService.CreateAsync(projectId, taskItem);

        if (createdTaskItem is null)
        {
            return Problem(detail: "Project not found.", statusCode: StatusCodes.Status404NotFound);
        }

        var response = MapToResponse(createdTaskItem);

        return CreatedAtAction(
            nameof(GetById),
            new { projectId, taskItemId = response.Id },
            response);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<TaskItemResponse>>> GetAll([FromRoute] int projectId, [FromQuery] PaginationParameters pagination)
    {
        var pagedTaskItems = await _taskItemService.GetAllByProjectIdAsync(projectId, pagination);

        if (pagedTaskItems is null)
        {
            return Problem(detail: "Project not found.", statusCode: StatusCodes.Status404NotFound);
        }

        var pagedResponse = new PagedResponse<TaskItemResponse>
        {
            Items = pagedTaskItems.Items.Select(MapToResponse).ToList(),
            PageNumber = pagedTaskItems.PageNumber,
            PageSize = pagedTaskItems.PageSize,
            TotalRecords = pagedTaskItems.TotalRecords,
            TotalPages = pagedTaskItems.TotalPages
        };

        return Ok(pagedResponse);
    }

    [HttpGet("{taskItemId:int:min(1)}")]
    public async Task<ActionResult<TaskItemResponse>> GetById([FromRoute] int projectId, [FromRoute] int taskItemId)
    {
        var taskItem = await _taskItemService.GetByIdAsync(projectId, taskItemId);

        if (taskItem is null)
        {
            return Problem(detail: "Task not found.", statusCode: StatusCodes.Status404NotFound);
        }

        var response = MapToResponse(taskItem);

        return Ok(response);
    }

    [HttpPut("{taskItemId:int:min(1)}")]
    public async Task<ActionResult<TaskItemResponse>> Update([FromRoute] int projectId, [FromRoute] int taskItemId, [FromBody] UpdateTaskItemRequest request)
    {
        var updatedTaskItem = new TaskItem()
        {
            Title = request.Title,
            Description = request.Description,
            Status = request.Status!.Value,
            DueDate = request.DueDate
        };

        var taskItem = await _taskItemService.UpdateAsync(projectId, taskItemId, updatedTaskItem);

        if (taskItem is null)
        {
            return Problem(detail: "Task not found.", statusCode: StatusCodes.Status404NotFound);
        }

        var response = MapToResponse(taskItem);

        return Ok(response);
    }

    [HttpDelete("{taskItemId:int:min(1)}")]
    public async Task<IActionResult> Delete([FromRoute] int projectId, [FromRoute] int taskItemId)
    {
        bool isDeleted = await _taskItemService.DeleteAsync(projectId, taskItemId);

        if (!isDeleted)
        {
            return Problem(detail: "Task not found.", statusCode: StatusCodes.Status404NotFound);
        }

        return NoContent();
    }
}
