using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Comments;

/// <summary>Errors shared by the Comments slices.</summary>
internal static class CommentErrors
{
    public static readonly Error NotFound =
        Error.NotFound("Comments.NotFound", "No comment with this id was found.");

    // Same code as the Tasks feature uses; defined again here because features don't share helpers.
    public static readonly Error TaskNotFound =
        Error.NotFound("Tasks.NotFound", "No task with this id was found.");
}
