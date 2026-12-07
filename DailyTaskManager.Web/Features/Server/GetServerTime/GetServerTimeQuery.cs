using DailyTaskManager.Web.Common.Cqrs;

namespace DailyTaskManager.Web.Features.Server.GetServerTime;

/// <summary>The request. TimeZone is optional, e.g. "Arab Standard Time" or "UTC".</summary>
public sealed record GetServerTimeQuery(string? TimeZone) : IQuery<GetServerTimeResponse>;
