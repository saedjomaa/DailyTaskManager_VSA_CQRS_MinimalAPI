namespace DailyTaskManager.Web.Common.Results;

/// <summary>
/// The kind of failure. It decides which HTTP status code the client receives.
/// </summary>
public enum ErrorType
{
    Failure,       // 400 Bad Request
    Validation,    // 400 Bad Request (with field errors)
    Unauthorized,  // 401 Unauthorized
    Forbidden,     // 403 Forbidden
    NotFound,      // 404 Not Found
    Conflict       // 409 Conflict
}

/// <summary>
/// Describes an expected failure, for example "project not found".
/// Code: a stable, machine-readable id (e.g. "Projects.NotFound").
/// Description: a human-readable message.
/// </summary>
public record Error(string Code, string Description, ErrorType Type)
{
    /// <summary>"No error". Used by successful results.</summary>
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure);

    public static Error Failure(string code, string description) => new(code, description, ErrorType.Failure);
    public static Error Unauthorized(string code, string description) => new(code, description, ErrorType.Unauthorized);
    public static Error Forbidden(string code, string description) => new(code, description, ErrorType.Forbidden);
    public static Error NotFound(string code, string description) => new(code, description, ErrorType.NotFound);
    public static Error Conflict(string code, string description) => new(code, description, ErrorType.Conflict);
}

/// <summary>
/// A validation failure that carries the errors of each field,
/// e.g. { "name": ["Name is required."] }, so the UI can show them next to the inputs.
/// </summary>
public sealed record ValidationError(IReadOnlyDictionary<string, string[]> Errors)
    : Error("Validation.Failed", "One or more validation errors occurred.", ErrorType.Validation);
