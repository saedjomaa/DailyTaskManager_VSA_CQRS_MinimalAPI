using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.RateLimiting;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Domain;
using FluentValidation;
using Microsoft.AspNetCore.Identity;

namespace DailyTaskManager.Web.Features.Auth;

/// <summary>
/// Slice: POST /api/auth/login — checks email + password and returns a JWT.
/// The Vue app sends that token with every later request: "Authorization: Bearer {token}".
/// </summary>
public static class Login
{
    // 1. The request.
    public sealed record Command(string Email, string Password) : ICommand<Response>;

    // 2. Only "is something there?". No password rules here: a login never says what a valid password looks like.
    public sealed class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(command => command.Email).NotEmpty().MaximumLength(ApplicationUser.MaximumEmailLength);
            RuleFor(command => command.Password).NotEmpty().MaximumLength(100);
        }
    }

    // 3. The response: the token, when it expires, and who logged in (so the UI can say "Hello, Sara").
    public sealed record Response(string AccessToken, DateTimeOffset ExpiresAtUtc, UserResponse User);

    public sealed record UserResponse(Guid Id, string FullName, string Email);

    // 4. The handler.
    public sealed class Handler(UserManager<ApplicationUser> userManager, TokenService tokenService)
        : ICommandHandler<Command, Response>
    {
        // The SAME error for "no such email" and "wrong password": otherwise an attacker could find out
        // which emails have an account.
        public static readonly Error InvalidCredentials =
            Error.Unauthorized("Auth.InvalidCredentials", "Email or password is incorrect.");

        public static readonly Error LockedOut =
            Error.Unauthorized("Auth.LockedOut", "Too many failed attempts. Try again in a few minutes.");

        public async Task<Result<Response>> Handle(Command command, CancellationToken cancellationToken)
        {
            var user = await userManager.FindByEmailAsync(command.Email.Trim());
            if (user is null)
            {
                return InvalidCredentials;
            }

            // Identity's lockout: after MaxFailedAccessAttempts (5) wrong passwords the account is locked
            // for DefaultLockoutTimeSpan (5 minutes). While locked, even the right password is refused.
            if (await userManager.IsLockedOutAsync(user))
            {
                return LockedOut;
            }

            if (!await userManager.CheckPasswordAsync(user, command.Password))
            {
                // Counts the failure; on the 5th one Identity sets LockoutEnd = now + 5 minutes.
                await userManager.AccessFailedAsync(user);
                return await userManager.IsLockedOutAsync(user) ? LockedOut : InvalidCredentials;
            }

            // Right password: start counting failures from zero again.
            await userManager.ResetAccessFailedCountAsync(user);

            var token = tokenService.CreateToken(user);
            return new Response(token.Token, token.ExpiresAtUtc, new UserResponse(user.Id, user.FullName, user.Email!));
        }
    }

    // 5. The endpoint.
    public sealed class Endpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapPost("auth/login", HandleAsync)
                .WithName(nameof(Login))
                .AllowAnonymous()   // public: you can't be logged in before logging in
                .WithTags("Auth")
                .WithSummary("Log in")
                .WithDescription("Checks email and password and returns a JWT access token. Demo: demo@dailytasks.local / Demo123!")
                // At most a few attempts per minute from the same IP address (see AddAuthRateLimiting).
                .RequireRateLimiting(RateLimitingExtensions.AuthPolicy)
                .Produces<Response>(StatusCodes.Status200OK)
                .ProducesValidationProblem()
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .ProducesProblem(StatusCodes.Status429TooManyRequests);

        private static async Task<IResult> HandleAsync(
            Command command,
            ICommandHandler<Command, Response> handler,
            CancellationToken cancellationToken)
        {
            var result = await handler.Handle(command, cancellationToken);
            return result.ToHttpResult();
        }
    }
}
