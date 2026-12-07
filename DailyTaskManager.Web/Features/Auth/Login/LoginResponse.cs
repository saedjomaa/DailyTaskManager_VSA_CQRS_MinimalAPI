namespace DailyTaskManager.Web.Features.Auth.Login;

/// <summary>The token, when it expires, and who logged in (so the UI can say "Hello, Sara").</summary>
public sealed record LoginResponse(string AccessToken, DateTimeOffset ExpiresAtUtc, LoginUserResponse User);

/// <summary>
/// Roles: e.g. ["Admin"], or [] for a normal user. The UI uses it to show or hide the admin page;
/// the API itself trusts only the roles inside the signed token.
/// </summary>
public sealed record LoginUserResponse(Guid Id, string FullName, string Email, IReadOnlyList<string> Roles);
