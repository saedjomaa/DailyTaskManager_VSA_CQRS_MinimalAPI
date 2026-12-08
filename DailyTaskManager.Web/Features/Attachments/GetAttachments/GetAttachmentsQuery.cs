using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Paging;

namespace DailyTaskManager.Web.Features.Attachments.GetAttachments;

/// <summary>The request of GET /api/tasks/{taskId}/attachments?page=1&amp;pageSize=20. Newest first.</summary>
public sealed record GetAttachmentsQuery(Guid TaskId, int? Page, int? PageSize)
    : IQuery<PagedResponse<GetAttachmentsResponse>>;
