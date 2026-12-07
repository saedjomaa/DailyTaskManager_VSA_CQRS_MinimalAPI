namespace DailyTaskManager.Web.Features.Projects.GetProjectById;

/// <summary>One project, with task counts for the header of the project page.</summary>
public sealed record GetProjectByIdResponse(
    Guid Id,
    string Name,
    string? Description,
    string Color,
    bool IsArchived,
    DateTime CreatedAtUtc,
    int TaskCount,
    int DoneTaskCount);
