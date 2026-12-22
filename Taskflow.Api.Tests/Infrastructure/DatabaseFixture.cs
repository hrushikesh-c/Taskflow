using Microsoft.EntityFrameworkCore;
using Taskflow.Api.Data;
using Testcontainers.PostgreSql;

// Root namespace on purpose: a SetUpFixture only covers tests in its namespace and below.
namespace Taskflow.Api.Tests;

[SetUpFixture]
public class DatabaseFixture
{
    public static string ConnectionString { get; private set; } = string.Empty;

    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:19").Build();

    [OneTimeSetUp]
    public async Task StartDatabaseAsync()
    {
        await _container.StartAsync();
        ConnectionString = _container.GetConnectionString();

        await using TaskflowDbContext context = CreateDbContext();
        await context.Database.MigrateAsync();
    }

    [OneTimeTearDown]
    public async Task StopDatabaseAsync() => await _container.DisposeAsync();

    public static async Task ResetDatabaseAsync()
    {
        await using TaskflowDbContext context = CreateDbContext();
        await context.Database.ExecuteSqlRawAsync("TRUNCATE TABLE \"TaskItems\", \"Projects\" RESTART IDENTITY CASCADE;");
    }

    private static TaskflowDbContext CreateDbContext()
    {
        DbContextOptions<TaskflowDbContext> options = new DbContextOptionsBuilder<TaskflowDbContext>()
            .UseNpgsql(ConnectionString)
            .Options;

        return new TaskflowDbContext(options);
    }
}
