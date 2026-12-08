namespace DailyTaskManager.Web.Features.Comments.GetComments;

/// <summary>
/// One comment. CanDelete tells the client whether to show the delete button (only the author may delete),
/// so the rule lives on the server and the client doesn't have to compare ids itself.
/// </summary>
public sealed record GetCommentsResponse(
    Guid Id,
    string Text,
    DateTime CreatedAtUtc,
    GetCommentsAuthorResponse Author,
    bool CanDelete);

/// <summary>Who wrote the comment.</summary>
public sealed record GetCommentsAuthorResponse(Guid Id, string FullName);
