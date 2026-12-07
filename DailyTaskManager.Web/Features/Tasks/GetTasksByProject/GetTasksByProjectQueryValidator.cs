using DailyTaskManager.Web.Common.Paging;
using FluentValidation;

namespace DailyTaskManager.Web.Features.Tasks.GetTasksByProject;

public sealed class GetTasksByProjectQueryValidator : AbstractValidator<GetTasksByProjectQuery>
{
    public GetTasksByProjectQueryValidator()
    {
        RuleFor(query => query.ProjectId).NotEmpty();
        RuleFor(query => query.Status).IsInEnum();
        RuleFor(query => query.Priority).IsInEnum();
        RuleFor(query => query.Search).MaximumLength(100);

        // A date range must not be upside down.
        RuleFor(query => query.DueTo)
            .GreaterThanOrEqualTo(query => query.DueFrom)
            .When(query => query.DueFrom is not null && query.DueTo is not null)
            .WithMessage("dueTo must be on or after dueFrom.");

        RuleFor(query => query.Sort)
            .Must(sort => sort is null || GetTasksByProjectQuery.SortOptions.Contains(sort))
            .WithMessage($"Sort must be one of: {string.Join(", ", GetTasksByProjectQuery.SortOptions)}.");

        RuleFor(query => query.Page).GreaterThanOrEqualTo(1);
        RuleFor(query => query.PageSize).InclusiveBetween(1, PagingExtensions.MaximumPageSize);
    }
}
