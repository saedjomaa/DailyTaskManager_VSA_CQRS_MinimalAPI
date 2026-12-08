using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Domain;
using DailyTaskManager.Web.Infrastructure.Data;
using DailyTaskManager.Web.Infrastructure.Notifications;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Comments.AddComment;

public sealed class AddCommentCommandHandler(
    AppDbContext db,
    NotificationHub notifications,
    ICurrentUser currentUser,
    TimeProvider timeProvider) : ICommandHandler<AddCommentCommand, AddCommentResponse>
{
    public async Task<Result<AddCommentResponse>> Handle(AddCommentCommand command, CancellationToken cancellationToken)
    {
        // Two levels of ownership: comment → task → project → owner. The task must be in one of MY projects.
        // Also read the task's project and title: the live notification needs them.
        var task = await db.Tasks
            .Where(task => task.Id == command.TaskId &&
                           db.Projects.Any(project => project.Id == task.ProjectId && project.OwnerId == currentUser.Id))
            .Select(task => new { task.ProjectId, task.Title })
            .FirstOrDefaultAsync(cancellationToken);

        if (task is null)
        {
            return CommentErrors.TaskNotFound;
        }

        var comment = Comment.Create(
            command.TaskId,
            currentUser.Id,
            command.Text,
            timeProvider.GetUtcNow().UtcDateTime);

        db.Comments.Add(comment);
        await db.SaveChangesAsync(cancellationToken);

        // The author's name for the response: one small query for one column.
        var authorName = await db.Users
            .Where(user => user.Id == currentUser.Id)
            .Select(user => user.FullName)
            .SingleAsync(cancellationToken);

        notifications.Publish(currentUser.Id, new Notification(
            NotificationTypes.CommentAdded,
            task.ProjectId,
            comment.TaskItemId,
            task.Title,
            $"{authorName} commented.",
            comment.CreatedAtUtc));

        return new AddCommentResponse(
            comment.Id,
            comment.TaskItemId,
            comment.Text,
            comment.CreatedAtUtc,
            new AddCommentAuthorResponse(currentUser.Id, authorName));
    }
}
