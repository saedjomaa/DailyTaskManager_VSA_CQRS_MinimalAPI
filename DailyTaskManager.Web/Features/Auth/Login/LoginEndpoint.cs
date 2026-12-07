using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.RateLimiting;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Auth.Login;

/// <summary>
/// Slice: POST /api/auth/login — checks email + password and returns a JWT.
/// The Vue app sends that token with every later request: "Authorization: Bearer {token}".
/// </summary>
public sealed class LoginEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapPost("auth/login", HandleAsync)
            .WithName("Login")
            .AllowAnonymous()   // public: you can't be logged in before logging in
            .WithTags("Auth")
            .WithSummary("Log in")
            .WithDescription("Checks email and password and returns a JWT access token. Demo: demo@dailytasks.local / Demo123!")
            // At most a few attempts per minute from the same IP address (see AddAuthRateLimiting).
            .RequireRateLimiting(RateLimitingExtensions.AuthPolicy)
            .Produces<LoginResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);

    private static async Task<IResult> HandleAsync(
        LoginCommand command,
        ICommandHandler<LoginCommand, LoginResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(command, cancellationToken);
        return result.ToHttpResult();
    }
}
