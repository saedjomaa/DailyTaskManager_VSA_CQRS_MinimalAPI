using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Domain;

namespace DailyTaskManager.Web.Features.Tasks.UpdateTask;

/// <summary>Route task id + body. Built by the endpoint. Returns no value (→ 204).</summary>
public sealed record UpdateTaskCommand(
    Guid TaskId,
    string Title,
    string? Description,
    TaskPriority? Priority,
    DateOnly? DueDate,
    IReadOnlyList<Guid>? TagIds) : ICommand;
