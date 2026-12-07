using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Domain;

namespace DailyTaskManager.Web.Features.Tasks.CreateTask;

/// <summary>Route project id + body. Built by the endpoint.</summary>
public sealed record CreateTaskCommand(
    Guid ProjectId,
    string Title,
    string? Description,
    TaskPriority? Priority,
    DateOnly? DueDate,
    IReadOnlyList<Guid>? TagIds) : ICommand<CreateTaskResponse>;
