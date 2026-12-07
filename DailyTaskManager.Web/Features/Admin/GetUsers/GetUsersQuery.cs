using DailyTaskManager.Web.Common.Cqrs;

namespace DailyTaskManager.Web.Features.Admin.GetUsers;

/// <summary>The request of GET /api/admin/users: no input.</summary>
public sealed record GetUsersQuery : IQuery<IReadOnlyList<GetUsersResponse>>;
