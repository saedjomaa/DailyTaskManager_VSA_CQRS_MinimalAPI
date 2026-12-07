using DailyTaskManager.Web.Domain;
using FluentValidation;

namespace DailyTaskManager.Web.Features.Auth.Register;

/// <summary>
/// Simple shape checks. The PASSWORD RULES are not repeated here: Identity checks them
/// (options in AddUserIdentity), and the handler returns its messages as validation errors.
/// </summary>
public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(command => command.FullName)
            .NotEmpty()
            .MaximumLength(ApplicationUser.MaximumFullNameLength);

        RuleFor(command => command.Email)
            .NotEmpty()
            .MaximumLength(ApplicationUser.MaximumEmailLength)
            .EmailAddress();

        RuleFor(command => command.Password)
            .NotEmpty()
            .MaximumLength(100);
    }
}
