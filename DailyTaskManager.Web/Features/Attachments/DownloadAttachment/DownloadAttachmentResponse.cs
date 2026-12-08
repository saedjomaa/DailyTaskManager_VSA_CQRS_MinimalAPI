namespace DailyTaskManager.Web.Features.Attachments.DownloadAttachment;

/// <summary>
/// Not JSON: the endpoint turns this into a file response. Content is an open stream to the file on disk;
/// the file result sends it and then closes it.
/// </summary>
public sealed record DownloadAttachmentResponse(Stream Content, string ContentType, string FileName);
