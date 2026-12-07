using DailyTaskManager.Web.Common.Cqrs;

namespace DailyTaskManager.Web.Features.Projects.UpdateProject;

/// <summary>The command = route id + body. Built by the endpoint. Returns no value (→ 204).</summary>
public sealed record UpdateProjectCommand(Guid ProjectId, string Name, string? Description, string? Color) : ICommand;
