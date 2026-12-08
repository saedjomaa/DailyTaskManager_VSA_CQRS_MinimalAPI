using FluentValidation;

namespace DailyTaskManager.Web.Features.Tags.DeleteTag;

public sealed class DeleteTagCommandValidator : AbstractValidator<DeleteTagCommand>
{
    public DeleteTagCommandValidator()
    {
        RuleFor(command => command.TagId).NotEmpty();
    }
}
