using DailyTaskManager.Web.Common.Paging;
using FluentValidation;

namespace DailyTaskManager.Web.Features.Projects.GetProjects;

/// <summary>Reject bad values with a clear 400 instead of guessing what the client meant.</summary>
public sealed class GetProjectsQueryValidator : AbstractValidator<GetProjectsQuery>
{
    public GetProjectsQueryValidator()
    {
        RuleFor(query => query.Search).MaximumLength(100);

        RuleFor(query => query.Sort)
            .Must(sort => sort is null || GetProjectsQuery.SortOptions.Contains(sort))
            .WithMessage($"Sort must be one of: {string.Join(", ", GetProjectsQuery.SortOptions)}.");

        RuleFor(query => query.Page).GreaterThanOrEqualTo(1);

        // A maximum page size stops one request from loading the whole table.
        RuleFor(query => query.PageSize).InclusiveBetween(1, PagingExtensions.MaximumPageSize);
    }
}
