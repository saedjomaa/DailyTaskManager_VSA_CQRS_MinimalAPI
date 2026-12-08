using DailyTaskManager.Web.Common.Cqrs;

namespace DailyTaskManager.Web.Features.Tags.DeleteTag;

/// <summary>The tag id from the route. Returns no value (→ 204).</summary>
public sealed record DeleteTagCommand(Guid TagId) : ICommand;
