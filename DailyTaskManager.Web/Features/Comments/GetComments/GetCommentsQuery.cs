using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Paging;

namespace DailyTaskManager.Web.Features.Comments.GetComments;

/// <summary>
/// The request of GET /api/tasks/{taskId}/comments?page=1&amp;pageSize=20. TaskId from the route, paging from the
/// query string. Comments can grow without limit, so this list is paged (unlike tags).
/// </summary>
public sealed record GetCommentsQuery(Guid TaskId, int? Page, int? PageSize)
    : IQuery<PagedResponse<GetCommentsResponse>>;
