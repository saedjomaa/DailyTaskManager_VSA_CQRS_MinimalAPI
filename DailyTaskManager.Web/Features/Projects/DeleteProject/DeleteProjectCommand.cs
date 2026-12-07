using DailyTaskManager.Web.Common.Cqrs;

namespace DailyTaskManager.Web.Features.Projects.DeleteProject;

public sealed record DeleteProjectCommand(Guid ProjectId) : ICommand;
