namespace DailyTaskManager.Web.Domain;

/// <summary>
/// A file uploaded to a task. Only its details live in the database;
/// the file itself is saved on disk under StoredFileName (phase 26).
/// </summary>
public sealed class Attachment
{
    public const int MaximumFileNameLength = 255;
    public const long MaximumSizeBytes = 10 * 1024 * 1024; // 10 MB

    private Attachment() { }

    public Guid Id { get; private set; }

    /// <summary>Foreign key: the task the file belongs to (TaskItem 1 ── * Attachment).</summary>
    public Guid TaskItemId { get; private set; }

    /// <summary>The original name shown to the user, e.g. "design.pdf".</summary>
    public string FileName { get; private set; } = null!;

    public string ContentType { get; private set; } = null!;
    public long SizeBytes { get; private set; }

    /// <summary>The safe name used on disk (a new id), never the user's file name.</summary>
    public string StoredFileName { get; private set; } = null!;

    public DateTime UploadedAtUtc { get; private set; }

    public static Attachment Create(Guid taskItemId, string fileName, string contentType, long sizeBytes, DateTime uploadedAtUtc)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(taskItemId, Guid.Empty);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentType);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(fileName.Length, MaximumFileNameLength);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sizeBytes);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(sizeBytes, MaximumSizeBytes);

        var id = Guid.CreateVersion7();
        return new Attachment
        {
            Id = id,
            TaskItemId = taskItemId,
            FileName = fileName,
            ContentType = contentType,
            SizeBytes = sizeBytes,
            StoredFileName = id.ToString("N"),
            UploadedAtUtc = uploadedAtUtc
        };
    }
}
