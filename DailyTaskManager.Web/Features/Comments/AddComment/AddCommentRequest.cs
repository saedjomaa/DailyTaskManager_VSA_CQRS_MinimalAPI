namespace DailyTaskManager.Web.Features.Comments.AddComment;

/// <summary>The JSON body of POST /api/tasks/{taskId}/comments: { "text": "..." }.</summary>
public sealed record AddCommentRequest(string Text);
