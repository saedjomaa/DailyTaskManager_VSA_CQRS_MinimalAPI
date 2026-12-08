using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Paging;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Attachments.GetAttachments;

/// <summary>Reads the database only; the files on disk are not touched to build the list.</summary>
public sealed class GetAttachmentsQueryHandler(AppDbContext db, ICurrentUser currentUser)
    : IQueryHandler<GetAttachmentsQuery, PagedResponse<GetAttachmentsResponse>>
{
    public async Task<Result<PagedResponse<GetAttachmentsResponse>>> Handle(
        GetAttachmentsQuery query,
        CancellationToken cancellationToken)
    {
        var taskIsMine = await db.Tasks.AnyAsync(
            task => task.Id == query.TaskId &&
                    db.Projects.Any(project => project.Id == task.ProjectId && project.OwnerId == currentUser.Id),
            cancellationToken);

        if (!taskIsMine)
        {
            return AttachmentErrors.TaskNotFound;
        }

        var page = await db.Attachments
            .AsNoTracking()
            .Where(attachment => attachment.TaskItemId == query.TaskId)
            .OrderByDescending(attachment => attachment.UploadedAtUtc)
            .ThenBy(attachment => attachment.Id)
            .Select(attachment => new GetAttachmentsResponse(
                attachment.Id,
                attachment.FileName,
                attachment.ContentType,
                attachment.SizeBytes,
                attachment.UploadedAtUtc))
            .ToPagedResponseAsync(
                query.Page ?? PagingExtensions.DefaultPage,
                query.PageSize ?? PagingExtensions.DefaultPageSize,
                cancellationToken);

        return page;
    }
}
