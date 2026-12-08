using DailyTaskManager.Web.Common.Paging;
using FluentValidation;

namespace DailyTaskManager.Web.Features.Attachments.GetAttachments;

public sealed class GetAttachmentsQueryValidator : AbstractValidator<GetAttachmentsQuery>
{
    public GetAttachmentsQueryValidator()
    {
        RuleFor(query => query.TaskId).NotEmpty();
        RuleFor(query => query.Page).GreaterThanOrEqualTo(1);
        RuleFor(query => query.PageSize).InclusiveBetween(1, PagingExtensions.MaximumPageSize);
    }
}
