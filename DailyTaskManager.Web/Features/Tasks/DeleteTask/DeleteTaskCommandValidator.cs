using FluentValidation;

namespace DailyTaskManager.Web.Features.Tasks.DeleteTask;

public sealed class DeleteTaskCommandValidator : AbstractValidator<DeleteTaskCommand>
{
    public DeleteTaskCommandValidator()
    {
        RuleFor(command => command.TaskId).NotEmpty();
    }
}
