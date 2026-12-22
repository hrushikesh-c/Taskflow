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
        string url = $"/api/projects/{project.Id}/taskItems";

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
}
