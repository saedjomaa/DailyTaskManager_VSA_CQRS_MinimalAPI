using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Infrastructure.Data;
using DailyTaskManager.Web.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Tasks.DeleteTask;

public sealed class DeleteTaskCommandHandler(
    AppDbContext db,
    IFileStorage fileStorage,
    ICurrentUser currentUser,
    ILogger<DeleteTaskCommandHandler> logger) : ICommandHandler<DeleteTaskCommand>
{
    public async Task<Result> Handle(DeleteTaskCommand command, CancellationToken cancellationToken)
    {
        // The database cascades to the task's comments, attachments and TaskItemTags rows, but it knows
        // nothing about the attachment FILES on disk. So: read their names first, delete the rows, then the files.
        // The transaction keeps the two database steps together: an upload can't slip in between them.
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var storedFileNames = await db.Attachments
            .Where(attachment => attachment.TaskItemId == command.TaskId)
            .Select(attachment => attachment.StoredFileName)
            .ToListAsync(cancellationToken);

        // One DELETE with an EXISTS condition on the project's owner.
        var deleted = await db.Tasks
            .Where(task => task.Id == command.TaskId &&
                           db.Projects.Any(project => project.Id == task.ProjectId && project.OwnerId == currentUser.Id))
            .ExecuteDeleteAsync(cancellationToken);

        if (deleted == 0)
        {
            // Not mine (or not there): nothing was deleted, and no file may be touched.
            return Result.Failure(TaskErrors.NotFound);
        }

        await transaction.CommitAsync(cancellationToken);

        // Only AFTER the commit: if the database part had failed, the files must still be there.
        DeleteFiles(storedFileNames);
        return Result.Success();
    }

    /// <summary>
    /// The task is already gone, so a file that can't be deleted (locked, ...) must not turn the answer into
    /// an error: log it, an admin can remove it later.
    /// </summary>
    private void DeleteFiles(IEnumerable<string> storedFileNames)
    {
        foreach (var storedFileName in storedFileNames)
        {
            try
            {
                fileStorage.Delete(storedFileName);
            }
            catch (IOException exception)
            {
                logger.LogWarning(exception, "Could not delete attachment file {StoredFileName}", storedFileName);
            }
        }
    }
}
