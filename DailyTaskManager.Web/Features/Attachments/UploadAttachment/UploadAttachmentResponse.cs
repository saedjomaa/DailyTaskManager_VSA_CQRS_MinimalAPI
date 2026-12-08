namespace DailyTaskManager.Web.Features.Attachments.UploadAttachment;

/// <summary>The new attachment's details. StoredFileName is never sent: it is an internal detail of the server.</summary>
public sealed record UploadAttachmentResponse(
    Guid Id,
    Guid TaskId,
    string FileName,
    string ContentType,
    long SizeBytes,
    DateTime UploadedAtUtc);
