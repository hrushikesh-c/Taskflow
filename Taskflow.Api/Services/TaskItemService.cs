using Microsoft.EntityFrameworkCore;
using Taskflow.Api.Data;
using Taskflow.Api.DTOs.Common;
using Taskflow.Api.Extensions;
using Taskflow.Api.Models;
using Taskflow.Api.Services.Interfaces;

namespace Taskflow.Api.Services;

public class TaskItemService : ITaskItemService
{
    private readonly TaskflowDbContext _context;

    public TaskItemService(TaskflowDbContext context)
    {
        _context = context;
    }

    public async Task<TaskItem?> CreateAsync(Guid projectId, TaskItem taskItem)
    {
        bool projectExist = await _context.Projects.AnyAsync(p => p.Id == projectId);

        if (!projectExist)
            return null;

        taskItem.ProjectId = projectId;

        _context.TaskItems.Add(taskItem);

        await _context.SaveChangesAsync();

        return taskItem;
    }

    public async Task<PagedResponse<TaskItem>?> GetAllByProjectIdAsync(Guid projectId, PaginationParameters pagination)
    {
        bool projectExists = await _context.Projects.AnyAsync(p => p.Id == projectId);

        if (!projectExists)
            return null;

        return await _context.TaskItems
            .AsNoTracking()
            .Where(i => i.ProjectId == projectId)
            .OrderBy(i => i.Id)
            .ToPagedResponseAsync(pagination);
    }

    public async Task<TaskItem?> GetByIdAsync(Guid projectId, Guid taskItemId)
    {
        return await _context.TaskItems
            .AsNoTracking()
            .FirstOrDefaultAsync(i =>
                i.Id == taskItemId &&
                i.ProjectId == projectId);
    }

    public async Task<TaskItem?> UpdateAsync(Guid projectId, Guid taskItemId, TaskItem updatedTaskItem)
    {
        var existingTaskItem = await _context.TaskItems
            .FirstOrDefaultAsync(i =>
                i.Id == taskItemId &&
                i.ProjectId == projectId);

        if (existingTaskItem is null)
            return null;

        existingTaskItem.Title = updatedTaskItem.Title;
        existingTaskItem.Description = updatedTaskItem.Description;
        existingTaskItem.Status = updatedTaskItem.Status;
        existingTaskItem.DueDate = updatedTaskItem.DueDate;

        await _context.SaveChangesAsync();

        return existingTaskItem;
    }

    public async Task<bool> DeleteAsync(Guid projectId, Guid taskItemId)
    {
        var taskItem = await _context.TaskItems
            .FirstOrDefaultAsync(i =>
                i.Id == taskItemId &&
                i.ProjectId == projectId);

        if (taskItem is null)
            return false;

        _context.TaskItems.Remove(taskItem);

        await _context.SaveChangesAsync();

        return true;
    }
}
