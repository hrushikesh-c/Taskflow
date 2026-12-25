using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Taskflow.Api.Tests.Infrastructure;

namespace Taskflow.Api.Tests.Errors;

public class ServerErrorTests : IntegrationTestBase
{
    [Test]
    public async Task UnhandledException_ReturnsProblemDetailsWithoutInternals()
    {
        await using WebApplicationFactory<Program> brokenApi = Factory.WithWebHostBuilder(builder =>
            builder.UseSetting("ConnectionStrings:DefaultConnection", "Host=127.0.0.1; Port=1; Database=none; Username=none"));

        using HttpClient client = brokenApi.CreateClient();

        HttpResponseMessage response = await client.GetAsync("/api/v1/projects");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
        string correlationId = response.Headers.GetValues("X-Correlation-ID").Single();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
            string body = await response.Content.ReadAsStringAsync();
            using JsonDocument problem = JsonDocument.Parse(body);
            string? traceId = problem.RootElement.GetProperty("traceId").GetString();
            Assert.That(traceId, Is.EqualTo(correlationId));
            Assert.That(body, Does.Not.Contain("127.0.0.1"));
        }
    }
}
