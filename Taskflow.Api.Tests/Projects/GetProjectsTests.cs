using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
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

    [TestCase("sortBy=banana", "SortBy")]
    [TestCase("sortOrder=banana", "SortOrder")]
    public async Task GetAll_WithUnknownSorting_ReturnsBadRequest(string query, string expectedKey)
    {
        HttpResponseMessage response = await Client.GetAsync($"/api/v1/projects?{query}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        ValidationProblemDetails? problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.That(problem!.Errors.Keys, Is.EqualTo(new[] { expectedKey }));
    }

    [TestCase("sortBy=name", new[] { "A", "B", "C" })]
    [TestCase("sortBy=name&sortOrder=desc", new[] { "C", "B", "A" })]
    [TestCase("sortBy=NAME&sortOrder=DESC", new[] { "C", "B", "A" })]
    [TestCase("", new[] { "B", "C", "A" })]
    public async Task GetAll_WithSorting_ReturnsProjectsInOrder(string query, string[] expectedNames)
    {
        // Neither ascending nor descending, so the default ID order can't pass a name test by accident
        await Client.CreateProjectAsync("B");
        await Client.CreateProjectAsync("C");
        await Client.CreateProjectAsync("A");

        HttpResponseMessage response = await Client.GetAsync($"/api/v1/projects?{query}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        PagedResponse<ProjectResponse> page = await response.ReadDataAsync<PagedResponse<ProjectResponse>>();
        Assert.That(page.Items.Select(project => project.Name), Is.EqualTo(expectedNames));
    }

    [Test]
    public async Task GetAll_WithHugePageNumber_ReturnsBadRequest()
    {
        HttpResponseMessage response = await Client.GetAsync("/api/v1/projects?pageNumber=2147483647&pageSize=100");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        ValidationProblemDetails? problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.That(problem!.Errors.Keys, Is.EqualTo(new[] { "PageNumber" }));
    }

    [Test]
    public async Task GetAll_WithLargestAllowedPage_ReturnsEmptyPage()
    {
        HttpResponseMessage response = await Client.GetAsync("/api/v1/projects?pageNumber=1000000&pageSize=100");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        PagedResponse<ProjectResponse> page = await response.ReadDataAsync<PagedResponse<ProjectResponse>>();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(page.Items, Is.Empty);
            Assert.That(page.PageNumber, Is.EqualTo(1_000_000));
        }
    }
}
