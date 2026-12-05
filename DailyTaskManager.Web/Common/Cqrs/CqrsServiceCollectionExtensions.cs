using System.Reflection;

namespace DailyTaskManager.Web.Common.Cqrs;

public static class CqrsServiceCollectionExtensions
{
    // The three "open" handler interfaces we look for.
    private static readonly Type[] HandlerInterfaces =
    [
        typeof(ICommandHandler<>),
        typeof(ICommandHandler<,>),
        typeof(IQueryHandler<,>)
    ];

    /// <summary>
    /// Registers EVERY command/query handler found in the assembly.
    /// So a new slice never needs a manual line in Program.cs: write the handler, and it is picked up.
    /// Endpoints then ask DI for the handler they need, e.g. ICommandHandler&lt;CreateProject.Command, Guid&gt;.
    /// </summary>
    public static IServiceCollection AddCqrs(this IServiceCollection services, Assembly assembly)
    {
        var handlers =
            from type in assembly.GetTypes()
            where type is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false }
            from implemented in type.GetInterfaces()
            where implemented.IsGenericType && HandlerInterfaces.Contains(implemented.GetGenericTypeDefinition())
            select (Service: implemented, Implementation: type);

        foreach (var (service, implementation) in handlers)
        {
            // Scoped = one instance per HTTP request, the same lifetime as the database context.
            services.AddScoped(service, implementation);
        }

        return services;
    }
}
