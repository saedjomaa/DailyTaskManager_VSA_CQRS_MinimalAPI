using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Tags;

/// <summary>Errors shared by the Tags slices.</summary>
internal static class TagErrors
{
    public static readonly Error NotFound =
        Error.NotFound("Tags.NotFound", "No tag with this id was found.");

    public static readonly Error NameTaken =
        Error.Conflict("Tags.NameTaken", "You already have a tag with this name.");
}
