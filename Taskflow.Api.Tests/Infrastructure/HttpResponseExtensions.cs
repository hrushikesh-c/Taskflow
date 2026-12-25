using System.Net.Http.Json;

namespace Taskflow.Api.Tests.Infrastructure;

public static class HttpResponseExtensions
{
    public static async Task<T> ReadDataAsync<T>(this HttpResponseMessage response)
    {
        T? data = await response.Content.ReadFromJsonAsync<T>();
        return data!;
    }
}
