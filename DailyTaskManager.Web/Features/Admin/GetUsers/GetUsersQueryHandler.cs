using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Admin.GetUsers;

public sealed class GetUsersQueryHandler(AppDbContext db, TimeProvider timeProvider)
    : IQueryHandler<GetUsersQuery, IReadOnlyList<GetUsersResponse>>
{
    public async Task<Result<IReadOnlyList<GetUsersResponse>>> Handle(GetUsersQuery query, CancellationToken cancellationToken)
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
        IReadOnlyList<GetUsersResponse> users = rows
            .Select(row => new GetUsersResponse(
                row.Id,
                row.FullName,
                row.Email,
                row.CreatedAtUtc,
                IsLockedOut: row.LockoutEnd > now,
                LockoutEndUtc: row.LockoutEnd > now ? row.LockoutEnd : null,
                row.Roles))
            .ToList();

        // Result.Success(...) and not "return users;": the implicit conversion doesn't work for interface types.
        return Result.Success(users);
    }
}
