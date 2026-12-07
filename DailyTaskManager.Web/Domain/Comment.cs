namespace DailyTaskManager.Web.Domain;

/// <summary>A note written by a user on a task.</summary>
public sealed class Comment
{
    public const int MaximumTextLength = 2000;

    private Comment() { }

    public Guid Id { get; private set; }

    /// <summary>Foreign key: the task the comment is on (TaskItem 1 ── * Comment).</summary>
    public Guid TaskItemId { get; private set; }

    /// <summary>Foreign key: the user who wrote it (ApplicationUser 1 ── * Comment).</summary>
    public Guid AuthorId { get; private set; }

    public string Text { get; private set; } = null!;
    public DateTime CreatedAtUtc { get; private set; }

    public static Comment Create(Guid taskItemId, Guid authorId, string text, DateTime createdAtUtc)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(taskItemId, Guid.Empty);
        ArgumentOutOfRangeException.ThrowIfEqual(authorId, Guid.Empty);
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(text.Trim().Length, MaximumTextLength);

        return new Comment
        {
            Id = Guid.CreateVersion7(),
            TaskItemId = taskItemId,
            AuthorId = authorId,
            Text = text.Trim(),
            CreatedAtUtc = createdAtUtc
        };
    }
}
