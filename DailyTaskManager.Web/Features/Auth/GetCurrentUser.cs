using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Auth;

/// <summary>
/// Slice: GET /api/auth/me — who am I? Needs a valid token (all /api endpoints do, unless AllowAnonymous).
/// The Vue app calls it on start to check that a saved token still works and to show the user's name.
/// </summary>
public static class GetCurrentUser
{
    // 1. The request: no input. The user comes from the token, never from the URL or body,
    //    so nobody can ask for someone else's data.
    public sealed record Query : IQuery<Response>;

    // (No validator: there is nothing to validate.)

    // 2. The response.
    public sealed record Response(Guid Id, string FullName, string Email, DateTime CreatedAtUtc, IReadOnlyList<string> Roles);

    // 3. The handler: a read, so AsNoTracking + Select straight into the response (only the needed columns).
    public sealed class Handler(AppDbContext db, ICurrentUser currentUser) : IQueryHandler<Query, Response>
    {
        public static readonly Error NotFound =
            Error.NotFound("Auth.UserNotFound", "The user of this token no longer exists.");

        public async Task<Result<Response>> Handle(Query query, CancellationToken cancellationToken)
        {
            var response = await db.Users
                .AsNoTracking()
                .Where(user => user.Id == currentUser.Id)
                .Select(user => new Response(
                    user.Id,
                    user.FullName,
                    user.Email!,
                    user.CreatedAtUtc,
                    // The role names, through the join table AspNetUserRoles → AspNetRoles. EF Core turns this
                    // into one SQL query together with the user.
                    db.UserRoles
                        .Where(userRole => userRole.UserId == user.Id)
                        .Join(db.Roles, userRole => userRole.RoleId, role => role.Id, (_, role) => role.Name!)
                        .ToList()))
                .SingleOrDefaultAsync(cancellationToken);

            // A token can outlive its user (deleted account): the token is valid, the user is gone.
            return response is null ? NotFound : response;
        }
    }

    // 4. The endpoint.
    public sealed class Endpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapGet("auth/me", HandleAsync)
                .WithName(nameof(GetCurrentUser))
                .WithTags("Auth")
                .WithSummary("Get the logged-in user")
                .WithDescription("Returns the user of the bearer token. Send the token from /api/auth/login.")
                .Produces<Response>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .ProducesProblem(StatusCodes.Status404NotFound);

        private static async Task<IResult> HandleAsync(
            IQueryHandler<Query, Response> handler,
            CancellationToken cancellationToken)
        {
            var result = await handler.Handle(new Query(), cancellationToken);
            return result.ToHttpResult();
        }
    }
}
