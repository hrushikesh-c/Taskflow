using System.Net;
using System.Text.Json;
using Taskflow.Api.Tests.Infrastructure;

namespace Taskflow.Api.Tests.Errors;

public class CorrelationIdTests : IntegrationTestBase
{
    [Test]
    public async Task ValidationError_TraceIdMatchesCorrelationIdHeader()
    {
        HttpResponseMessage response = await Client.PostRawJsonAsync("/api/v1/projects", "{}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        string correlationId = response.Headers.GetValues("X-Correlation-ID").Single();
        using JsonDocument problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        string? traceId = problem.RootElement.GetProperty("traceId").GetString();
        Assert.That(traceId, Is.EqualTo(correlationId));
    }
}
