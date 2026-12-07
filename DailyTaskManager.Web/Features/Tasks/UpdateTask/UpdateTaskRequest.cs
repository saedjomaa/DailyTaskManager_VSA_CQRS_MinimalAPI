using DailyTaskManager.Web.Domain;

namespace DailyTaskManager.Web.Features.Tasks.UpdateTask;

/// <summary>
/// The JSON body of PUT /api/tasks/{id}. PUT replaces everything: a missing description, due date or tagIds
/// means "none". Priority is required (nullable only so a missing value is a 400, not a silent "Low").
/// The status is NOT here: it changes through PATCH /api/tasks/{id}/status (ChangeTaskStatus).
/// </summary>
public sealed record UpdateTaskRequest(
    string Title,
    string? Description,
    TaskPriority? Priority,
    DateOnly? DueDate,
    IReadOnlyList<Guid>? TagIds);
