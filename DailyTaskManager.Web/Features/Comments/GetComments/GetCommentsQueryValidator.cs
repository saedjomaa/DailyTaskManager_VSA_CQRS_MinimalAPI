using DailyTaskManager.Web.Common.Paging;
using FluentValidation;

namespace DailyTaskManager.Web.Features.Comments.GetComments;

public sealed class GetCommentsQueryValidator : AbstractValidator<GetCommentsQuery>
{
    public GetCommentsQueryValidator()
    {
        RuleFor(query => query.TaskId).NotEmpty();
        RuleFor(query => query.Page).GreaterThanOrEqualTo(1);
        RuleFor(query => query.PageSize).InclusiveBetween(1, PagingExtensions.MaximumPageSize);
    }
}
