using System.Net;
using System.Net.Http.Json;
using Taskflow.Api.DTOs.Projects;
using Taskflow.Api.DTOs.Tasks;
using Taskflow.Api.Tests.Infrastructure;

namespace Taskflow.Api.Tests.Tasks;

public class DeleteTaskItemTests : IntegrationTestBase
{
    [Test]
    public async Task Delete_ExistingTaskItem_ReturnsNoContentAndRemovesIt()
    {
        ProjectResponse project = await Client.CreateProjectAsync();
        string tasksUrl = $"/api/Projects/{project.Id}/TaskItems";

        CreateTaskItemRequest request = new() { Title = "Task", Description = "A test task." };
        HttpResponseMessage createResponse = await Client.PostAsJsonAsync(tasksUrl, request);
        Assert.That(createResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created), "Arrange: creating the task failed.");
        TaskItemResponse task = await createResponse.ReadDataAsync<TaskItemResponse>();
        string url = $"{tasksUrl}/{task.Id}";

        HttpResponseMessage response = await Client.DeleteAsync(url);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
        Assert.That(await response.Content.ReadAsStringAsync(), Is.Empty);

        HttpResponseMessage getResponse = await Client.GetAsync(url);
        Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }
}
