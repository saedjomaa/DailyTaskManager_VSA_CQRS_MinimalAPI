namespace DailyTaskManager.Web.Features.Dashboard.GetDashboardStats;

/// <summary>
/// The dashboard numbers. Task numbers count only ACTIVE projects (archived ones are finished/hidden).
/// GeneratedAtUtc = when the numbers were computed: with the 30-second cache, it shows how old they are.
/// </summary>
public sealed record GetDashboardStatsResponse(
    GetDashboardStatsProjectCounts Projects,
    GetDashboardStatsTaskCounts Tasks,
    GetDashboardStatsPriorityCounts OpenTasksByPriority,
    IReadOnlyList<GetDashboardStatsProjectProgress> ProjectProgress,
    DateTime GeneratedAtUtc);

public sealed record GetDashboardStatsProjectCounts(int Active, int Archived);

/// <summary>
/// DueToday / DueNext7Days / Overdue count only tasks that are not Done.
/// CompletedLast7Days = moved to Done during the last 7 days.
/// </summary>
public sealed record GetDashboardStatsTaskCounts(
    int Total,
    int Todo,
    int InProgress,
    int Done,
    int Overdue,
    int DueToday,
    int DueNext7Days,
    int CompletedLast7Days);

/// <summary>Not-done tasks per priority: "how much important work is left".</summary>
public sealed record GetDashboardStatsPriorityCounts(int Low, int Medium, int High);

/// <summary>One active project's progress bar: DoneTaskCount of TaskCount.</summary>
public sealed record GetDashboardStatsProjectProgress(
    Guid Id,
    string Name,
    string Color,
    int TaskCount,
    int DoneTaskCount);
