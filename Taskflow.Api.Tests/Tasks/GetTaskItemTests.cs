using System.Net;
using Taskflow.Api.DTOs.Common;
using Taskflow.Api.DTOs.Projects;
using Taskflow.Api.DTOs.Tasks;
using Taskflow.Api.Tests.Infrastructure;

namespace Taskflow.Api.Tests.Tasks;

public class GetTaskItemTests : IntegrationTestBase
{
    [Test]
    public async Task GetAll_SecondPage_ReturnsRemainingTasksInOrder()
    {
        ProjectResponse project = await Client.CreateProjectAsync();
        await Client.CreateTaskItemAsync(project.Id, "First");
        await Client.CreateTaskItemAsync(project.Id, "Second");
        TaskItemResponse third = await Client.CreateTaskItemAsync(project.Id, "Third");

        HttpResponseMessage response = await Client.GetAsync($"/api/v1/projects/{project.Id}/tasks?pageNumber=2&pageSize=2");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        PagedResponse<TaskItemResponse> page = await response.ReadDataAsync<PagedResponse<TaskItemResponse>>();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(page.Items.Select(task => task.Id), Is.EqualTo(new[] { third.Id }));
            Assert.That(page.TotalRecords, Is.EqualTo(3));
            Assert.That(page.TotalPages, Is.EqualTo(2));
        }
    }

    [Test]
    public async Task GetAll_ReturnsOnlyTasksOfThatProject()
    {
        ProjectResponse project = await Client.CreateProjectAsync("Requested");
        ProjectResponse otherProject = await Client.CreateProjectAsync("Other");
        TaskItemResponse task = await Client.CreateTaskItemAsync(project.Id);
        await Client.CreateTaskItemAsync(otherProject.Id);

        HttpResponseMessage response = await Client.GetAsync($"/api/v1/projects/{project.Id}/tasks");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        PagedResponse<TaskItemResponse> page = await response.ReadDataAsync<PagedResponse<TaskItemResponse>>();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(page.Items.Select(item => item.Id), Is.EqualTo(new[] { task.Id }));
            Assert.That(page.TotalRecords, Is.EqualTo(1));
        }
    }
}
