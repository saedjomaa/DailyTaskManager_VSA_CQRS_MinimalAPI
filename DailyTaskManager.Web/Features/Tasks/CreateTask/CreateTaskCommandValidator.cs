using FluentValidation;

namespace DailyTaskManager.Web.Features.Tasks.CreateTask;

/// <summary>Rules shared with UpdateTask, see <see cref="TaskRules"/>.</summary>
public sealed class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
{
    public CreateTaskCommandValidator()
    {
        RuleFor(command => command.ProjectId).NotEmpty();
        RuleFor(command => command.Title).ValidTaskTitle();
        RuleFor(command => command.Description).ValidTaskDescription();
        RuleFor(command => command.Priority).ValidTaskPriority();
        RuleFor(command => command.TagIds).ValidTaskTagIds();
    }
}
