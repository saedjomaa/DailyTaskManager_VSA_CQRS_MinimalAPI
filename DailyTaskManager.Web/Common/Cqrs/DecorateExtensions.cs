namespace DailyTaskManager.Web.Common.Cqrs;

public static class DecorateExtensions
{
    /// <summary>
    /// Wraps every registered service of an open generic interface with a decorator.
    /// Our own small replacement for Scrutor's Decorate().
    ///
    /// Example: Decorate(typeof(IQueryHandler&lt;,&gt;), typeof(ValidationDecorator.QueryHandler&lt;,&gt;))
    /// turns  IQueryHandler&lt;GetServerTime.Query, Response&gt; → GetServerTime.Handler
    /// into   IQueryHandler&lt;GetServerTime.Query, Response&gt; → ValidationDecorator → GetServerTime.Handler
    ///
    /// Call it again with another decorator and that one wraps around the previous one.
    /// </summary>
    public static IServiceCollection Decorate(this IServiceCollection services, Type openService, Type openDecorator)
    {
        for (var i = 0; i < services.Count; i++)
        {
            var original = services[i];
            var serviceType = original.ServiceType;

            if (original.IsKeyedService || !serviceType.IsGenericType || serviceType.GetGenericTypeDefinition() != openService)
            {
                continue;
            }

            // e.g. ValidationDecorator.QueryHandler<,>  →  ValidationDecorator.QueryHandler<GetServerTime.Query, Response>
            var decoratorType = openDecorator.MakeGenericType(serviceType.GetGenericArguments());

            // Replace the registration: build the original ("inner") first, then the decorator around it.
            services[i] = ServiceDescriptor.Describe(
                serviceType,
                provider => ActivatorUtilities.CreateInstance(provider, decoratorType, CreateInner(provider, original)),
                original.Lifetime);
        }

        return services;
    }

    // Builds the original service, whichever way it was registered (type, factory or instance).
    private static object CreateInner(IServiceProvider provider, ServiceDescriptor original) =>
        original.ImplementationInstance
        ?? original.ImplementationFactory?.Invoke(provider)
        ?? ActivatorUtilities.CreateInstance(provider, original.ImplementationType!);
}
