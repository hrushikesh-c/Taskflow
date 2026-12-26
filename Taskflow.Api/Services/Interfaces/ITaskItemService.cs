using Taskflow.Api.DTOs.Common;
using Taskflow.Api.Models;

namespace Taskflow.Api.Services.Interfaces;

public interface ITaskItemService
{
    public Task<TaskItem?> CreateAsync(Guid projectId, TaskItem taskItem);

    public Task<TaskItem?> GetByIdAsync(Guid projectId, Guid taskItemId);

    public Task<PagedResponse<TaskItem>?> GetAllByProjectIdAsync(Guid projectId, PaginationParameters pagination);

    public Task<TaskItem?> UpdateAsync(Guid projectId, Guid taskItemId, TaskItem updatedTaskItem);

    public Task<bool> DeleteAsync(Guid projectId, Guid taskItemId);
}
