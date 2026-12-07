using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Auth.GetCurrentUser;

/// <summary>
/// Slice: GET /api/auth/me — who am I? Needs a valid token (all /api endpoints do, unless AllowAnonymous).
/// The Vue app calls it on start to check that a saved token still works and to show the user's name.
/// </summary>
public sealed class GetCurrentUserEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapGet("auth/me", HandleAsync)
            .WithName("GetCurrentUser")
            .WithTags("Auth")
            .WithSummary("Get the logged-in user")
            .WithDescription("Returns the user of the bearer token. Send the token from /api/auth/login.")
            .Produces<GetCurrentUserResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<IResult> HandleAsync(
        IQueryHandler<GetCurrentUserQuery, GetCurrentUserResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(new GetCurrentUserQuery(), cancellationToken);
        return result.ToHttpResult();
    }
}
