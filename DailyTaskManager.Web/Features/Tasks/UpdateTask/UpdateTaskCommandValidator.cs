using FluentValidation;

namespace DailyTaskManager.Web.Features.Tasks.UpdateTask;

/// <summary>Rules shared with CreateTask, see <see cref="TaskRules"/>. Here Priority is required (PUT).</summary>
public sealed class UpdateTaskCommandValidator : AbstractValidator<UpdateTaskCommand>
{
    public UpdateTaskCommandValidator()
    {
        RuleFor(command => command.TaskId).NotEmpty();
        RuleFor(command => command.Title).ValidTaskTitle();
        RuleFor(command => command.Description).ValidTaskDescription();
        RuleFor(command => command.Priority).NotNull().ValidTaskPriority();
        RuleFor(command => command.TagIds).ValidTaskTagIds();
    }
}
