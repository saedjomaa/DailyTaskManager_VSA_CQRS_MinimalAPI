namespace DailyTaskManager.Web.Domain;

/// <summary>A label such as "urgent" or "frontend", owned by one user and put on many tasks.</summary>
public sealed class Tag
{
    public const int MaximumNameLength = 50;
    public const string DefaultColor = "#64748b";

    private Tag() { }

    public Guid Id { get; private set; }

    /// <summary>Foreign key: the user who owns the tag (ApplicationUser 1 ── * Tag).</summary>
    public Guid OwnerId { get; private set; }

    public string Name { get; private set; } = null!;
    public string Color { get; private set; } = DefaultColor;

    public static Tag Create(Guid ownerId, string name, string? color)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(ownerId, Guid.Empty);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(name.Trim().Length, MaximumNameLength);

        return new Tag
        {
            Id = Guid.CreateVersion7(),
            OwnerId = ownerId,
            Name = name.Trim(),
            Color = string.IsNullOrWhiteSpace(color) ? DefaultColor : color.Trim()
        };
    }
}
