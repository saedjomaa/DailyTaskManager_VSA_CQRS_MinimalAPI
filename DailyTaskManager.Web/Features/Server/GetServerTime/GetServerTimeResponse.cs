namespace DailyTaskManager.Web.Features.Server.GetServerTime;

/// <summary>What the client receives as JSON.</summary>
public sealed record GetServerTimeResponse(DateTimeOffset UtcNow, DateTimeOffset LocalNow, string TimeZone);
