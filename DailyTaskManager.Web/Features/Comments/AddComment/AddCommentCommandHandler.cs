using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Domain;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Comments.AddComment;

public sealed class AddCommentCommandHandler(AppDbContext db, ICurrentUser currentUser, TimeProvider timeProvider)
    : ICommandHandler<AddCommentCommand, AddCommentResponse>
{
    public async Task<Result<AddCommentResponse>> Handle(AddCommentCommand command, CancellationToken cancellationToken)
    {
        // Two levels of ownership: comment → task → project → owner. The task must be in one of MY projects.
        var taskIsMine = await db.Tasks.AnyAsync(
            task => task.Id == command.TaskId &&
                    db.Projects.Any(project => project.Id == task.ProjectId && project.OwnerId == currentUser.Id),
            cancellationToken);

        if (!taskIsMine)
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

        return new AddCommentResponse(
            comment.Id,
            comment.TaskItemId,
            comment.Text,
            comment.CreatedAtUtc,
            new AddCommentAuthorResponse(currentUser.Id, authorName));
    }
}
