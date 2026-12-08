using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Domain;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;

namespace DailyTaskManager.Web.Features.Dashboard.GetDashboardStats;

/// <summary>
/// Computes the numbers with a few aggregate queries (COUNT ... in SQL, no rows are loaded) and keeps the
/// result in HybridCache for 30 seconds per user.
/// </summary>
public sealed class GetDashboardStatsQueryHandler(
    AppDbContext db,
    HybridCache cache,
    ICurrentUser currentUser,
    TimeProvider timeProvider) : IQueryHandler<GetDashboardStatsQuery, GetDashboardStatsResponse>
{
    /// <summary>
    /// Short on purpose: nothing removes the entry when a task changes, so the dashboard can be at most
    /// 30 seconds behind (decided in phase 27). Expiration = shared cache, LocalCacheExpiration = this server's memory.
    /// </summary>
    private static readonly HybridCacheEntryOptions CacheOptions = new()
    {
        Expiration = TimeSpan.FromSeconds(30),
        LocalCacheExpiration = TimeSpan.FromSeconds(30)
    };

    public async Task<Result<GetDashboardStatsResponse>> Handle(
        GetDashboardStatsQuery query,
        CancellationToken cancellationToken)
    {
        // ONE key per user: never show one user's numbers to another.
        var userId = currentUser.Id;
        var cacheKey = $"dashboard-stats:{userId}";

        // Found in the cache → returned at once, the database isn't touched.
        // Missing → the factory runs once (even if 10 requests arrive together), the result is stored.
        var stats = await cache.GetOrCreateAsync(
            cacheKey,
            async token => await ComputeAsync(userId, token),
            CacheOptions,
            cancellationToken: cancellationToken);

        return stats;
    }

    private async Task<GetDashboardStatsResponse> ComputeAsync(Guid userId, CancellationToken cancellationToken)
    {
        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);   // the user's calendar day
        var in7Days = today.AddDays(7);
        var sevenDaysAgoUtc = nowUtc.AddDays(-7);

        var myProjects = db.Projects.AsNoTracking().Where(project => project.OwnerId == userId);

        // 1) Projects: active / archived. GroupBy(constant) = one SELECT with several COUNTs.
        var projectCounts = await myProjects
            .GroupBy(_ => 1)
            .Select(group => new GetDashboardStatsProjectCounts(
                group.Count(project => !project.IsArchived),
                group.Count(project => project.IsArchived)))
            .FirstOrDefaultAsync(cancellationToken) ?? new GetDashboardStatsProjectCounts(0, 0);

        // 2) Tasks of my ACTIVE projects: every number in one query, each COUNT with its own condition.
        var myTasks = db.Tasks
            .AsNoTracking()
            .Where(task => myProjects.Any(project => project.Id == task.ProjectId && !project.IsArchived));

        var taskNumbers = await myTasks
            .GroupBy(_ => 1)
            .Select(group => new
            {
                Total = group.Count(),
                Todo = group.Count(task => task.Status == TaskItemStatus.Todo),
                InProgress = group.Count(task => task.Status == TaskItemStatus.InProgress),
                Done = group.Count(task => task.Status == TaskItemStatus.Done),
                Overdue = group.Count(task => task.Status != TaskItemStatus.Done && task.DueDate < today),
                DueToday = group.Count(task => task.Status != TaskItemStatus.Done && task.DueDate == today),
                DueNext7Days = group.Count(task =>
                    task.Status != TaskItemStatus.Done && task.DueDate >= today && task.DueDate < in7Days),
                CompletedLast7Days = group.Count(task => task.CompletedAtUtc >= sevenDaysAgoUtc),
                OpenLow = group.Count(task => task.Status != TaskItemStatus.Done && task.Priority == TaskPriority.Low),
                OpenMedium = group.Count(task => task.Status != TaskItemStatus.Done && task.Priority == TaskPriority.Medium),
                OpenHigh = group.Count(task => task.Status != TaskItemStatus.Done && task.Priority == TaskPriority.High)
            })
            .FirstOrDefaultAsync(cancellationToken);

        // 3) Progress per active project (TaskCount / DoneTaskCount are sub-queries).
        var progress = await myProjects
            .Where(project => !project.IsArchived)
            .OrderBy(project => project.Name.ToLower())
            .Select(project => new GetDashboardStatsProjectProgress(
                project.Id,
                project.Name,
                project.Color,
                project.Tasks.Count,
                project.Tasks.Count(task => task.Status == TaskItemStatus.Done)))
            .ToListAsync(cancellationToken);

        // No tasks at all → GroupBy returns no group → null → zeros.
        return new GetDashboardStatsResponse(
            projectCounts,
            new GetDashboardStatsTaskCounts(
                taskNumbers?.Total ?? 0,
                taskNumbers?.Todo ?? 0,
                taskNumbers?.InProgress ?? 0,
                taskNumbers?.Done ?? 0,
                taskNumbers?.Overdue ?? 0,
                taskNumbers?.DueToday ?? 0,
                taskNumbers?.DueNext7Days ?? 0,
                taskNumbers?.CompletedLast7Days ?? 0),
            new GetDashboardStatsPriorityCounts(
                taskNumbers?.OpenLow ?? 0,
                taskNumbers?.OpenMedium ?? 0,
                taskNumbers?.OpenHigh ?? 0),
            progress,
            nowUtc);
    }
}
