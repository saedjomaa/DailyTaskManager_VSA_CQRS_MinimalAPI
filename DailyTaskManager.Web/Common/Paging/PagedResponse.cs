using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Common.Paging;

/// <summary>
/// One page of a list, in the shape every list endpoint returns:
/// { "items": [...], "page": 2, "pageSize": 10, "totalCount": 23 }.
/// totalCount lets the client draw the pager ("page 2 of 3").
/// </summary>
public sealed record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);

public static class PagingExtensions
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 10;
    public const int MaximumPageSize = 50;

    /// <summary>
    /// Runs two SQL queries: COUNT(*) for the total, then only the rows of the requested page
    /// (LIMIT/OFFSET). The query must already be filtered and ORDERED: paging without a fixed order
    /// can show the same row on two pages.
    /// </summary>
    public static async Task<PagedResponse<T>> ToPagedResponseAsync<T>(
        this IQueryable<T> query,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<T>(items, page, pageSize, totalCount);
    }
}
