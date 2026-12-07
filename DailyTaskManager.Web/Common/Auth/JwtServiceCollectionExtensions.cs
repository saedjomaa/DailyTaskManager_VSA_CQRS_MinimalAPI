using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace DailyTaskManager.Web.Common.Auth;

public static class JwtServiceCollectionExtensions
{
    /// <summary>
    /// Everything about JWTs:
    ///   - creating them at login (TokenService),
    ///   - checking them on every request (JWT bearer authentication),
    ///   - knowing who is calling (ICurrentUser).
    /// </summary>
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
    {
        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .ValidateDataAnnotations()   // the [Required], [MinLength], [Range] attributes on JwtOptions
            .ValidateOnStart();          // check at startup, not at the first login

        // Singleton: it only reads settings and the clock, it keeps no per-request state.
        services.AddSingleton<TokenService>();

        // Authentication = "WHO are you?". The JWT bearer handler reads "Authorization: Bearer {token}",
        // checks the token and turns its claims into HttpContext.User.
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        // The bearer options need JwtOptions, so they are configured here, from the validated settings.
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearer, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;

                // Keep the claim names from the token ("sub", "email", "name"). Without this, .NET renames
                // them to long URLs such as "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier".
                bearer.MapInboundClaims = false;

                // The SAME values TokenService used to create the token. Any difference → 401.
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),   // small tolerance for clocks that differ a little
                    NameClaimType = JwtRegisteredClaimNames.Name   // User.Identity.Name = the "name" claim
                };
            });

        // Authorization = "are you ALLOWED?". Here: being logged in is enough (RequireAuthorization()).
        services.AddAuthorization();

        // Who is calling the current request, for handlers.
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();

        return services;
    }
}
