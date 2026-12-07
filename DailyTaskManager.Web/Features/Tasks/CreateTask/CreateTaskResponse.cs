using DailyTaskManager.Web.Domain;

namespace DailyTaskManager.Web.Features.Tasks.CreateTask;

/// <summary>The new task.</summary>
public sealed record CreateTaskResponse(
    Guid Id,
    Guid ProjectId,
    string Title,
    string? Description,
    TaskItemStatus Status,
    TaskPriority Priority,
    DateOnly? DueDate,
    DateTime CreatedAtUtc,
    IReadOnlyList<CreateTaskTagResponse> Tags);

/// <summary>A tag on the new task.</summary>
public sealed record CreateTaskTagResponse(Guid Id, string Name, string Color);
