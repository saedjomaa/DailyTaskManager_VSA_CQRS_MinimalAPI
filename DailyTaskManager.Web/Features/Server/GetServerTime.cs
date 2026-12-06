using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Server;

/// <summary>
/// Slice: GET /api/server/time — returns the server's current time.
/// Our first real vertical slice: query, response, handler and endpoint, all in this one file.
/// </summary>
public static class GetServerTime
{
    // 1. The request: what the client asks for. No input is needed here.
    public sealed record Query : IQuery<Response>;

    // 2. The response: what the client receives as JSON.
    public sealed record Response(DateTimeOffset UtcNow, DateTimeOffset LocalNow, string TimeZone);

    // 3. The handler: the logic. TimeProvider is injected instead of using DateTime.Now,
    //    so tests can later replace it with a fake clock.
    public sealed class Handler(TimeProvider timeProvider) : IQueryHandler<Query, Response>
    {
        public Task<Result<Response>> Handle(Query query, CancellationToken cancellationToken)
        {
            var utcNow = timeProvider.GetUtcNow();
            var localZone = timeProvider.LocalTimeZone;

            var response = new Response(
                UtcNow: utcNow,
                LocalNow: TimeZoneInfo.ConvertTime(utcNow, localZone),
                TimeZone: localZone.Id);

            return Task.FromResult<Result<Response>>(response);
        }
    }

    // 4. The endpoint: maps the route and calls the injected handler.
    public sealed class Endpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapGet("server/time", HandleAsync)
                .WithName(nameof(GetServerTime))
                .WithTags("Server");

        private static async Task<IResult> HandleAsync(
            IQueryHandler<Query, Response> handler,
            CancellationToken cancellationToken)
        {
            var result = await handler.Handle(new Query(), cancellationToken);
            return result.ToHttpResult();
        }
    }
}
