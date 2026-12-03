using Microsoft.AspNetCore.Mvc;
using Taskflow.Api.DTOs.Common;
using Taskflow.Api.DTOs.Tasks;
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


    // POST: api/projects/{projectId}/taskItems
    [HttpPost]
    public async Task<ActionResult<ApiResponse<TaskItemResponse>>> Create([FromRoute] int projectId, [FromBody] CreateTaskItemRequest request)
    {
        var taskItem = new TaskItem() {
            Title = request.Title,
            Description = request.Description,
            Status = request.Status,
            DueDate = request.DueDate
        };

        var createdTaskItem = await _taskItemService.CreateAsync(projectId, taskItem);

        if(createdTaskItem is null)
        {
            var errorResponse = new ApiResponse<TaskItemResponse> {
                Success = false,
                Message = "Project not found.",
                Data = null
            };

            return NotFound(errorResponse);
        }

        var response = new TaskItemResponse {
            Id = createdTaskItem.Id,
            Title = createdTaskItem.Title,
            Description = createdTaskItem.Description,
            Status = createdTaskItem.Status,
            DueDate = createdTaskItem.DueDate
        };

        var apiResponse = new ApiResponse<TaskItemResponse> {
            Success = true,
            Message = "TaskItem created successfully.",
            Data = response
        };

        return Created($"/api/projects/{projectId}/taskItems/{createdTaskItem.Id}", apiResponse);
    }


    // GET: api/projects/{projectID}/taskItems
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<TaskItemResponse>>>> GetAll([FromRoute] int projectId)
    {
        var taskItems = await _taskItemService.GetAllByProjectIdAsync(projectId);

        if(taskItems is null)
        {
            var errorResponse = new ApiResponse<List<TaskItemResponse>> {
                Success = false,
                Message = "Project not found.",
                Data = null
            };

            return NotFound(errorResponse);
        }

        var response = taskItems.Select(taskItem => new TaskItemResponse {
            Id = taskItem.Id,
            Title = taskItem.Title,
            Description = taskItem.Description,
            Status = taskItem.Status,
            DueDate = taskItem.DueDate
        }).ToList();
        
        var apiResponse = new ApiResponse<List<TaskItemResponse>> {
            Success = true,
            Message = "TaskItems retrieved successfully",
            Data = response
        };

        return Ok(apiResponse);
    }


    // GET: api/projects/{projectId}/taskItems/{taskItemId}
    [HttpGet("{taskItemId:int:min(1)}")]
    public async Task<ActionResult<ApiResponse<TaskItemResponse>>> GetById([FromRoute] int projectId, [FromRoute] int taskItemId)
    {
        var taskItem = await _taskItemService.GetByIdAsync(projectId, taskItemId);

        if (taskItem is null)
        {
            var errorResponse = new ApiResponse<TaskItemResponse> {
                Success = false,
                Message = "TaskItem not found.",
                Data = null
            };

            return NotFound(errorResponse);
        }

        var response = new TaskItemResponse {
            Id = taskItem.Id,
            Title = taskItem.Title,
            Description = taskItem.Description,
            Status = taskItem.Status,
            DueDate = taskItem.DueDate
        };

        var apiResponse = new ApiResponse<TaskItemResponse> {
            Success = true,
            Message = "TaskItem retrieved successfully.",
            Data = response
        };

        return Ok(apiResponse);
    }

    // PUT: api/projects/{projectId}/taskItems/{taskItemId}
    [HttpPut("{taskItemId:int:min(1)}")]
    public async Task<ActionResult<ApiResponse<TaskItemResponse>>> Update([FromRoute] int projectId, [FromRoute] int taskItemId, [FromBody] UpdateTaskItemRequest request)
    {
        var updatedTaskItem = new TaskItem() {
            Title = request.Title,
            Description = request.Description,
            Status = request.Status,
            DueDate = request.DueDate
        };

        var taskItem = await _taskItemService.UpdateAsync(projectId, taskItemId, updatedTaskItem);

        if(taskItem is null)
        {
            var errorResponse = new ApiResponse<TaskItemResponse> {
                Success = false,
                Message = "TaskItem not found.",
                Data = null
            };

            return NotFound(errorResponse);
        }

        var response = new TaskItemResponse {
            Id = taskItem.Id,
            Title = taskItem.Title,
            Description = taskItem.Description,
            Status = taskItem.Status,
            DueDate = taskItem.DueDate
        };

        var apiResponse = new ApiResponse<TaskItemResponse> {
            Success = true,
            Message = "TaskItem updated successfully.",
            Data = response
        };

        return Ok(apiResponse);
    }

    // DELETE: api/projects/{projectId}/taskItems/{taskItemId}
    [HttpDelete("{taskItemId:int:min(1)}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete([FromRoute] int projectId, [FromRoute] int taskItemId)
    {
        bool isDeleted = await _taskItemService.DeleteAsync(projectId, taskItemId);

        if(!isDeleted)
        {
            var errorResponse = new ApiResponse<bool> {
                Success = false,
                Message = "TaskItem not found.",
                Data = false
            };

            return NotFound(errorResponse);
        }

        var apiResponse = new ApiResponse<bool> {
            Success = true,
            Message = "TaskItem deleted successfully.",
            Data = true
        };

        return Ok(apiResponse);
    }
}