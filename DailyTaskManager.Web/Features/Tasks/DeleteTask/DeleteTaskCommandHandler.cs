using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Tasks.DeleteTask;

public sealed class DeleteTaskCommandHandler(AppDbContext db, ICurrentUser currentUser)
    : ICommandHandler<DeleteTaskCommand>
{
    public async Task<Result> Handle(DeleteTaskCommand command, CancellationToken cancellationToken)
    {
        // One DELETE with an EXISTS condition on the project's owner. The database cascades to the task's
        // comments, attachments and TaskItemTags rows (the tags themselves stay: they belong to the user).
        var deleted = await db.Tasks
            .Where(task => task.Id == command.TaskId &&
                           db.Projects.Any(project => project.Id == task.ProjectId && project.OwnerId == currentUser.Id))
            .ExecuteDeleteAsync(cancellationToken);

        return deleted == 0 ? Result.Failure(TaskErrors.NotFound) : Result.Success();
    }
}
