using System.Net;
using System.Net.Http.Json;
using Taskflow.Api.DTOs.Projects;
using Taskflow.Api.Models;
using Taskflow.Api.Tests.Infrastructure;

namespace Taskflow.Api.Tests.Projects;

public class CreateProjectTests : IntegrationTestBase
{
    private const string Url = "/api/v1/projects";

    [Test]
    public async Task Create_WithValidRequest_ReturnsCreatedProject()
    {
        CreateProjectRequest request = new CreateProjectRequest
        {
            Name = "New Project",
            Description = "A new project.",
            Status = ProjectStatus.Active
        };

        HttpResponseMessage response = await Client.PostAsJsonAsync(Url, request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        ProjectResponse created = await response.ReadDataAsync<ProjectResponse>();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(created.Id.Version, Is.EqualTo(7));
            Assert.That(created.Name, Is.EqualTo(request.Name));
            Assert.That(created.Description, Is.EqualTo(request.Description));
            Assert.That(created.Status, Is.EqualTo(request.Status));
            Assert.That(response.Headers.Location?.AbsolutePath, Is.EqualTo($"/api/v1/projects/{created.Id}"));
        }
    }

    [TestCase(ProjectStatus.Completed)]
    [TestCase(ProjectStatus.OnHold)]
    [TestCase(ProjectStatus.Archived)]
    public async Task Create_WithNewStatus_Succeeds(ProjectStatus status)
    {
        CreateProjectRequest request = new() { Name = "Project", Status = status };

        HttpResponseMessage response = await Client.PostAsJsonAsync(Url, request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        ProjectResponse created = await response.ReadDataAsync<ProjectResponse>();
        Assert.That(created.Status, Is.EqualTo(request.Status));
    }

    [Test]
    public async Task Create_WithoutStatus_DefaultsToPlanning()
    {
        HttpResponseMessage response = await Client.PostRawJsonAsync(Url, """{"name":"Project"}""");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        ProjectResponse created = await response.ReadDataAsync<ProjectResponse>();
        Assert.That(created.Status, Is.EqualTo(ProjectStatus.Planning));
    }

    [Test]
    public async Task Create_WithLowercaseStatus_IsAccepted()
    {
        HttpResponseMessage response = await Client.PostRawJsonAsync(Url, """{"name":"Project","status":"onHold"}""");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        ProjectResponse created = await response.ReadDataAsync<ProjectResponse>();
        Assert.That(created.Status, Is.EqualTo(ProjectStatus.OnHold));
    }

    // "1" is a valid enum number; allowIntegerValues: false must still reject it.
    [TestCase("\"Foo\"")]
    [TestCase("\"\"")]
    [TestCase("1")]
    [TestCase("null")]
    public async Task Create_WithInvalidStatus_ReturnsBadRequest(string statusJson)
    {
        string json = $$"""{"name":"Project","status":{{statusJson}}}""";

        HttpResponseMessage response = await Client.PostRawJsonAsync(Url, json);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    public async Task Create_ResponseSerializesStatusAsString()
    {
        HttpResponseMessage response = await Client.PostAsJsonAsync(Url, new CreateProjectRequest { Name = "Project", Status = ProjectStatus.OnHold });

        string body = await response.Content.ReadAsStringAsync();
        Assert.That(body, Does.Contain("\"status\":\"OnHold\""));
    }
}
