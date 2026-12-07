using DailyTaskManager.Web.Common.Cqrs;

namespace DailyTaskManager.Web.Features.Projects.CreateProject;

/// <summary>
/// The request of POST /api/projects: the JSON body. There is NO OwnerId here: the owner is always the
/// caller (ICurrentUser), so nobody can create a project in someone else's name.
/// </summary>
public sealed record CreateProjectCommand(string Name, string? Description, string? Color)
    : ICommand<CreateProjectResponse>;
