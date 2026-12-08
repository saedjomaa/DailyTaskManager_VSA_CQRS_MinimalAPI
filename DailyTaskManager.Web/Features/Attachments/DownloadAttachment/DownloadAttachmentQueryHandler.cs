using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Infrastructure.Data;
using DailyTaskManager.Web.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Attachments.DownloadAttachment;

public sealed class DownloadAttachmentQueryHandler(AppDbContext db, IFileStorage fileStorage, ICurrentUser currentUser)
    : IQueryHandler<DownloadAttachmentQuery, DownloadAttachmentResponse>
{
    public async Task<Result<DownloadAttachmentResponse>> Handle(
        DownloadAttachmentQuery query,
        CancellationToken cancellationToken)
    {
        // Three levels of ownership: attachment → task → project → owner.
        var attachment = await db.Attachments
            .AsNoTracking()
            .Where(attachment =>
                attachment.Id == query.AttachmentId &&
                db.Tasks.Any(task =>
                    task.Id == attachment.TaskItemId &&
                    db.Projects.Any(project => project.Id == task.ProjectId && project.OwnerId == currentUser.Id)))
            .Select(attachment => new { attachment.StoredFileName, attachment.ContentType, attachment.FileName })
            .FirstOrDefaultAsync(cancellationToken);

        if (attachment is null)
        {
            return AttachmentErrors.NotFound;
        }

        var content = fileStorage.OpenRead(attachment.StoredFileName);
        if (content is null)
        {
            return AttachmentErrors.FileMissing;
        }

        return new DownloadAttachmentResponse(content, attachment.ContentType, attachment.FileName);
    }
}
