using System.Net.Http.Json;
using Taskflow.Api.DTOs.Common;
using Taskflow.Api.DTOs.Projects;
using Taskflow.Api.Tests.Infrastructure;

namespace Taskflow.Api.Tests.Projects;

public class GetProjectsTests : IntegrationTestBase
{
    [Test]
    public async Task GetAll_WhenNoProjects_ReturnsEmptyPage()
    {
        HttpResponseMessage response = await Client.GetAsync("/api/projects");
        Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

        ApiResponse<PagedResponse<ProjectResponse>>? body = await response.Content.ReadFromJsonAsync<ApiResponse<PagedResponse<ProjectResponse>>>();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(body!.Success, Is.True);
            Assert.That(body.Data!.Items, Is.Empty);
            Assert.That(body.Data!.TotalRecords, Is.EqualTo(0));
        }
    }
}