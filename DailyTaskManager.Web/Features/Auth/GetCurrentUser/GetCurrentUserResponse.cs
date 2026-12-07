namespace DailyTaskManager.Web.Features.Auth.GetCurrentUser;

public sealed record GetCurrentUserResponse(
    Guid Id,
    string FullName,
    string Email,
    DateTime CreatedAtUtc,
    IReadOnlyList<string> Roles);
