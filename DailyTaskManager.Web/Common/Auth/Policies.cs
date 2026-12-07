namespace DailyTaskManager.Web.Common.Auth;

/// <summary>
/// Authorization policy names. A policy is a named rule ("must have the Admin role"), registered once in
/// AddJwtAuthentication and used by endpoints with .RequireAuthorization(Policies.AdminOnly).
/// If the rule changes later, only the policy changes, not every endpoint.
/// </summary>
public static class Policies
{
    /// <summary>The user must be logged in AND have the Admin role. Logged in without it → 403 Forbidden.</summary>
    public const string AdminOnly = "AdminOnly";
}
