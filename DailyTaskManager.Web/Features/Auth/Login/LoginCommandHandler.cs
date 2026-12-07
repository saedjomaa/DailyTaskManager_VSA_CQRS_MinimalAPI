using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Domain;
using Microsoft.AspNetCore.Identity;

namespace DailyTaskManager.Web.Features.Auth.Login;

public sealed class LoginCommandHandler(UserManager<ApplicationUser> userManager, TokenService tokenService)
    : ICommandHandler<LoginCommand, LoginResponse>
{
    public async Task<Result<LoginResponse>> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(command.Email.Trim());
        if (user is null)
        {
            return AuthErrors.InvalidCredentials;
        }

        // Identity's lockout: after MaxFailedAccessAttempts (5) wrong passwords the account is locked
        // for DefaultLockoutTimeSpan (5 minutes). While locked, even the right password is refused.
        if (await userManager.IsLockedOutAsync(user))
        {
            return AuthErrors.LockedOut;
        }

        if (!await userManager.CheckPasswordAsync(user, command.Password))
        {
            // Counts the failure; on the 5th one Identity sets LockoutEnd = now + 5 minutes.
            await userManager.AccessFailedAsync(user);
            return await userManager.IsLockedOutAsync(user) ? AuthErrors.LockedOut : AuthErrors.InvalidCredentials;
        }

        // Right password: start counting failures from zero again.
        await userManager.ResetAccessFailedCountAsync(user);

        // The user's roles are read ONCE, here, and written into the token. Later requests read them from
        // the token, without asking the database. (So a role change takes effect at the next login.)
        var roles = (await userManager.GetRolesAsync(user)).ToList();

        var token = tokenService.CreateToken(user, roles);
        return new LoginResponse(
            token.Token,
            token.ExpiresAtUtc,
            new LoginUserResponse(user.Id, user.FullName, user.Email!, roles));
    }
}
