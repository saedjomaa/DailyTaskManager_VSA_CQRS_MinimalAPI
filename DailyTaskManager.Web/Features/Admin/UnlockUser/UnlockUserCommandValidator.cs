using FluentValidation;

namespace DailyTaskManager.Web.Features.Admin.UnlockUser;

public sealed class UnlockUserCommandValidator : AbstractValidator<UnlockUserCommand>
{
    public UnlockUserCommandValidator()
    {
        RuleFor(command => command.UserId).NotEmpty();
    }
}
