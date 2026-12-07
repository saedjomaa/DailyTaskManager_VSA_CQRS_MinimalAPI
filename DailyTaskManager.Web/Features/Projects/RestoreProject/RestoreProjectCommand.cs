using DailyTaskManager.Web.Common.Cqrs;

namespace DailyTaskManager.Web.Features.Projects.RestoreProject;

public sealed record RestoreProjectCommand(Guid ProjectId) : ICommand;
