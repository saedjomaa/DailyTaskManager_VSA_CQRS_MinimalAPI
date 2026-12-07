using DailyTaskManager.Web.Domain;

namespace DailyTaskManager.Web.Features.Tasks.ChangeTaskStatus;

/// <summary>The JSON body of PATCH /api/tasks/{id}/status: { "status": "InProgress" }. Nullable so a missing value is a 400.</summary>
public sealed record ChangeTaskStatusRequest(TaskItemStatus? Status);
