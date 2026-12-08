using DailyTaskManager.Web.Common.Cqrs;

namespace DailyTaskManager.Web.Features.Comments.AddComment;

/// <summary>Route task id + text. No AuthorId: the author is always the caller (ICurrentUser).</summary>
public sealed record AddCommentCommand(Guid TaskId, string Text) : ICommand<AddCommentResponse>;
