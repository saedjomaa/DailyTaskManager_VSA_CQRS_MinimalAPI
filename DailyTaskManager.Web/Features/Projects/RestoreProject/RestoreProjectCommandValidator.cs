using FluentValidation;

namespace DailyTaskManager.Web.Features.Projects.RestoreProject;

public sealed class RestoreProjectCommandValidator : AbstractValidator<RestoreProjectCommand>
{
    public RestoreProjectCommandValidator()
    {
        RuleFor(command => command.ProjectId).NotEmpty();
    }
}
