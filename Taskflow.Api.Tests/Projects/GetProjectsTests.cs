using System.Net;
using Taskflow.Api.DTOs.Common;
using Taskflow.Api.DTOs.Projects;
using Taskflow.Api.Models;
using Taskflow.Api.Tests.Infrastructure;

namespace Taskflow.Api.Tests.Projects;

public class GetProjectsTests : IntegrationTestBase
{
    [Test]
    public async Task GetAll_WhenNoProjects_ReturnsEmptyPage()
    {
        HttpResponseMessage response = await Client.GetAsync("/api/v1/projects");
        Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

        PagedResponse<ProjectResponse> page = await response.ReadDataAsync<PagedResponse<ProjectResponse>>();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(page.Items, Is.Empty);
            Assert.That(page.TotalRecords, Is.EqualTo(0));
            // Not a default value, so this fails if the body has a different shape
            Assert.That(page.PageNumber, Is.EqualTo(1));
        }
    }

    [Test]
    public async Task GetAll_FilteredByStatus_ReturnsOnlyMatching()
    {
        await Client.CreateProjectAsync("Active one", ProjectStatus.Active);
        ProjectResponse completed = await Client.CreateProjectAsync("Done one", ProjectStatus.Completed);

        HttpResponseMessage response = await Client.GetAsync("/api/v1/projects?status=completed");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        PagedResponse<ProjectResponse> page = await response.ReadDataAsync<PagedResponse<ProjectResponse>>();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(page.TotalRecords, Is.EqualTo(1));
            Assert.That(page.Items.Single().Id, Is.EqualTo(completed.Id));
        }
    }

    [Test]
    public async Task GetAll_WithUnknownStatus_ReturnsBadRequest()
    {
        HttpResponseMessage response = await Client.GetAsync("/api/v1/projects?status=Foo");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }
}
