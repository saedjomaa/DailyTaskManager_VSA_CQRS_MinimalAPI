using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Domain;

namespace DailyTaskManager.Web.Features.Tasks.ChangeTaskStatus;

/// <summary>Route task id + the new status. Returns no value (→ 204).</summary>
public sealed record ChangeTaskStatusCommand(Guid TaskId, TaskItemStatus? Status) : ICommand;
