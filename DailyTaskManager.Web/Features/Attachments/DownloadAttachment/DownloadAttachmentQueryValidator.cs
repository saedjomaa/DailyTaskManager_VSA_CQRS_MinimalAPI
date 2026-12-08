using FluentValidation;

namespace DailyTaskManager.Web.Features.Attachments.DownloadAttachment;

public sealed class DownloadAttachmentQueryValidator : AbstractValidator<DownloadAttachmentQuery>
{
    public DownloadAttachmentQueryValidator()
    {
        RuleFor(query => query.AttachmentId).NotEmpty();
    }
}
