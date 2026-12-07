using DailyTaskManager.Web.Common.Cqrs;

namespace DailyTaskManager.Web.Features.Auth.GetCurrentUser;

/// <summary>
/// The request of GET /api/auth/me: no input. The user comes from the token, never from the URL or body,
/// so nobody can ask for someone else's data. (No validator: there is nothing to validate.)
/// </summary>
public sealed record GetCurrentUserQuery : IQuery<GetCurrentUserResponse>;
