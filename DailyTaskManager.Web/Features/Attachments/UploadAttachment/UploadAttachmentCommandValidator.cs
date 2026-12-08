using DailyTaskManager.Web.Domain;
using FluentValidation;

namespace DailyTaskManager.Web.Features.Attachments.UploadAttachment;

public sealed class UploadAttachmentCommandValidator : AbstractValidator<UploadAttachmentCommand>
{
    public UploadAttachmentCommandValidator()
    {
        RuleFor(command => command.TaskId).NotEmpty();

        RuleFor(command => command.FileName)
            .NotEmpty()
            .MaximumLength(Attachment.MaximumFileNameLength);

        RuleFor(command => command.ContentType)
            .NotEmpty()
            .MaximumLength(100);

        // 0 bytes = an empty file, nothing to keep. The maximum is the entity's (10 MB).
        RuleFor(command => command.SizeBytes)
            .GreaterThan(0).WithMessage("The file is empty.")
            .LessThanOrEqualTo(Attachment.MaximumSizeBytes)
            .WithMessage($"The file is too large (maximum {Attachment.MaximumSizeBytes / 1024 / 1024} MB).");
    }
}
