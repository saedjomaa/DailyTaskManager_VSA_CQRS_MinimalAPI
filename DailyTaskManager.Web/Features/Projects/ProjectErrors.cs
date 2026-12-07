using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Projects;

/// <summary>
/// Errors shared by the Projects slices.
/// NotFound is used for "does not exist" AND for "belongs to another user": answering 403 would tell
/// a stranger that the id exists. 404 reveals nothing.
/// </summary>
internal static class ProjectErrors
{
    public static readonly Error NotFound =
        Error.NotFound("Projects.NotFound", "No project with this id was found.");
}
