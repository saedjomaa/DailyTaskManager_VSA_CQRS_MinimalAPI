using DailyTaskManager.Web.Common.Cqrs;

namespace DailyTaskManager.Web.Features.Dashboard.GetDashboardStats;

/// <summary>The request of GET /api/dashboard/stats: no input, the numbers are always the caller's.</summary>
public sealed record GetDashboardStatsQuery : IQuery<GetDashboardStatsResponse>;
