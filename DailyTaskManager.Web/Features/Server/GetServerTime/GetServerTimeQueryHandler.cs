using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Server.GetServerTime;

/// <summary>
/// The logic. It can trust the input, because the validator already checked it.
/// TimeProvider is injected instead of using DateTime.Now, so tests can use a fake clock.
/// </summary>
public sealed class GetServerTimeQueryHandler(TimeProvider timeProvider)
    : IQueryHandler<GetServerTimeQuery, GetServerTimeResponse>
{
    public Task<Result<GetServerTimeResponse>> Handle(GetServerTimeQuery query, CancellationToken cancellationToken)
    {
        var utcNow = timeProvider.GetUtcNow();
        var zone = string.IsNullOrWhiteSpace(query.TimeZone)
            ? timeProvider.LocalTimeZone
            : TimeZoneInfo.FindSystemTimeZoneById(query.TimeZone);

        var response = new GetServerTimeResponse(
            UtcNow: utcNow,
            LocalNow: TimeZoneInfo.ConvertTime(utcNow, zone),
            TimeZone: zone.Id);

        return Task.FromResult<Result<GetServerTimeResponse>>(response);
    }
}
