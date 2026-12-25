using System.Net;
using System.Net.Http.Json;
using Taskflow.Api.DTOs.Projects;
using Taskflow.Api.Models;
using Taskflow.Api.Tests.Infrastructure;

namespace Taskflow.Api.Tests.Projects;

public class UpdateProjectTests : IntegrationTestBase
{
    [Test]
    public async Task Update_WithNewStatus_ChangesStatus()
    {
        ProjectResponse project = await Client.CreateProjectAsync(status: ProjectStatus.Active);
        UpdateProjectRequest request = new() { Name = project.Name, Status = ProjectStatus.Completed };

        HttpResponseMessage response = await Client.PutAsJsonAsync($"/api/v1/projects/{project.Id}", request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        ProjectResponse updated = await response.ReadDataAsync<ProjectResponse>();
        Assert.That(updated.Status, Is.EqualTo(ProjectStatus.Completed));

        // Read it back: the PUT response alone doesn't prove the change was saved.
        HttpResponseMessage getResponse = await Client.GetAsync($"/api/v1/projects/{project.Id}");

        Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        ProjectResponse saved = await getResponse.ReadDataAsync<ProjectResponse>();
        Assert.That(saved.Status, Is.EqualTo(ProjectStatus.Completed));
    }

    [Test]
    public async Task Update_WithoutStatus_ReturnsBadRequest()
    {
        ProjectResponse project = await Client.CreateProjectAsync(status: ProjectStatus.Active);

        HttpResponseMessage response = await Client.PutRawJsonAsync($"/api/v1/projects/{project.Id}", """{"name":"Renamed"}""");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }
}
