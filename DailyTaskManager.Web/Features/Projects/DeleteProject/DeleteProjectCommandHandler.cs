using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Infrastructure.Data;
using DailyTaskManager.Web.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Projects.DeleteProject;

public sealed class DeleteProjectCommandHandler(
    AppDbContext db,
    IFileStorage fileStorage,
    ICurrentUser currentUser,
    ILogger<DeleteProjectCommandHandler> logger) : ICommandHandler<DeleteProjectCommand>
{
    public async Task<Result> Handle(DeleteProjectCommand command, CancellationToken cancellationToken)
    {
        // Deleting a project cascades in the database: project → tasks → comments, attachments, tag links.
        // The attachment FILES on disk are not in the database, so their names are read first and the files
        // deleted after the commit. The transaction keeps the read and the delete together.
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var storedFileNames = await db.Attachments
            .Where(attachment => db.Tasks.Any(task =>
                task.Id == attachment.TaskItemId && task.ProjectId == command.ProjectId))
            .Select(attachment => attachment.StoredFileName)
            .ToListAsync(cancellationToken);

        // ExecuteDeleteAsync: ONE "DELETE FROM Projects WHERE ..." straight in the database, without
        // loading the project first. It returns how many rows were deleted.
        var deleted = await db.Projects
            .Where(project => project.Id == command.ProjectId && project.OwnerId == currentUser.Id)
            .ExecuteDeleteAsync(cancellationToken);

        // 0 rows: the project does not exist, is someone else's, or was already deleted. No file is touched.
        if (deleted == 0)
        {
            return Result.Failure(ProjectErrors.NotFound);
        }

        await transaction.CommitAsync(cancellationToken);

        // Only after the commit. A file that can't be deleted is logged, not an error: the project is gone.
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

        return Result.Success();
    }
}
