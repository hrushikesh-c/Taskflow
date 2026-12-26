using Microsoft.EntityFrameworkCore;
using Taskflow.Api.DTOs.Common;

namespace Taskflow.Api.Extensions;

public static class QueryableExtensions
{
    // The query must already have a unique order, or items can repeat or go missing between pages.
    public static async Task<PagedResponse<T>> ToPagedResponseAsync<T>(this IQueryable<T> query, PaginationParameters pagination)
    {
        int totalRecords = await query.CountAsync();

        List<T> items = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return new PagedResponse<T>
        {
            Items = items,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(totalRecords / (double)pagination.PageSize)
        };
    }
}
