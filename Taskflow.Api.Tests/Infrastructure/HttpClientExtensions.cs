using System.Net.Http.Json;
using Taskflow.Api.DTOs.Projects;
using Taskflow.Api.DTOs.Tasks;
using Taskflow.Api.Models;

namespace Taskflow.Api.Tests.Infrastructure;

public static class HttpClientExtensions
{
    // Arrange helper: creates a project through the API and fails fast if that breaks.
    public static async Task<ProjectResponse> CreateProjectAsync(
        this HttpClient client,
        string name = "Test Project",
        ProjectStatus status = ProjectStatus.Planning)
    {
        CreateProjectRequest request = new() { Name = name, Status = status };

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/v1/projects", request);
        Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created), "Arrange: Creating the project failed.");

        return await response.ReadDataAsync<ProjectResponse>();
    }

    // Arrange helper: creates a task through the API and fails fast if that breaks.
    public static async Task<TaskItemResponse> CreateTaskItemAsync(
        this HttpClient client,
        Guid projectId,
        string title = "Test Task")
    {
        CreateTaskItemRequest request = new() { Title = title, Description = "A test task." };

        HttpResponseMessage response = await client.PostAsJsonAsync($"/api/v1/projects/{projectId}/tasks", request);
        Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created), "Arrange: Creating the task failed.");

        return await response.ReadDataAsync<TaskItemResponse>();
    }

    // For bodies the typed DTOs can't express, e.g. an unknown enum name.
    public static async Task<HttpResponseMessage> PostRawJsonAsync(
        this HttpClient client,
        string url,
        string json) => await client.PostAsync(url, new StringContent(json, System.Text.Encoding.UTF8, "application/json"));

    public static async Task<HttpResponseMessage> PutRawJsonAsync(
        this HttpClient client,
        string url,
        string json) => await client.PutAsync(url, new StringContent(json, System.Text.Encoding.UTF8, "application/json"));
}
