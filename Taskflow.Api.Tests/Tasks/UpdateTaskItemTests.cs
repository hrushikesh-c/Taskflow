using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Taskflow.Api.DTOs.Projects;
using Taskflow.Api.DTOs.Tasks;
using Taskflow.Api.Models;
using Taskflow.Api.Tests.Infrastructure;

namespace Taskflow.Api.Tests.Tasks;

public class UpdateTaskItemTests : IntegrationTestBase
{
    [Test]
    public async Task Update_WithoutStatus_ReturnsBadRequest()
    {
        ProjectResponse project = await Client.CreateProjectAsync();
        string url = $"/api/v1/projects/{project.Id}/tasks";

        CreateTaskItemRequest request = new() { Title = "Task", Description = "A test task.", Status = TaskItemStatus.InProgress };
        HttpResponseMessage createResponse = await Client.PostAsJsonAsync(url, request);
        Assert.That(createResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created), "Arrange: creating the task failed.");
        TaskItemResponse task = await createResponse.ReadDataAsync<TaskItemResponse>();

        HttpResponseMessage response = await Client.PutRawJsonAsync($"{url}/{task.Id}", """{"title":"Renamed","description":"A renamed task."}""");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

        // Title and description are valid, so the missing status must be the only error.
        ValidationProblemDetails? problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.That(problem!.Errors.Keys, Is.EqualTo(new[] { "Status" }));
    }

    [Test]
    public async Task Update_WithPlainDueDate_StoresTheSameDay()
    {
        ProjectResponse project = await Client.CreateProjectAsync();
        TaskItemResponse task = await Client.CreateTaskItemAsync(project.Id);
        string url = $"/api/v1/projects/{project.Id}/tasks/{task.Id}";

        HttpResponseMessage response = await Client.PutRawJsonAsync(
            url,
            """{"title":"Task","description":"A test task.","status":"Pending","dueDate":"2026-12-15"}""");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        string body = await Client.GetStringAsync(url);
        Assert.That(body, Does.Contain("\"dueDate\":\"2026-12-15\""));
    }
}
