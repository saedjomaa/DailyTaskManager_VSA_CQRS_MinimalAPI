namespace DailyTaskManager.Web.Features.Comments.AddComment;

/// <summary>The new comment, in the same shape as an item of GetComments, so the client can append it to the list.</summary>
public sealed record AddCommentResponse(
    Guid Id,
    Guid TaskId,
    string Text,
    DateTime CreatedAtUtc,
    AddCommentAuthorResponse Author);

/// <summary>Who wrote the comment.</summary>
public sealed record AddCommentAuthorResponse(Guid Id, string FullName);
