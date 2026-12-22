using Microsoft.AspNetCore.Mvc;
using Taskflow.Api.DTOs.Common;
using Taskflow.Api.DTOs.Tasks;
using Taskflow.Api.Helpers;
using Taskflow.Api.Models;
using Taskflow.Api.Services.Interfaces;

namespace Taskflow.Api.Controllers;

[ApiController]
[Route("api/projects/{projectId:int:min(1)}/[controller]")]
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

    // POST: api/projects/{projectId}/taskItems
    [HttpPost]
    public async Task<ActionResult<ApiResponse<TaskItemResponse>>> Create([FromRoute] int projectId, [FromBody] CreateTaskItemRequest request)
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
            var errorResponse = ApiResponseHelper.CreateErrorResponse<TaskItemResponse>("Project not found.");

            return NotFound(errorResponse);
        }

        var response = MapToResponse(createdTaskItem);

        var apiResponse = ApiResponseHelper.CreateSuccessResponse(response, "TaskItem created successfully.");

        return CreatedAtAction(
            nameof(GetById),
            new { projectId, taskItemId = response.Id },
            apiResponse);
    }

    // GET: api/projects/{projectID}/taskItems
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<TaskItemResponse>>>> GetAll([FromRoute] int projectId)
    {
        var taskItems = await _taskItemService.GetAllByProjectIdAsync(projectId);

        if (taskItems is null)
        {
            var errorResponse = ApiResponseHelper.CreateErrorResponse<List<TaskItemResponse>>("Project not found.");

            return NotFound(errorResponse);
        }

        var response = taskItems.Select(MapToResponse).ToList();

        var apiResponse = ApiResponseHelper.CreateSuccessResponse(response, "TaskItems retrieved successfully.");

        return Ok(apiResponse);
    }

    // GET: api/projects/{projectId}/taskItems/{taskItemId}
    [HttpGet("{taskItemId:int:min(1)}")]
    public async Task<ActionResult<ApiResponse<TaskItemResponse>>> GetById([FromRoute] int projectId, [FromRoute] int taskItemId)
    {
        var taskItem = await _taskItemService.GetByIdAsync(projectId, taskItemId);

        if (taskItem is null)
        {
            var errorResponse = ApiResponseHelper.CreateErrorResponse<TaskItemResponse>("TaskItem not found.");

            return NotFound(errorResponse);
        }

        var response = MapToResponse(taskItem);

        var apiResponse = ApiResponseHelper.CreateSuccessResponse(response, "TaskItem retrieved successfully.");

        return Ok(apiResponse);
    }

    // PUT: api/projects/{projectId}/taskItems/{taskItemId}
    [HttpPut("{taskItemId:int:min(1)}")]
    public async Task<ActionResult<ApiResponse<TaskItemResponse>>> Update([FromRoute] int projectId, [FromRoute] int taskItemId, [FromBody] UpdateTaskItemRequest request)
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
            var errorResponse = ApiResponseHelper.CreateErrorResponse<TaskItemResponse>("TaskItem not found.");

            return NotFound(errorResponse);
        }

        var response = MapToResponse(taskItem);

        var apiResponse = ApiResponseHelper.CreateSuccessResponse(response, "TaskItem updated successfully.");

        return Ok(apiResponse);
    }

    // DELETE: api/projects/{projectId}/taskItems/{taskItemId}
    [HttpDelete("{taskItemId:int:min(1)}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete([FromRoute] int projectId, [FromRoute] int taskItemId)
    {
        bool isDeleted = await _taskItemService.DeleteAsync(projectId, taskItemId);

        if (!isDeleted)
        {
            var errorResponse = ApiResponseHelper.CreateErrorResponse<bool>("TaskItem not found.");

            return NotFound(errorResponse);
        }

        var apiResponse = ApiResponseHelper.CreateSuccessResponse(true, "TaskItem deleted successfully.");

        return Ok(apiResponse);
    }
}
