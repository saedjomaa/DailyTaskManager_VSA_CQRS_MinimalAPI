namespace DailyTaskManager.Web.Features.Attachments.GetAttachments;

/// <summary>One attachment in the list: details only, the bytes come from DownloadUrl.</summary>
public sealed record GetAttachmentsResponse(
    Guid Id,
    string FileName,
    string ContentType,
    long SizeBytes,
    DateTime UploadedAtUtc)
{
    // Built in C#, not in SQL: SQLite stores Guids as UPPER-case text, so "…" + Id in the query gave
    // "/api/attachments/01A25302-…". A get-only property is still written to the JSON.
    public string DownloadUrl => $"/api/attachments/{Id}/download";
}
