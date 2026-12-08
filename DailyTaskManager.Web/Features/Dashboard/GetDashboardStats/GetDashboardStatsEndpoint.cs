using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Dashboard.GetDashboardStats;

/// <summary>Slice: GET /api/dashboard/stats — the numbers of the caller's dashboard.</summary>
public sealed class GetDashboardStatsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapGet("dashboard/stats", HandleAsync)
            .WithName("GetDashboardStats")
            .WithTags("Dashboard")
            .WithSummary("My dashboard numbers")
            .WithDescription("Projects (active/archived), tasks of active projects by status, overdue, due today, " +
                             "due in the next 7 days, completed in the last 7 days, open tasks by priority and " +
                             "progress per project. Cached for 30 seconds per user (generatedAtUtc shows when computed).")
            .Produces<GetDashboardStatsResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized);

    private static async Task<IResult> HandleAsync(
        IQueryHandler<GetDashboardStatsQuery, GetDashboardStatsResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(new GetDashboardStatsQuery(), cancellationToken);
        return result.ToHttpResult();
    }
}
