using DailyTaskManager.Web.Common.Cqrs;

namespace DailyTaskManager.Web.Features.Auth.Register;

/// <summary>The request of POST /api/auth/register: the JSON body.</summary>
public sealed record RegisterCommand(string FullName, string Email, string Password) : ICommand<RegisterResponse>;
