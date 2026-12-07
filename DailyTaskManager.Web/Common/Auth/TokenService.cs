using System.Security.Claims;
using System.Text;
using DailyTaskManager.Web.Domain;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace DailyTaskManager.Web.Common.Auth;

/// <summary>An access token and the moment it stops working.</summary>
public sealed record AccessToken(string Token, DateTimeOffset ExpiresAtUtc);

/// <summary>
/// Creates JWTs. A JWT has three parts, "header.payload.signature":
///   - payload: the claims ("who is this": user id, email, name) + issuer, audience, expiry. Readable by anyone
///     (it is only Base64), so never put secrets in it.
///   - signature: made with SigningKey. The API checks it on every request (phase 16): if anyone changes one
///     character of the payload, the signature no longer matches and the token is refused.
/// </summary>
public sealed class TokenService(IOptions<JwtOptions> options, TimeProvider timeProvider)
{
    private readonly JwtOptions _options = options.Value;

    /// <summary>Name of the claim that holds a role. One claim per role: a user with 2 roles has 2 "role" claims.</summary>
    public const string RoleClaimType = "role";

    public AccessToken CreateToken(ApplicationUser user, IEnumerable<string> roles)
    {
        var now = timeProvider.GetUtcNow();
        var expiresAt = now.AddMinutes(_options.ExpirationMinutes);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),          // the user id: the key claim
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Name, user.FullName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())    // unique id of this token
        };

        // Roles become claims too ("role": "Admin"). The signature protects them: a user can READ their token,
        // but can't add "Admin" to it without breaking the signature.
        claims.AddRange(roles.Select(role => new Claim(RoleClaimType, role)));

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = expiresAt.UtcDateTime,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
            Subject = new ClaimsIdentity(claims)
        };

        return new AccessToken(new JsonWebTokenHandler().CreateToken(descriptor), expiresAt);
    }
}
