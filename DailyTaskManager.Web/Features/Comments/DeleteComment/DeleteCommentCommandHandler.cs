using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Comments.DeleteComment;

public sealed class DeleteCommentCommandHandler(AppDbContext db, ICurrentUser currentUser)
    : ICommandHandler<DeleteCommentCommand>
{
    public async Task<Result> Handle(DeleteCommentCommand command, CancellationToken cancellationToken)
    {
        // Two conditions: I wrote the comment AND it is on a task of one of my projects.
        // Today only the project owner can see a task, so both are always the same person; the author
        // check keeps the rule right if projects are ever shared with other users.
        var deleted = await db.Comments
            .Where(comment =>
                comment.Id == command.CommentId &&
                comment.AuthorId == currentUser.Id &&
                db.Tasks.Any(task =>
                    task.Id == comment.TaskItemId &&
                    db.Projects.Any(project => project.Id == task.ProjectId && project.OwnerId == currentUser.Id)))
            .ExecuteDeleteAsync(cancellationToken);

        return deleted == 0 ? Result.Failure(CommentErrors.NotFound) : Result.Success();
    }
}
