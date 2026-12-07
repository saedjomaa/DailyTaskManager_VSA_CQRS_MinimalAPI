using System.Reflection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DailyTaskManager.Web.Common.Endpoints;

public static class EndpointExtensions
{
    /// <summary>Step 1 (services): find every IEndpoint class in the assembly and register it.</summary>
    public static IServiceCollection AddEndpoints(this IServiceCollection services, Assembly assembly)
    {
        var endpoints = assembly.DefinedTypes
            .Where(type => type is { IsAbstract: false, IsInterface: false } && type.IsAssignableTo(typeof(IEndpoint)))
            .Select(type => ServiceDescriptor.Transient(typeof(IEndpoint), type));

        // TryAddEnumerable: registers each endpoint once, even if this is called twice.
        services.TryAddEnumerable(endpoints);
        return services;
    }

    /// <summary>
    /// Step 2 (app): ask every registered IEndpoint to map its routes.
    /// All routes are mapped under the "/api" prefix, so a slice writes "projects", not "/api/projects".
    ///
    /// Secure by default: every /api endpoint requires a logged-in user. A public endpoint (login, register)
    /// must say so itself with .AllowAnonymous(), so forgetting something never leaves data open.
    /// </summary>
    public static WebApplication MapEndpoints(this WebApplication app)
    {
        var api = app.MapGroup("/api").RequireAuthorization();

        foreach (var endpoint in app.Services.GetRequiredService<IEnumerable<IEndpoint>>())
        {
            endpoint.MapEndpoint(api);
        }

        return app;
    }
}
