namespace Taskflow.Api.Tests.Infrastructure;

public abstract class IntegrationTestBase
{
    protected TaskflowApiFactory Factory { get; private set; } = null!;

    protected HttpClient Client { get; private set; } = null!;

    [OneTimeSetUp]
    public void StartApi()
    {
        Factory = new TaskflowApiFactory();
        Client = Factory.CreateClient();
    }

    [SetUp]
    public async Task ResetDatabaseAsync() => await DatabaseFixture.ResetDatabaseAsync();

    [OneTimeTearDown]
    public void StopApi()
    {
        Client?.Dispose();
        Factory?.Dispose();
    }
}
