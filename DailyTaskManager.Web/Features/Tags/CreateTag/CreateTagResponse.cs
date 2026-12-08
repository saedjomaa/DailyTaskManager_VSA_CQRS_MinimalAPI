namespace DailyTaskManager.Web.Features.Tags.CreateTag;

/// <summary>The new tag. Its id is what CreateTask/UpdateTask take in "tagIds".</summary>
public sealed record CreateTagResponse(Guid Id, string Name, string Color);
