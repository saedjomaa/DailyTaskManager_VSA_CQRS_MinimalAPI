using FluentValidation;

namespace DailyTaskManager.Web.Features.Projects.DeleteProject;

public sealed class DeleteProjectCommandValidator : AbstractValidator<DeleteProjectCommand>
{
    public DeleteProjectCommandValidator()
    {
        RuleFor(command => command.ProjectId).NotEmpty();
    }
}
