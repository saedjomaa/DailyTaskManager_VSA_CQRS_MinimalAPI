using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Domain;
using Microsoft.AspNetCore.Identity;

namespace DailyTaskManager.Web.Features.Admin.UnlockUser;

/// <summary>UserManager changes the lockout fields; we never edit them by hand.</summary>
public sealed class UnlockUserCommandHandler(UserManager<ApplicationUser> userManager)
    : ICommandHandler<UnlockUserCommand>
{
    public async Task<Result> Handle(UnlockUserCommand command, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(command.UserId.ToString());
        if (user is null)
        {
            return Result.Failure(AdminErrors.UserNotFound);
        }

        // LockoutEnd = null → not locked any more. Also reset the failure counter, otherwise the
        // user would be locked again after only a few more wrong passwords.
        await userManager.SetLockoutEndDateAsync(user, null);
        await userManager.ResetAccessFailedCountAsync(user);

        // Unlocking a user who isn't locked is fine too: the end result is the same ("idempotent").
        return Result.Success();
    }
}
