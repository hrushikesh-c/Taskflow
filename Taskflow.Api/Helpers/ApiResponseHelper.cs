using Taskflow.Api.DTOs.Common;

namespace Taskflow.Api.Helpers;

public static class ApiResponseHelper
{
    public static ApiResponse<T> CreateSuccessResponse<T>(T data, string message = "Operation successful.")
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data
        };
    }

    public static ApiResponse<T> CreateErrorResponse<T>(string message, T? data = default)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            Data = data
        };
    }
}
