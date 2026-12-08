using DailyTaskManager.Web.Common.Cqrs;

namespace DailyTaskManager.Web.Features.Attachments.DownloadAttachment;

/// <summary>The attachment id from the route. A query: downloading reads, it changes nothing.</summary>
public sealed record DownloadAttachmentQuery(Guid AttachmentId) : IQuery<DownloadAttachmentResponse>;
