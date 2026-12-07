using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Tasks.UpdateTask;

public sealed class UpdateTaskCommandHandler(AppDbContext db, ICurrentUser currentUser)
    : ICommandHandler<UpdateTaskCommand>
{
    public async Task<Result> Handle(UpdateTaskCommand command, CancellationToken cancellationToken)
    {
        // The task is mine if its PROJECT is mine. "Any" becomes an EXISTS sub-query in SQL.
        // Include(Tags): SetTags must know the current tags to work out which join rows to add or delete.
        var task = await db.Tasks
            .Include(task => task.Tags)
            .FirstOrDefaultAsync(
                task => task.Id == command.TaskId &&
                        db.Projects.Any(project => project.Id == task.ProjectId && project.OwnerId == currentUser.Id),
                cancellationToken);

        if (task is null)
        {
            return Result.Failure(TaskErrors.NotFound);
        }

        var tagIds = command.TagIds?.Distinct().ToList() ?? [];
        var tags = await db.Tags
            .Where(tag => tagIds.Contains(tag.Id) && tag.OwnerId == currentUser.Id)
            .ToListAsync(cancellationToken);

        if (tags.Count != tagIds.Count)
        {
            return Result.Failure(TaskErrors.UnknownTags(tagIds.Except(tags.Select(tag => tag.Id))));
        }

        // Priority is never null here: the validator ran first (ValidationDecorator).
        task.Update(command.Title, command.Description, command.Priority!.Value, command.DueDate);
        task.SetTags(tags);

        await db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
