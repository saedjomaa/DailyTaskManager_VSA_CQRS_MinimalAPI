using DailyTaskManager.Web.Domain;
using FluentValidation;

namespace DailyTaskManager.Web.Features.Comments.AddComment;

public sealed class AddCommentCommandValidator : AbstractValidator<AddCommentCommand>
{
    public AddCommentCommandValidator()
    {
        RuleFor(command => command.TaskId).NotEmpty();
        RuleFor(command => command.Text)
            .NotEmpty()
            .MaximumLength(Comment.MaximumTextLength);
    }
}
