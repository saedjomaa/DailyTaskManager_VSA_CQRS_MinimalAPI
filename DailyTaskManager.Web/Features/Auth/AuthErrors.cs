using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Auth;

/// <summary>Errors of the Auth slices (Register, Login, GetCurrentUser).</summary>
internal static class AuthErrors
{
    public static readonly Error EmailTaken =
        Error.Conflict("Auth.EmailTaken", "An account with this email already exists.");

    // The SAME error for "no such email" and "wrong password": otherwise an attacker could find out
    // which emails have an account.
    public static readonly Error InvalidCredentials =
        Error.Unauthorized("Auth.InvalidCredentials", "Email or password is incorrect.");

    public static readonly Error LockedOut =
        Error.Unauthorized("Auth.LockedOut", "Too many failed attempts. Try again in a few minutes.");

    public static readonly Error UserNotFound =
        Error.NotFound("Auth.UserNotFound", "The user of this token no longer exists.");
}
