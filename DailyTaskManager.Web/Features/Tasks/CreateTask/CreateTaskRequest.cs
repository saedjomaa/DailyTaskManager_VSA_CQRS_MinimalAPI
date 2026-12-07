using DailyTaskManager.Web.Domain;

namespace DailyTaskManager.Web.Features.Tasks.CreateTask;

/// <summary>
/// The JSON body of POST /api/projects/{projectId}/tasks. The project id is in the URL, not here.
/// Only Title is required: Priority defaults to Medium, the status of a new task is always Todo.
/// </summary>
public sealed record CreateTaskRequest(
    string Title,
    string? Description,
    TaskPriority? Priority,
    DateOnly? DueDate,
    IReadOnlyList<Guid>? TagIds);
