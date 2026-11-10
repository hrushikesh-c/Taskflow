using Microsoft.EntityFrameworkCore;
using Taskflow.Api.Models;

namespace Taskflow.Api.Data;

public class TaskFlowDbContext : DbContext
{
    public TaskFlowDbContext(DbContextOptions<TaskFlowDbContext> options) : base(options)
    {
    }

    public DbSet<Project> Projects { get; set; } = null!;
}