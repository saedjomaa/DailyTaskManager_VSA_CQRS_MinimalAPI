using FluentValidation;

namespace DailyTaskManager.Web.Features.Comments.DeleteComment;

public sealed class DeleteCommentCommandValidator : AbstractValidator<DeleteCommentCommand>
{
    public DeleteCommentCommandValidator()
    {
        RuleFor(command => command.CommentId).NotEmpty();
    }
}
