using DailyTaskManager.Web.Domain;
using FluentValidation;

namespace DailyTaskManager.Web.Features.Auth.Login;

/// <summary>Only "is something there?". No password rules here: a login never says what a valid password looks like.</summary>
public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(command => command.Email).NotEmpty().MaximumLength(ApplicationUser.MaximumEmailLength);
        RuleFor(command => command.Password).NotEmpty().MaximumLength(100);
    }
}
