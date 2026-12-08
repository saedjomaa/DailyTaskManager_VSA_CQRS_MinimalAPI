using DailyTaskManager.Web.Common.Cqrs;

namespace DailyTaskManager.Web.Features.Tags.CreateTag;

/// <summary>
/// The JSON body of POST /api/tags. No OwnerId: a tag always belongs to the caller, and it can be used on
/// the tasks of ALL their projects.
/// </summary>
public sealed record CreateTagCommand(string Name, string? Color) : ICommand<CreateTagResponse>;
