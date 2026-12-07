using DailyTaskManager.Web.Common.Cqrs;

namespace DailyTaskManager.Web.Features.Projects.ArchiveProject;

public sealed record ArchiveProjectCommand(Guid ProjectId) : ICommand;
