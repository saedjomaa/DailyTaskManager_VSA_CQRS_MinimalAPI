namespace DailyTaskManager.Web.Domain;

/// <summary>A group of tasks, owned by one user.</summary>
public sealed class Project
{
    public const int MaximumNameLength = 100;
    public const int MaximumDescriptionLength = 1000;
    public const string DefaultColor = "#3b82f6";

    private readonly List<TaskItem> _tasks = [];

    private Project() { }

    public Guid Id { get; private set; }

    /// <summary>Foreign key: the user who owns the project (ApplicationUser 1 ── * Project).</summary>
    public Guid OwnerId { get; private set; }

    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }

    /// <summary>Hex color shown in the UI, e.g. "#3b82f6".</summary>
    public string Color { get; private set; } = DefaultColor;

    public bool IsArchived { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    /// <summary>Navigation: the project's tasks (Project 1 ── * TaskItem). Read-only from outside.</summary>
    public IReadOnlyCollection<TaskItem> Tasks => _tasks;

    public static Project Create(Guid ownerId, string name, string? description, string? color, DateTime createdAtUtc)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(ownerId, Guid.Empty);

        var project = new Project
        {
            Id = Guid.CreateVersion7(),
            OwnerId = ownerId,
            CreatedAtUtc = createdAtUtc
        };

        // Validation happens here: Update() checks and sets name, description and color,
        // so Create() and Update() always apply exactly the same rules.
        project.Update(name, description, color);
        return project;
    }

    public void Update(string name, string? description, string? color)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(name.Trim().Length, MaximumNameLength);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(description?.Trim().Length ?? 0, MaximumDescriptionLength);

        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        Color = string.IsNullOrWhiteSpace(color) ? DefaultColor : color.Trim();
    }

    public void Archive() => IsArchived = true;

    public void Restore() => IsArchived = false;
}
