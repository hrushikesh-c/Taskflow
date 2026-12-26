using System.Net;
using System.Net.Http.Json;
using Taskflow.Api.DTOs.Projects;
using Taskflow.Api.DTOs.Tasks;
using Taskflow.Api.Tests.Infrastructure;

namespace Taskflow.Api.Tests.Tasks;

public class CreateTaskItemTests : IntegrationTestBase
{
    [Test]
    public async Task Create_WithValidRequest_ReturnsCreatedTask()
    {
        ProjectResponse project = await Client.CreateProjectAsync();
        string url = $"/api/v1/projects/{project.Id}/tasks";
        CreateTaskItemRequest request = new() { Title = "Task", Description = "A test task." };

        HttpResponseMessage response = await Client.PostAsJsonAsync(url, request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        TaskItemResponse created = await response.ReadDataAsync<TaskItemResponse>();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(created.Id.Version, Is.EqualTo(7));
            Assert.That(created.Title, Is.EqualTo(request.Title));
            Assert.That(response.Headers.Location?.AbsolutePath, Is.EqualTo($"{url}/{created.Id}"));
        }
    }

    [Test]
    public async Task Create_WithPlainDueDate_StoresTheSameDay()
    {
        ProjectResponse project = await Client.CreateProjectAsync();

        HttpResponseMessage response = await Client.PostRawJsonAsync(
            $"/api/v1/projects/{project.Id}/tasks",
            """{"title":"Task","description":"A test task.","dueDate":"2026-12-15"}""");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));

        // Read it back: the POST response comes from memory, not from the database.
        string body = await Client.GetStringAsync(response.Headers.Location);
        Assert.That(body, Does.Contain("\"dueDate\":\"2026-12-15\""));
    }

    // A due date is a calendar day, so a time is rejected instead of being dropped silently.
    [TestCase("2026-12-15T00:00:00Z")]
    [TestCase("2026-12-15T10:00:00+05:30")]
    [TestCase("2026-12-15T10:00:00")]
    public async Task Create_WithTimeInDueDate_ReturnsBadRequest(string dueDate)
    {
        ProjectResponse project = await Client.CreateProjectAsync();
        string json = $$"""{"title":"Task","description":"A test task.","dueDate":"{{dueDate}}"}""";

        HttpResponseMessage response = await Client.PostRawJsonAsync($"/api/v1/projects/{project.Id}/tasks", json);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }
}
