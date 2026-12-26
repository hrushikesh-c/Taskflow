using System.Net;
using System.Text;
using System.Text.Json;
using Taskflow.Api.Tests.Infrastructure;

namespace Taskflow.Api.Tests.Errors;

public class NotFoundTests : IntegrationTestBase
{
    // Valid for every PUT and POST endpoint, because unknown properties are ignored.
    // An invalid body would return 400 before the action runs.
    private const string ValidBody =
        """{"name":"x","title":"Some task","description":"Some description","status":"Completed"}""";

    private const string MissingId = "01900000-0000-7000-8000-000000000000";

    [TestCase("GET", $"/api/v1/projects/{MissingId}", "Project not found.")]
    [TestCase("PUT", $"/api/v1/projects/{MissingId}", "Project not found.")]
    [TestCase("DELETE", $"/api/v1/projects/{MissingId}", "Project not found.")]
    [TestCase("GET", $"/api/v1/projects/{MissingId}/tasks", "Project not found.")]
    [TestCase("POST", $"/api/v1/projects/{MissingId}/tasks", "Project not found.")]
    [TestCase("GET", $"/api/v1/projects/{MissingId}/tasks/{MissingId}", "Task not found.")]
    [TestCase("PUT", $"/api/v1/projects/{MissingId}/tasks/{MissingId}", "Task not found.")]
    [TestCase("DELETE", $"/api/v1/projects/{MissingId}/tasks/{MissingId}", "Task not found.")]
    public async Task MissingResource_ReturnsProblemDetailsWithDetail(string method, string url, string expectedDetail)
    {
        HttpResponseMessage response = await SendAsync(method, url);

        using JsonDocument problem = await ReadProblemAsync(response, HttpStatusCode.NotFound);
        Assert.That(problem.RootElement.GetProperty("detail").GetString(), Is.EqualTo(expectedDetail));
    }

    [TestCase("GET", "/api/nope", HttpStatusCode.NotFound)]
    [TestCase("GET", "/api/v1/projects/1", HttpStatusCode.NotFound)]
    [TestCase("PATCH", $"/api/v1/projects/{MissingId}", HttpStatusCode.MethodNotAllowed)]
    public async Task RequestWithoutEndpoint_ReturnsProblemDetails(string method, string url, HttpStatusCode expectedStatus)
    {
        HttpResponseMessage response = await SendAsync(method, url);

        using JsonDocument problem = await ReadProblemAsync(response, expectedStatus);
        Assert.That(problem.RootElement.GetProperty("status").GetInt32(), Is.EqualTo((int)expectedStatus));
    }

    private async Task<HttpResponseMessage> SendAsync(string method, string url)
    {
        using HttpRequestMessage request = new(new HttpMethod(method), url);

        if (method is "POST" or "PUT")
        {
            request.Content = new StringContent(ValidBody, Encoding.UTF8, "application/json");
        }

        return await Client.SendAsync(request);
    }

    // Checks what every error response has in common, then returns the body for further checks.
    private static async Task<JsonDocument> ReadProblemAsync(HttpResponseMessage response, HttpStatusCode expectedStatus)
    {
        Assert.That(response.StatusCode, Is.EqualTo(expectedStatus));
        Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));

        JsonDocument problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        string correlationId = response.Headers.GetValues("X-Correlation-ID").Single();
        Assert.That(problem.RootElement.GetProperty("traceId").GetString(), Is.EqualTo(correlationId));

        return problem;
    }
}
