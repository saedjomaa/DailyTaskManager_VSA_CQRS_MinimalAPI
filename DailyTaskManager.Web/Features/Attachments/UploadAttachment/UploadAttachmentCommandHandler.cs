using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Domain;
using DailyTaskManager.Web.Infrastructure.Data;
using DailyTaskManager.Web.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Attachments.UploadAttachment;

public sealed class UploadAttachmentCommandHandler(
    AppDbContext db,
    IFileStorage fileStorage,
    ICurrentUser currentUser,
    TimeProvider timeProvider) : ICommandHandler<UploadAttachmentCommand, UploadAttachmentResponse>
{
    public async Task<Result<UploadAttachmentResponse>> Handle(UploadAttachmentCommand command, CancellationToken cancellationToken)
    {
        var taskIsMine = await db.Tasks.AnyAsync(
            task => task.Id == command.TaskId &&
                    db.Projects.Any(project => project.Id == task.ProjectId && project.OwnerId == currentUser.Id),
            cancellationToken);

        if (!taskIsMine)
        {
            return AttachmentErrors.TaskNotFound;
        }

        // The entity picks a safe name for the disk (a new Guid). The user's name is only kept for display.
        var attachment = Attachment.Create(
            command.TaskId,
            command.FileName,
            command.ContentType,
            command.SizeBytes,
            timeProvider.GetUtcNow().UtcDateTime);

        // Two places to write: the disk and the database. There is no transaction across both, so:
        // 1) write the file, 2) save the row; if 2) fails, delete the file again → no orphan file stays behind.
        await fileStorage.SaveAsync(attachment.StoredFileName, command.Content, cancellationToken);

        try
        {
            db.Attachments.Add(attachment);
            await db.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            fileStorage.Delete(attachment.StoredFileName);
            throw;   // still an unexpected error → GlobalExceptionHandler → 500
        }

        return new UploadAttachmentResponse(
            attachment.Id,
            attachment.TaskItemId,
            attachment.FileName,
            attachment.ContentType,
            attachment.SizeBytes,
            attachment.UploadedAtUtc);
    }
}
