namespace DailyTaskManager.Web.Common.Auth;

public static class JwtServiceCollectionExtensions
{
    /// <summary>
    /// Reads the "Jwt" settings and registers TokenService (creates tokens at login).
    /// Checking tokens on protected endpoints comes in phase 16.
    /// </summary>
    public static IServiceCollection AddJwtTokens(this IServiceCollection services)
    {
        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .ValidateDataAnnotations()   // the [Required], [MinLength], [Range] attributes on JwtOptions
            .ValidateOnStart();          // check at startup, not at the first login

        // Singleton: it only reads settings and the clock, it keeps no per-request state.
        services.AddSingleton<TokenService>();

        return services;
    }
}
