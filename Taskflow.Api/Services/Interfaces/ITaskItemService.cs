using Taskflow.Api.DTOs.Common;
using Taskflow.Api.Models;

namespace Taskflow.Api.Services.Interfaces;

public interface ITaskItemService
{
    public Task<TaskItem?> CreateAsync(int projectId, TaskItem taskItem);

    public Task<TaskItem?> GetByIdAsync(int projectId, int taskItemId);

    public Task<PagedResponse<TaskItem>?> GetAllByProjectIdAsync(int projectId, PaginationParameters pagination);

    public Task<TaskItem?> UpdateAsync(int projectId, int taskItemId, TaskItem updatedTaskItem);

    public Task<bool> DeleteAsync(int projectId, int taskItemId);
}
