using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;
using FluentValidation;

namespace DailyTaskManager.Web.Features.Server;

/// <summary>
/// Slice: GET /api/server/time?timeZone=... — returns the server's current time,
/// optionally converted to another time zone.
/// Query, validator, response, handler and endpoint, all in this one file.
/// </summary>
public static class GetServerTime
{
    // 1. The request. TimeZone is optional, e.g. "Arab Standard Time" or "UTC".
    public sealed record Query(string? TimeZone) : IQuery<Response>;

    // 2. The validation rules. They run in ValidationDecorator, BEFORE the handler.
    public sealed class Validator : AbstractValidator<Query>
    {
        public Validator()
        {
            RuleFor(query => query.TimeZone)
                .MaximumLength(100)
                .Must(BeAKnownTimeZone).WithMessage("Unknown time zone '{PropertyValue}'.")
                .When(query => !string.IsNullOrWhiteSpace(query.TimeZone));
        }

        private static bool BeAKnownTimeZone(string? id) => TimeZoneInfo.TryFindSystemTimeZoneById(id!, out _);
    }

    // 3. The response: what the client receives as JSON.
    public sealed record Response(DateTimeOffset UtcNow, DateTimeOffset LocalNow, string TimeZone);

    // 4. The handler: the logic. It can trust the input, because the validator already checked it.
    //    TimeProvider is injected instead of using DateTime.Now, so tests can use a fake clock.
    public sealed class Handler(TimeProvider timeProvider) : IQueryHandler<Query, Response>
    {
        public Task<Result<Response>> Handle(Query query, CancellationToken cancellationToken)
        {
            var utcNow = timeProvider.GetUtcNow();
            var zone = string.IsNullOrWhiteSpace(query.TimeZone)
                ? timeProvider.LocalTimeZone
                : TimeZoneInfo.FindSystemTimeZoneById(query.TimeZone);

            var response = new Response(
                UtcNow: utcNow,
                LocalNow: TimeZoneInfo.ConvertTime(utcNow, zone),
                TimeZone: zone.Id);

            return Task.FromResult<Result<Response>>(response);
        }
    }

    // 5. The endpoint: maps the route and calls the injected (already decorated) handler.
    public sealed class Endpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapGet("server/time", HandleAsync)
                .WithName(nameof(GetServerTime))
                .AllowAnonymous()   // public: a harmless demo endpoint
                .WithTags("Server")
                // Documentation for OpenAPI/Scalar. HandleAsync returns IResult, which says nothing about
                // the possible responses, so we describe them here.
                .WithSummary("Get the server time")
                .WithDescription("Returns the current server time, optionally converted to a time zone such as 'UTC' or 'Arab Standard Time'.")
                .Produces<Response>(StatusCodes.Status200OK)
                .ProducesValidationProblem();

        private static async Task<IResult> HandleAsync(
            string? timeZone,
            IQueryHandler<Query, Response> handler,
            CancellationToken cancellationToken)
        {
            var result = await handler.Handle(new Query(timeZone), cancellationToken);
            return result.ToHttpResult();
        }
    }
}
