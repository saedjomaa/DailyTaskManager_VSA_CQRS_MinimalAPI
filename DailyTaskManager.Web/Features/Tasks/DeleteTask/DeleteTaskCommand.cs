using DailyTaskManager.Web.Common.Cqrs;

namespace DailyTaskManager.Web.Features.Tasks.DeleteTask;

/// <summary>The task id from the route. Returns no value (→ 204).</summary>
public sealed record DeleteTaskCommand(Guid TaskId) : ICommand;
