using System.Net;
using Taskflow.Api.DTOs.Projects;
using Taskflow.Api.Tests.Infrastructure;

namespace Taskflow.Api.Tests.Projects;

public class DeleteProjectTests : IntegrationTestBase
{
    [Test]
    public async Task Delete_ExistingProject_ReturnsNoContentAndRemovesIt()
    {
        ProjectResponse project = await Client.CreateProjectAsync();
        string url = $"/api/v1/projects/{project.Id}";

        HttpResponseMessage response = await Client.DeleteAsync(url);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
        Assert.That(await response.Content.ReadAsStringAsync(), Is.Empty);

        HttpResponseMessage getResponse = await Client.GetAsync(url);
        Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }
}
