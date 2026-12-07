using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Admin;

/// <summary>
/// Slice: GET /api/admin/users — every user account, for admins only.
/// Account details only (name, email, lockout, roles): an admin does not see users' projects or tasks.
/// </summary>
public static class GetUsers
{
    // 1. The request: no input.
    public sealed record Query : IQuery<IReadOnlyList<Response>>;

    // 2. One user in the list.
    public sealed record Response(
        Guid Id,
        string FullName,
        string Email,
        DateTime CreatedAtUtc,
        bool IsLockedOut,
        DateTimeOffset? LockoutEndUtc,
        IReadOnlyList<string> Roles);

    // 3. The handler.
    public sealed class Handler(AppDbContext db, TimeProvider timeProvider) : IQueryHandler<Query, IReadOnlyList<Response>>
    {
        public async Task<Result<IReadOnlyList<Response>>> Handle(Query query, CancellationToken cancellationToken)
        {
            var rows = await db.Users
                .AsNoTracking()
                .OrderBy(user => user.CreatedAtUtc)
                .Select(user => new
                {
                    user.Id,
                    user.FullName,
                    Email = user.Email!,
                    user.CreatedAtUtc,
                    user.LockoutEnd,
                    Roles = db.UserRoles
                        .Where(userRole => userRole.UserId == user.Id)
                        .Join(db.Roles, userRole => userRole.RoleId, role => role.Id, (_, role) => role.Name!)
                        .ToList()
                })
                .ToListAsync(cancellationToken);

            // "Locked" = LockoutEnd is in the future. Compared here in C#, not in SQL: SQLite stores
            // DateTimeOffset as text and EF Core can't compare it in a query.
            var now = timeProvider.GetUtcNow();
            IReadOnlyList<Response> users = rows
                .Select(row => new Response(
                    row.Id,
                    row.FullName,
                    row.Email,
                    row.CreatedAtUtc,
                    IsLockedOut: row.LockoutEnd > now,
                    LockoutEndUtc: row.LockoutEnd > now ? row.LockoutEnd : null,
                    row.Roles))
                .ToList();

            return Result.Success(users);
        }
    }

    // 4. The endpoint.
    public sealed class Endpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapGet("admin/users", HandleAsync)
                .WithName(nameof(GetUsers))
                .WithTags("Admin")
                // Stricter than the /api group's "logged in": the Admin role is required too.
                .RequireAuthorization(Policies.AdminOnly)
                .WithSummary("List all users (Admin)")
                .WithDescription("Admin only. Log in as admin@dailytasks.local / Admin123!. A normal user gets 403.")
                .Produces<IReadOnlyList<Response>>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .ProducesProblem(StatusCodes.Status403Forbidden);

        private static async Task<IResult> HandleAsync(
            IQueryHandler<Query, IReadOnlyList<Response>> handler,
            CancellationToken cancellationToken)
        {
            var result = await handler.Handle(new Query(), cancellationToken);
            return result.ToHttpResult();
        }
    }
}
