using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Domain;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Tasks.CreateTask;

public sealed class CreateTaskCommandHandler(AppDbContext db, ICurrentUser currentUser, TimeProvider timeProvider)
    : ICommandHandler<CreateTaskCommand, CreateTaskResponse>
{
    public async Task<Result<CreateTaskResponse>> Handle(CreateTaskCommand command, CancellationToken cancellationToken)
    {
        // A task has no OwnerId: it belongs to whoever owns its PROJECT. So check the project first.
        var projectIsMine = await db.Projects.AnyAsync(
            project => project.Id == command.ProjectId && project.OwnerId == currentUser.Id,
            cancellationToken);

        if (!projectIsMine)
        {
            return TaskErrors.ProjectNotFound;
        }

        // Tags: load the requested ones, but only the caller's own. Any id left over is unknown → 400.
        var tagIds = command.TagIds?.Distinct().ToList() ?? [];
        var tags = await db.Tags
            .Where(tag => tagIds.Contains(tag.Id) && tag.OwnerId == currentUser.Id)
            .ToListAsync(cancellationToken);

        if (tags.Count != tagIds.Count)
        {
            return TaskErrors.UnknownTags(tagIds.Except(tags.Select(tag => tag.Id)));
        }

        var task = TaskItem.Create(
            command.ProjectId,
            command.Title,
            command.Description,
            command.Priority ?? TaskPriority.Medium,
            command.DueDate,
            timeProvider.GetUtcNow().UtcDateTime);

        // Many-to-many: EF Core writes one row per tag in the "TaskItemTags" join table.
        task.SetTags(tags);

        db.Tasks.Add(task);
        await db.SaveChangesAsync(cancellationToken);

        return new CreateTaskResponse(
            task.Id,
            task.ProjectId,
            task.Title,
            task.Description,
            task.Status,
            task.Priority,
            task.DueDate,
            task.CreatedAtUtc,
            task.Tags.Select(tag => new CreateTaskTagResponse(tag.Id, tag.Name, tag.Color)).ToList());
    }
}
