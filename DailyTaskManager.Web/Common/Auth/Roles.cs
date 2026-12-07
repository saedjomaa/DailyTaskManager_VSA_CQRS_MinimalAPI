namespace DailyTaskManager.Web.Common.Auth;

/// <summary>
/// The role names, written once, so a typo ("admin" vs "Admin") can't silently break a check.
/// Normal users have no role.
/// </summary>
public static class Roles
{
    /// <summary>Manages user accounts (list, unlock). Does not see other users' projects or tasks.</summary>
    public const string Admin = "Admin";
}
