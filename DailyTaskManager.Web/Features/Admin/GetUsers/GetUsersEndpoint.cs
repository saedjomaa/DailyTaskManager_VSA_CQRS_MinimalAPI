using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Admin.GetUsers;

/// <summary>
/// Slice: GET /api/admin/users — every user account, for admins only.
/// Account details only (name, email, lockout, roles): an admin does not see users' projects or tasks.
/// </summary>
public sealed class GetUsersEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapGet("admin/users", HandleAsync)
            .WithName("GetUsers")
            .WithTags("Admin")
            // Stricter than the /api group's "logged in": the Admin role is required too.
            .RequireAuthorization(Policies.AdminOnly)
            .WithSummary("List all users (Admin)")
            .WithDescription("Admin only. Log in as admin@dailytasks.local / Admin123!. A normal user gets 403.")
            .Produces<IReadOnlyList<GetUsersResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

    private static async Task<IResult> HandleAsync(
        IQueryHandler<GetUsersQuery, IReadOnlyList<GetUsersResponse>> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(new GetUsersQuery(), cancellationToken);
        return result.ToHttpResult();
    }
}
