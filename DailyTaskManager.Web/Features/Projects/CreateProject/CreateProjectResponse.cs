namespace DailyTaskManager.Web.Features.Projects.CreateProject;

/// <summary>The new project.</summary>
public sealed record CreateProjectResponse(
    Guid Id,
    string Name,
    string? Description,
    string Color,
    bool IsArchived,
    DateTime CreatedAtUtc);
