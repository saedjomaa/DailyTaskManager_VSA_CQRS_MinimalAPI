using DailyTaskManager.Web.Common.Cqrs;

namespace DailyTaskManager.Web.Features.Attachments.UploadAttachment;

/// <summary>
/// One uploaded file for a task. The endpoint copies these values out of the IFormFile, so the command (and the
/// handler) don't depend on ASP.NET Core's form types. Content is the file's bytes as a stream: the file is
/// never loaded completely into memory.
/// </summary>
public sealed record UploadAttachmentCommand(
    Guid TaskId,
    string FileName,
    string ContentType,
    long SizeBytes,
    Stream Content) : ICommand<UploadAttachmentResponse>;
