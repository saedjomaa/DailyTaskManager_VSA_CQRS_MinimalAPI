namespace DailyTaskManager.Web.Features.Projects.GetProjects;

/// <summary>One project in the list. TaskCount is computed by SQL (a sub-query), not by loading the tasks.</summary>
public sealed record GetProjectsResponse(
    Guid Id,
    string Name,
    string? Description,
    string Color,
    bool IsArchived,
    DateTime CreatedAtUtc,
    int TaskCount);
