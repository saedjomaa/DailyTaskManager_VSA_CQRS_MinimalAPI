using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Auth.GetCurrentUser;

/// <summary>A read, so AsNoTracking + Select straight into the response (only the needed columns).</summary>
public sealed class GetCurrentUserQueryHandler(AppDbContext db, ICurrentUser currentUser)
    : IQueryHandler<GetCurrentUserQuery, GetCurrentUserResponse>
{
    public async Task<Result<GetCurrentUserResponse>> Handle(GetCurrentUserQuery query, CancellationToken cancellationToken)
    {
        var response = await db.Users
            .AsNoTracking()
            .Where(user => user.Id == currentUser.Id)
            .Select(user => new GetCurrentUserResponse(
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
        return response is null ? AuthErrors.UserNotFound : response;
    }
}
