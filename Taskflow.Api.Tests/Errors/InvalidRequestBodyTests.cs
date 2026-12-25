using System.Net;
using System.Text.Json;
using Taskflow.Api.Tests.Infrastructure;

namespace Taskflow.Api.Tests.Errors;

public class InvalidRequestBodyTests : IntegrationTestBase
{
    // The last case has valid JSON: a null for a non-nullable string must stay a 400, not reach the database.
    [TestCase("{ bad", "$")]
    [TestCase("", "")]
    [TestCase("""{"name":"x","status":"Nope"}""", "$.status")]
    [TestCase("""{"name":5}""", "$.name")]
    [TestCase("""{"name":"x","description":null}""", "Description")]
    public async Task Create_WithInvalidBody_ReturnsOnlyTheRealErrorWithoutTypeNames(string json, string expectedKey)
    {
        HttpResponseMessage response = await Client.PostRawJsonAsync("/api/v1/projects", json);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument problem = JsonDocument.Parse(body);
        string[] errorKeys = problem.RootElement.GetProperty("errors").EnumerateObject().Select(error => error.Name).ToArray();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(errorKeys, Is.EqualTo(new[] { expectedKey }));
            Assert.That(body, Does.Not.Contain("Taskflow.Api"));
            Assert.That(body, Does.Not.Contain("System."));
        }
    }
}
