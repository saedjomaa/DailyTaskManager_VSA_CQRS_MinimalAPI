namespace DailyTaskManager.Web.Features.Tags.GetTags;

/// <summary>One tag. TaskCount = on how many of the caller's tasks it is (shown before deleting it).</summary>
public sealed record GetTagsResponse(Guid Id, string Name, string Color, int TaskCount);
