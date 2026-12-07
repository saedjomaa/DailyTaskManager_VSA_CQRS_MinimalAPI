using FluentValidation;

namespace DailyTaskManager.Web.Features.Projects.GetProjectById;

public sealed class GetProjectByIdQueryValidator : AbstractValidator<GetProjectByIdQuery>
{
    public GetProjectByIdQueryValidator()
    {
        RuleFor(query => query.ProjectId).NotEmpty();
    }
}
