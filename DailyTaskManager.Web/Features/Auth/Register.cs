using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.RateLimiting;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Domain;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Auth;

/// <summary>
/// Slice: POST /api/auth/register — creates a new account through ASP.NET Core Identity's UserManager.
/// The password is never stored: only its hash. Logging in (and getting a token) comes in phase 15.
/// </summary>
public static class Register
{
    // 1. The request: the JSON body of the POST.
    public sealed record Command(string FullName, string Email, string Password) : ICommand<Response>;

    // 2. Simple shape checks. The PASSWORD RULES are not repeated here: Identity checks them
    //    (options in AddUserIdentity), and the handler returns its messages as validation errors.
    public sealed class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(command => command.FullName)
                .NotEmpty()
                .MaximumLength(ApplicationUser.MaximumFullNameLength);

            RuleFor(command => command.Email)
                .NotEmpty()
                .MaximumLength(ApplicationUser.MaximumEmailLength)
                .EmailAddress();

            RuleFor(command => command.Password)
                .NotEmpty()
                .MaximumLength(100);
        }
    }

    // 3. The response. Never send the password hash back.
    public sealed record Response(Guid Id, string FullName, string Email);

    // 4. The handler. UserManager does the real work: hash, password rules, unique email, save.
    public sealed class Handler(UserManager<ApplicationUser> userManager, TimeProvider timeProvider)
        : ICommandHandler<Command, Response>
    {
        public static readonly Error EmailTaken =
            Error.Conflict("Auth.EmailTaken", "An account with this email already exists.");

        public async Task<Result<Response>> Handle(Command command, CancellationToken cancellationToken)
        {
            var user = ApplicationUser.Create(command.FullName, command.Email, timeProvider.GetUtcNow().UtcDateTime);

            IdentityResult identityResult;
            try
            {
                // Checks the password rules and the unique email/user name, hashes the password, saves the user.
                identityResult = await userManager.CreateAsync(user, command.Password);
            }
            catch (DbUpdateException)
            {
                // Two requests with the same email at the same moment: both passed Identity's check,
                // but the unique index on NormalizedUserName lets only one in.
                return EmailTaken;
            }

            return identityResult.Succeeded
                ? new Response(user.Id, user.FullName, user.Email!)
                : ToError(identityResult.Errors);
        }

        /// <summary>Identity reports failures as IdentityError codes; turn them into our Error types.</summary>
        private static Error ToError(IEnumerable<IdentityError> errors)
        {
            var list = errors.ToList();

            if (list.Any(error => error.Code is "DuplicateEmail" or "DuplicateUserName"))
            {
                return EmailTaken;   // 409
            }

            // Everything else is a problem with the input → 400 with the messages per field,
            // e.g. { "password": ["Passwords must have at least one digit ('0'-'9')."] }.
            var fieldErrors = list
                .GroupBy(error => error.Code.StartsWith("Password", StringComparison.Ordinal) ? "password" : "email")
                .ToDictionary(group => group.Key, group => group.Select(error => error.Description).ToArray());

            return new ValidationError(fieldErrors);
        }
    }

    // 5. The endpoint.
    public sealed class Endpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapPost("auth/register", HandleAsync)
                .WithName(nameof(Register))
                .AllowAnonymous()   // public: a new user has no account yet
                .WithTags("Auth")
                .WithSummary("Register a new account")
                .WithDescription("Creates a user. Password: at least 8 characters, with a lowercase letter and a digit.")
                // Same limit as login: stops one address from creating accounts in bulk.
                .RequireRateLimiting(RateLimitingExtensions.AuthPolicy)
                .Produces<Response>(StatusCodes.Status201Created)
                .ProducesValidationProblem()
                .ProducesProblem(StatusCodes.Status409Conflict)
                .ProducesProblem(StatusCodes.Status429TooManyRequests);

        // [FromBody] is not needed: a record parameter of a POST is read from the JSON body automatically.
        private static async Task<IResult> HandleAsync(
            Command command,
            ICommandHandler<Command, Response> handler,
            CancellationToken cancellationToken)
        {
            var result = await handler.Handle(command, cancellationToken);

            // 201 Created: something new exists now. No Location header: the new user can only read
            // their own data through /api/auth/me after logging in, there is no "/api/users/{id}".
            return result.ToHttpResult(user => TypedResults.Created((string?)null, user));
        }
    }
}
