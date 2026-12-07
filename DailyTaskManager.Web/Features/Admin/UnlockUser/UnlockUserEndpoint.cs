using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Admin.UnlockUser;

/// <summary>
/// Slice: POST /api/admin/users/{id}/unlock — ends the Identity lockout of an account (after 5 wrong passwords),
/// so the user can log in again right away instead of waiting. Admins only.
/// </summary>
public sealed class UnlockUserEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        // {id:guid}: the route only matches a Guid; "/users/abc/unlock" never reaches the handler (404).
        app.MapPost("admin/users/{id:guid}/unlock", HandleAsync)
            .WithName("UnlockUser")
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
        ICommandHandler<UnlockUserCommand> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(new UnlockUserCommand(id), cancellationToken);
        return result.ToHttpResult();   // success → 204 No Content
    }
}
