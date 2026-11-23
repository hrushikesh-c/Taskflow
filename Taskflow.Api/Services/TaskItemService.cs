using Microsoft.EntityFrameworkCore;
using Taskflow.Api.Data;
using Taskflow.Api.Models;
using Taskflow.Api.Services.Interfaces;

namespace Taskflow.Api.Services;

public class TaskItemService : ITaskItemService
{
    private readonly TaskFlowDbContext _context; 

    public TaskItemService(TaskFlowDbContext context)
    {
        _context = context;
    }


    // Retrieve all TaskItems belonging to a project
    public async Task<List<TaskItem>?> GetAllByProjectIdAsync(int projectId)
    {
        bool projectExist = await _context.Projects.AnyAsync(p => p.Id == projectId);

        if(!projectExist) return null;

        return await _context.TaskItems
            .AsNoTracking()
            .Where(p => p.ProjectId == projectId)
            .OrderBy(i => i.Id)
            .ToListAsync();
    }


    // Create a TaskItem under an existing project
    public async Task<TaskItem?> CreateAsync(int projectId, TaskItem taskItem)
    {
        bool projectExist = await _context.Projects.AnyAsync(p => p.Id == projectId);

        if (!projectExist) return null;

        taskItem.ProjectId = projectId;

        await _context.TaskItems.AddAsync(taskItem);
        await _context.SaveChangesAsync();

        return taskItem;
    }


    // Retrieve a TaskItem belonging to a specific project
    public async Task<TaskItem?> GetByIdAsync(int projectId, int taskItemId)
    {
        return await _context.TaskItems
            .AsNoTracking()
            .FirstOrDefaultAsync(i => 
                i.Id == taskItemId && 
                i.ProjectId == projectId);
    }
    
    
    // Update an existing TaskItem
    public async Task<TaskItem?> UpdateAsync(int projectId, int taskItemId, TaskItem updatedTaskItem)
    {
        var existingTaskItem = await _context.TaskItems
            .FirstOrDefaultAsync(i => 
                i.Id == taskItemId && 
                i.ProjectId == projectId);

        if(existingTaskItem is null) return null;

        existingTaskItem.Id = updatedTaskItem.Id;
        existingTaskItem.Title = updatedTaskItem.Title;
        existingTaskItem.Description = updatedTaskItem.Description;
        existingTaskItem.DueDate = updatedTaskItem.DueDate;

        await _context.SaveChangesAsync();

        return existingTaskItem;
    }


    // Delete a TaskItem belonging to a specific project
    public async Task<bool> DeleteAsync(int projectId, int taskItemId)
    {
        var taskItem = await _context.TaskItems
            .FirstOrDefaultAsync(i => 
                i.Id == taskItemId && 
                i.ProjectId == projectId);

        if(taskItem is null) return false;

        _context.TaskItems.Remove(taskItem);
        await _context.SaveChangesAsync();

        return true;
    }
}