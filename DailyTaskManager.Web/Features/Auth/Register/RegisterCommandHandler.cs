using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Auth.Register;

/// <summary>UserManager does the real work: hash, password rules, unique email, save.</summary>
public sealed class RegisterCommandHandler(UserManager<ApplicationUser> userManager, TimeProvider timeProvider)
    : ICommandHandler<RegisterCommand, RegisterResponse>
{
    public async Task<Result<RegisterResponse>> Handle(RegisterCommand command, CancellationToken cancellationToken)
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
            return AuthErrors.EmailTaken;
        }

        return identityResult.Succeeded
            ? new RegisterResponse(user.Id, user.FullName, user.Email!)
            : ToError(identityResult.Errors);
    }

    /// <summary>Identity reports failures as IdentityError codes; turn them into our Error types.</summary>
    private static Error ToError(IEnumerable<IdentityError> errors)
    {
        var list = errors.ToList();

        if (list.Any(error => error.Code is "DuplicateEmail" or "DuplicateUserName"))
        {
            return AuthErrors.EmailTaken;   // 409
        }

        // Everything else is a problem with the input → 400 with the messages per field,
        // e.g. { "password": ["Passwords must have at least one digit ('0'-'9')."] }.
        var fieldErrors = list
            .GroupBy(error => error.Code.StartsWith("Password", StringComparison.Ordinal) ? "password" : "email")
            .ToDictionary(group => group.Key, group => group.Select(error => error.Description).ToArray());

        return new ValidationError(fieldErrors);
    }
}
