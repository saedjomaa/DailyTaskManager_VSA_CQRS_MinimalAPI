using FluentValidation;

namespace DailyTaskManager.Web.Features.Projects.CreateProject;

/// <summary>Rules shared with UpdateProject, see <see cref="ProjectRules"/>.</summary>
public sealed class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommand>
{
    public CreateProjectCommandValidator()
    {
        RuleFor(command => command.Name).ValidProjectName();
        RuleFor(command => command.Description).ValidProjectDescription();
        RuleFor(command => command.Color).ValidProjectColor();
    }
}
