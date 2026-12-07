using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.RateLimiting;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Auth.Register;

/// <summary>
/// Slice: POST /api/auth/register — creates a new account through ASP.NET Core Identity's UserManager.
/// The password is never stored: only its hash.
/// </summary>
public sealed class RegisterEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapPost("auth/register", HandleAsync)
            .WithName("Register")
            .AllowAnonymous()   // public: a new user has no account yet
            .WithTags("Auth")
            .WithSummary("Register a new account")
            .WithDescription("Creates a user. Password: at least 8 characters, with a lowercase letter and a digit.")
            // Same limit as login: stops one address from creating accounts in bulk.
            .RequireRateLimiting(RateLimitingExtensions.AuthPolicy)
            .Produces<RegisterResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);

    // [FromBody] is not needed: a record parameter of a POST is read from the JSON body automatically.
    private static async Task<IResult> HandleAsync(
        RegisterCommand command,
        ICommandHandler<RegisterCommand, RegisterResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(command, cancellationToken);

        // 201 Created: something new exists now. No Location header: the new user can only read
        // their own data through /api/auth/me after logging in, there is no "/api/users/{id}".
        return result.ToHttpResult(user => TypedResults.Created((string?)null, user));
    }
}
