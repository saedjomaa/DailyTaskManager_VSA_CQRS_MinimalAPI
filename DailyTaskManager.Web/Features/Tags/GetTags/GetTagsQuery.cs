using DailyTaskManager.Web.Common.Cqrs;

namespace DailyTaskManager.Web.Features.Tags.GetTags;

/// <summary>
/// The request of GET /api/tags: no input. Returns ALL the caller's tags, not a page: tags are a short
/// "lookup" list the tag picker and the filter dropdown need complete.
/// </summary>
public sealed record GetTagsQuery : IQuery<IReadOnlyList<GetTagsResponse>>;
