using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Tasks.ChangeTaskStatus;

/// <summary>
/// Moves a task to another Kanban column. Its own slice (not part of UpdateTask) because it is the most
/// frequent change — one drag &amp; drop — and it has its own rule: CompletedAtUtc follows the Done status.
/// </summary>
public sealed class ChangeTaskStatusCommandHandler(AppDbContext db, ICurrentUser currentUser, TimeProvider timeProvider)
    : ICommandHandler<ChangeTaskStatusCommand>
{
    public async Task<Result> Handle(ChangeTaskStatusCommand command, CancellationToken cancellationToken)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(
            task => task.Id == command.TaskId &&
                    db.Projects.Any(project => project.Id == task.ProjectId && project.OwnerId == currentUser.Id),
            cancellationToken);

        if (task is null)
        {
            return Result.Failure(TaskErrors.NotFound);
        }

        // The entity's rule: Done → CompletedAtUtc = now; leaving Done → null. Same status → nothing changes.
        task.ChangeStatus(command.Status!.Value, timeProvider.GetUtcNow().UtcDateTime);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
