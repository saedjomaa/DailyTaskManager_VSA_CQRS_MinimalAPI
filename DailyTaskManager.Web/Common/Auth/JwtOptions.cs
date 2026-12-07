using System.ComponentModel.DataAnnotations;

namespace DailyTaskManager.Web.Common.Auth;

/// <summary>
/// The "Jwt" section of appsettings. Bound and checked at startup (ValidateOnStart), so a missing or
/// too-short key stops the app immediately instead of failing at the first login.
/// </summary>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    /// <summary>Who created the token (this API).</summary>
    [Required]
    public string Issuer { get; init; } = null!;

    /// <summary>Who the token is meant for (our Vue app).</summary>
    [Required]
    public string Audience { get; init; } = null!;

    /// <summary>
    /// The secret used to sign tokens (HMAC-SHA256 needs at least 32 bytes). Anyone who knows it can create
    /// valid tokens, so it is NOT in appsettings.json: Development has its own key in appsettings.Development.json,
    /// production must set it outside the code, e.g. the environment variable "Jwt__SigningKey".
    /// </summary>
    [Required, MinLength(32)]
    public string SigningKey { get; init; } = null!;

    /// <summary>How long a token stays valid. After that the user must log in again.</summary>
    [Range(1, 1440)]
    public int ExpirationMinutes { get; init; } = 60;
}
