using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Paging;

namespace DailyTaskManager.Web.Features.Projects.GetProjects;

/// <summary>
/// The request of GET /api/projects?search=web&amp;sort=-createdAt&amp;includeArchived=true&amp;page=1&amp;pageSize=10.
/// Every property comes from the query string. All optional (nullable) → defaults in the handler.
/// </summary>
public sealed record GetProjectsQuery(
    string? Search,
    string? Sort,
    bool? IncludeArchived,
    int? Page,
    int? PageSize) : IQuery<PagedResponse<GetProjectsResponse>>
{
    /// <summary>The sort values the client may send. "-" in front = descending.</summary>
    public static readonly string[] SortOptions = ["name", "-name", "createdAt", "-createdAt"];
}
