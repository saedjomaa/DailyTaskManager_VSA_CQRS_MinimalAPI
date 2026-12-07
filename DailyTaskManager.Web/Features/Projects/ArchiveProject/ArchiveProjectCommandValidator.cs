using FluentValidation;

namespace DailyTaskManager.Web.Features.Projects.ArchiveProject;

public sealed class ArchiveProjectCommandValidator : AbstractValidator<ArchiveProjectCommand>
{
    public ArchiveProjectCommandValidator()
    {
        RuleFor(command => command.ProjectId).NotEmpty();
    }
}
