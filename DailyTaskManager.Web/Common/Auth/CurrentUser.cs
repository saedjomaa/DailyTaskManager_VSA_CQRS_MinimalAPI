using Microsoft.IdentityModel.JsonWebTokens;

namespace DailyTaskManager.Web.Common.Auth;

/// <summary>
/// The logged-in user of the current request. Handlers inject this instead of reading HttpContext,
/// so they stay simple (and tests can pass a fake user).
/// </summary>
public interface ICurrentUser
{
    bool IsAuthenticated { get; }

    /// <summary>The user id from the token's "sub" claim. Only use it in endpoints that require a login.</summary>
    Guid Id { get; }
}

internal sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public bool IsAuthenticated => httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated == true;

    public Guid Id
    {
        get
        {
            var sub = httpContextAccessor.HttpContext?.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            // Reaching this without a valid "sub" is a programming error (an endpoint that forgot to require
            // a login), not a user error, so it throws → 500 and a log entry.
            return Guid.TryParse(sub, out var id)
                ? id
                : throw new InvalidOperationException("There is no logged-in user in this request.");
        }
    }
}
