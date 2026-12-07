namespace DailyTaskManager.Web.Features.Admin.GetUsers;

/// <summary>One user in the list.</summary>
public sealed record GetUsersResponse(
    Guid Id,
    string FullName,
    string Email,
    DateTime CreatedAtUtc,
    bool IsLockedOut,
    DateTimeOffset? LockoutEndUtc,
    IReadOnlyList<string> Roles);
