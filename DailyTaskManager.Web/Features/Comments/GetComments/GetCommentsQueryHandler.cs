using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Paging;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Comments.GetComments;

public sealed class GetCommentsQueryHandler(AppDbContext db, ICurrentUser currentUser)
    : IQueryHandler<GetCommentsQuery, PagedResponse<GetCommentsResponse>>
{
    public async Task<Result<PagedResponse<GetCommentsResponse>>> Handle(
        GetCommentsQuery query,
        CancellationToken cancellationToken)
    {
        // Someone else's task (or no task) → 404, not an empty list.
        var taskIsMine = await db.Tasks.AnyAsync(
            task => task.Id == query.TaskId &&
                    db.Projects.Any(project => project.Id == task.ProjectId && project.OwnerId == currentUser.Id),
            cancellationToken);

        if (!taskIsMine)
        {
            return CommentErrors.TaskNotFound;
        }

        var currentUserId = currentUser.Id;

        var page = await db.Comments
            .AsNoTracking()
            .Where(comment => comment.TaskItemId == query.TaskId)
            // Oldest first, like a conversation. The index (TaskItemId, CreatedAtUtc) serves exactly this query.
            .OrderBy(comment => comment.CreatedAtUtc)
            .ThenBy(comment => comment.Id)
            // Comment has no "Author" navigation, only AuthorId. A JOIN with Users gives the name.
            .Join(
                db.Users,
                comment => comment.AuthorId,
                user => user.Id,
                (comment, user) => new GetCommentsResponse(
                    comment.Id,
                    comment.Text,
                    comment.CreatedAtUtc,
                    new GetCommentsAuthorResponse(user.Id, user.FullName),
                    comment.AuthorId == currentUserId))
            .ToPagedResponseAsync(
                query.Page ?? PagingExtensions.DefaultPage,
                query.PageSize ?? PagingExtensions.DefaultPageSize,
                cancellationToken);

        return page;
    }
}
