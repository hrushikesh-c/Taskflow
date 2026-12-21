using Testcontainers.PostgreSql;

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
    }

    [OneTimeTearDown]
    public async Task StopDatabaseAsync() => await _container.DisposeAsync();
}