using FluentValidation;

namespace DailyTaskManager.Web.Features.Projects.UpdateProject;

/// <summary>Same rules as CreateProject, see <see cref="ProjectRules"/>.</summary>
public sealed class UpdateProjectCommandValidator : AbstractValidator<UpdateProjectCommand>
{
    public UpdateProjectCommandValidator()
    {
        RuleFor(command => command.ProjectId).NotEmpty();
        RuleFor(command => command.Name).ValidProjectName();
        RuleFor(command => command.Description).ValidProjectDescription();
        RuleFor(command => command.Color).ValidProjectColor();
    }
}
