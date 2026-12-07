using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Server.GetServerTime;

/// <summary>
/// Slice: GET /api/server/time?timeZone=... — returns the server's current time,
/// optionally converted to another time zone. Maps the route and calls the injected (already decorated) handler.
/// </summary>
public sealed class GetServerTimeEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapGet("server/time", HandleAsync)
            .WithName("GetServerTime")
            .AllowAnonymous()   // public: a harmless demo endpoint
            .WithTags("Server")
            // Documentation for OpenAPI/Scalar. HandleAsync returns IResult, which says nothing about
            // the possible responses, so we describe them here.
            .WithSummary("Get the server time")
            .WithDescription("Returns the current server time, optionally converted to a time zone such as 'UTC' or 'Arab Standard Time'.")
            .Produces<GetServerTimeResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem();

    private static async Task<IResult> HandleAsync(
        string? timeZone,
        IQueryHandler<GetServerTimeQuery, GetServerTimeResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(new GetServerTimeQuery(timeZone), cancellationToken);
        return result.ToHttpResult();
    }
}
