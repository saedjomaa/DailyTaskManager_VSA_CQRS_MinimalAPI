using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Attachments;

/// <summary>Errors shared by the Attachments slices.</summary>
internal static class AttachmentErrors
{
    public static readonly Error NotFound =
        Error.NotFound("Attachments.NotFound", "No attachment with this id was found.");

    /// <summary>The database row exists but the file is gone from the disk (deleted by hand, lost backup, ...).</summary>
    public static readonly Error FileMissing =
        Error.NotFound("Attachments.FileMissing", "The file of this attachment is no longer available.");

    // Same code as the Tasks feature uses; defined again here because features don't share helpers.
    public static readonly Error TaskNotFound =
        Error.NotFound("Tasks.NotFound", "No task with this id was found.");
}
