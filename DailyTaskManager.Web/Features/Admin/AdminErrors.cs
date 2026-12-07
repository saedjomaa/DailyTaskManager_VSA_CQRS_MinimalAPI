using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Admin;

/// <summary>Errors of the Admin slices.</summary>
internal static class AdminErrors
{
    public static readonly Error UserNotFound =
        Error.NotFound("Admin.UserNotFound", "No user with this id exists.");
}
