using System.Net.Http.Json;
using Taskflow.Api.DTOs.Common;

namespace Taskflow.Api.Tests.Infrastructure;

public static class HttpResponseExtensions
{
    public static async Task<T> ReadDataAsync<T>(this HttpResponseMessage response)
    {
        ApiResponse<T>? body = await response.Content.ReadFromJsonAsync<ApiResponse<T>>();
        return body!.Data!;
    }
}
