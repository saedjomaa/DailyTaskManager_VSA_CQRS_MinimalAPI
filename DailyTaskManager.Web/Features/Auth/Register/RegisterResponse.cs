namespace DailyTaskManager.Web.Features.Auth.Register;

/// <summary>The new account. Never send the password hash back.</summary>
public sealed record RegisterResponse(Guid Id, string FullName, string Email);
