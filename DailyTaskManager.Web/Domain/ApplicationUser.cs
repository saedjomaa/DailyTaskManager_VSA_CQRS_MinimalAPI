using Microsoft.AspNetCore.Identity;

namespace DailyTaskManager.Web.Domain;

/// <summary>
/// A person who logs in. Owns projects and tags, and writes comments.
///
/// Inherits from ASP.NET Core Identity's <see cref="IdentityUser{TKey}"/> (key type Guid), which brings
/// UserName, Email, PasswordHash, SecurityStamp, lockout fields and more. Identity's UserManager fills and
/// checks them (hashing, unique email, failed-login lockout), so we don't write that code ourselves.
/// "ApplicationUser" is the usual name for the app's own Identity user class.
/// Trade-off: those inherited properties have public setters; only our own properties stay private.
/// </summary>
public sealed class ApplicationUser : IdentityUser<Guid>
{
    public const int MaximumFullNameLength = 100;
    public const int MaximumEmailLength = 256;   // Identity's own column length for Email/UserName

    // Private: an entity can only be created through Create(). EF Core can still use it when loading users.
    private ApplicationUser() { }

    /// <summary>Our own column: the name shown in the UI, e.g. "Sara Ahmed". (UserName is the login name = the email.)</summary>
    public string FullName { get; private set; } = null!;

    /// <summary>Our own column.</summary>
    public DateTime CreatedAtUtc { get; private set; }

    /// <summary>
    /// Creates a user WITHOUT a password. The password hash is added by UserManager.CreateAsync(user, password),
    /// which also fills the normalized email/user name and the security stamp.
    /// </summary>
    public static ApplicationUser Create(string fullName, string email, DateTime createdAtUtc)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(fullName.Trim().Length, MaximumFullNameLength);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(email.Trim().Length, MaximumEmailLength);

        var normalizedEmail = NormalizeEmail(email);
        return new ApplicationUser
        {
            Id = Guid.CreateVersion7(),
            FullName = fullName.Trim(),
            UserName = normalizedEmail,   // users log in with their email
            Email = normalizedEmail,
            CreatedAtUtc = createdAtUtc
        };
    }

    /// <summary>"  Ali@Example.COM " → "ali@example.com". (Identity also keeps an UPPERCASE copy for lookups.)</summary>
    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
