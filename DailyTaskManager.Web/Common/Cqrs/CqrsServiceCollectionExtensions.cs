using System.Reflection;
using FluentValidation;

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
    /// Registers EVERY command/query handler and validator found in the assembly, then wraps each handler
    /// with the decorators. So a new slice never needs a manual line in Program.cs.
    /// Endpoints ask DI for the handler they need, e.g. ICommandHandler&lt;CreateProject.Command, Guid&gt;,
    /// and receive it already wrapped: LoggingDecorator → ValidationDecorator → Handler.
    /// </summary>
    public static IServiceCollection AddCqrs(this IServiceCollection services, Assembly assembly)
    {
        // 1. Handlers
        var handlers =
            from type in assembly.GetTypes()
            // Generic type definitions (our decorators) are skipped: they are not handlers.
            where type is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false }
            from implemented in type.GetInterfaces()
            where implemented.IsGenericType && HandlerInterfaces.Contains(implemented.GetGenericTypeDefinition())
            select (Service: implemented, Implementation: type);

        foreach (var (service, implementation) in handlers)
        {
            // Scoped = one instance per HTTP request, the same lifetime as the database context.
            services.AddScoped(service, implementation);
        }

        // 2. Validators: every AbstractValidator<T> in the assembly (FluentValidation's own scanner).
        services.AddValidatorsFromAssembly(assembly, ServiceLifetime.Scoped, includeInternalTypes: true);

        // 3. Decorators: each call wraps around the previous one, so the LAST one registered runs FIRST.
        services.Decorate(typeof(ICommandHandler<>), typeof(ValidationDecorator.CommandHandler<>));
        services.Decorate(typeof(ICommandHandler<,>), typeof(ValidationDecorator.CommandHandler<,>));
        services.Decorate(typeof(IQueryHandler<,>), typeof(ValidationDecorator.QueryHandler<,>));

        services.Decorate(typeof(ICommandHandler<>), typeof(LoggingDecorator.CommandHandler<>));
        services.Decorate(typeof(ICommandHandler<,>), typeof(LoggingDecorator.CommandHandler<,>));
        services.Decorate(typeof(IQueryHandler<,>), typeof(LoggingDecorator.QueryHandler<,>));

        /*
         قاعدة مهمة: الغلاف الذي يُسجَّل أخيراً يعمل أولاً، كأنك تلبس معطفاً فوق قميص. وجعلنا الـ Logging في الخارج لكي:
            يقيس الوقت الكامل، بما فيه وقت التحقق.
            يسجّل الطلبات التي رفضها التحقق أيضاً، فنرى في السجلات كم طلباً رُفض.
         */
        // Result:  LoggingDecorator → ValidationDecorator → Handler
        return services;
    }
}
