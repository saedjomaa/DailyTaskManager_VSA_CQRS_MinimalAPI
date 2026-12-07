using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Tasks;

/// <summary>
/// Errors shared by the Tasks slices. Like projects: someone else's task (or project) is "not found", never 403.
/// </summary>
internal static class TaskErrors
{
    public static readonly Error NotFound =
        Error.NotFound("Tasks.NotFound", "No task with this id was found.");

    // Same code as the Projects feature uses. Defined again here on purpose: features don't share helpers.
    public static readonly Error ProjectNotFound =
        Error.NotFound("Projects.NotFound", "No project with this id was found.");

    /// <summary>Some tag ids don't exist or belong to another user → 400 on the "tagIds" field.</summary>
    public static ValidationError UnknownTags(IEnumerable<Guid> tagIds) =>
        new(new Dictionary<string, string[]>
        {
            ["tagIds"] = [$"Unknown tag(s): {string.Join(", ", tagIds)}."]
        });
}
