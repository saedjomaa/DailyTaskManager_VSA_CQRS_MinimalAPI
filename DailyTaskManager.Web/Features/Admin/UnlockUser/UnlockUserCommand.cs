using DailyTaskManager.Web.Common.Cqrs;

namespace DailyTaskManager.Web.Features.Admin.UnlockUser;

/// <summary>The user id, from the route. A command that returns no value (→ 204 No Content).</summary>
public sealed record UnlockUserCommand(Guid UserId) : ICommand;
