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
}
