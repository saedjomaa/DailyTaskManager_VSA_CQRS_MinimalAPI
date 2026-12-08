using DailyTaskManager.Web.Common.Cqrs;

namespace DailyTaskManager.Web.Features.Comments.DeleteComment;

/// <summary>The comment id from the route. Returns no value (→ 204).</summary>
public sealed record DeleteCommentCommand(Guid CommentId) : ICommand;
