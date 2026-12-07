using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Domain;
using FluentValidation;
using Microsoft.AspNetCore.Identity;

namespace DailyTaskManager.Web.Features.Admin;

/// <summary>
/// Slice: POST /api/admin/users/{id}/unlock — ends the Identity lockout of an account (after 5 wrong passwords),
/// so the user can log in again right away instead of waiting. Admins only.
/// </summary>
public static class UnlockUser
{
    // 1. The request: the user id, from the route. A command that returns no value (→ 204 No Content).
    public sealed record Command(Guid UserId) : ICommand;

    // 2. Validation.
    public sealed class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(command => command.UserId).NotEmpty();
        }
    }

    // 3. The handler. UserManager changes the lockout fields; we never edit them by hand.
    public sealed class Handler(UserManager<ApplicationUser> userManager) : ICommandHandler<Command>
    {
        public static readonly Error NotFound =
            Error.NotFound("Admin.UserNotFound", "No user with this id exists.");

        public async Task<Result> Handle(Command command, CancellationToken cancellationToken)
        {
            var user = await userManager.FindByIdAsync(command.UserId.ToString());
            if (user is null)
            {
                return Result.Failure(NotFound);
            }

            // LockoutEnd = null → not locked any more. Also reset the failure counter, otherwise the
            // user would be locked again after only a few more wrong passwords.
            await userManager.SetLockoutEndDateAsync(user, null);
            await userManager.ResetAccessFailedCountAsync(user);

            // Unlocking a user who isn't locked is fine too: the end result is the same ("idempotent").
            return Result.Success();
        }
    }

    // 4. The endpoint.
    public sealed class Endpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app) =>
            // {id:guid}: the route only matches a Guid; "/users/abc/unlock" never reaches the handler (404).
            app.MapPost("admin/users/{id:guid}/unlock", HandleAsync)
                .WithName(nameof(UnlockUser))
                .WithTags("Admin")
                .RequireAuthorization(Policies.AdminOnly)
                .WithSummary("Unlock a user (Admin)")
                .WithDescription("Admin only. Ends the lockout caused by too many wrong passwords. Take the id from GET /api/admin/users.")
                .Produces(StatusCodes.Status204NoContent)
                .ProducesValidationProblem()
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .ProducesProblem(StatusCodes.Status403Forbidden)
                .ProducesProblem(StatusCodes.Status404NotFound);

        private static async Task<IResult> HandleAsync(
            Guid id,
            ICommandHandler<Command> handler,
            CancellationToken cancellationToken)
        {
            var result = await handler.Handle(new Command(id), cancellationToken);
            return result.ToHttpResult();   // success → 204 No Content
        }
    }
}
