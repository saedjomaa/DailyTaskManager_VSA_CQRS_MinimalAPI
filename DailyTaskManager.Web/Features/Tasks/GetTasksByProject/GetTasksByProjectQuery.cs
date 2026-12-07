using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Paging;
using DailyTaskManager.Web.Domain;

namespace DailyTaskManager.Web.Features.Tasks.GetTasksByProject;

/// <summary>
/// The request of GET /api/projects/{projectId}/tasks?status=Todo&amp;priority=High&amp;tagId=...&amp;dueFrom=2026-12-01
/// &amp;dueTo=2026-12-31&amp;overdue=true&amp;search=login&amp;sort=dueDate&amp;page=1&amp;pageSize=20.
/// ProjectId comes from the route (same name as "{projectId}"), everything else from the query string.
/// Every filter is optional; filters given together are combined with AND.
/// </summary>
public sealed record GetTasksByProjectQuery(
    Guid ProjectId,
    TaskItemStatus? Status,
    TaskPriority? Priority,
    Guid? TagId,
    DateOnly? DueFrom,
    DateOnly? DueTo,
    bool? Overdue,
    string? Search,
    string? Sort,
    int? Page,
    int? PageSize) : IQuery<PagedResponse<GetTasksByProjectResponse>>
{
    /// <summary>"-" in front = descending. Default: dueDate (tasks without a due date last).</summary>
    public static readonly string[] SortOptions =
        ["dueDate", "-dueDate", "priority", "-priority", "createdAt", "-createdAt", "title", "-title"];
}
