namespace DailyTaskManager.Web.Domain;

/// <summary>A person who logs in. Owns projects and tags, and writes comments.</summary>
public sealed class User
{
    public const int MaximumNameLength = 100;
    public const int MaximumEmailLength = 256;

    // Private: an entity can only be created through Create(), so it is always valid.
    // EF Core can still use this constructor when it loads users from the database.
    private User() { }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Email { get; private set; } = null!;

    /// <summary>Never the password itself: only its hash (made in the Register slice, phase 14).</summary>
    public string PasswordHash { get; private set; } = null!;

    public DateTime CreatedAtUtc { get; private set; }

    public static User Create(string name, string email, string passwordHash, DateTime createdAtUtc)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(name.Trim().Length, MaximumNameLength);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(email.Trim().Length, MaximumEmailLength);

        return new User
        {
            Id = Guid.CreateVersion7(),
            Name = name.Trim(),
            Email = NormalizeEmail(email),
            PasswordHash = passwordHash,
            CreatedAtUtc = createdAtUtc
        };
    }

    /// <summary>"  Ali@Example.COM " → "ali@example.com", so the same email can't be registered twice.</summary>
    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
