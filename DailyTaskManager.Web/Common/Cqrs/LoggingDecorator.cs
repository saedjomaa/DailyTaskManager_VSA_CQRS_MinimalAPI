using System.Diagnostics;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Common.Cqrs;

/// <summary>
/// Logs every command/query: its name, how long it took and whether it succeeded.
/// It is the OUTERMOST decorator, so the time measured includes validation:
///     LoggingDecorator → ValidationDecorator → Handler
///
/// Like ValidationDecorator, there is one class per handler interface.
/// </summary>
public static class LoggingDecorator
{
    private const string LoggerCategory = "DailyTaskManager.Web.Cqrs";

    public sealed class CommandHandler<TCommand>(
        ICommandHandler<TCommand> inner,
        ILoggerFactory loggerFactory) : ICommandHandler<TCommand>
        where TCommand : ICommand
    {
        public Task<Result> Handle(TCommand command, CancellationToken cancellationToken) =>
            LogAsync(loggerFactory, RequestName<TCommand>(), () => inner.Handle(command, cancellationToken));
    }

    public sealed class CommandHandler<TCommand, TResponse>(
        ICommandHandler<TCommand, TResponse> inner,
        ILoggerFactory loggerFactory) : ICommandHandler<TCommand, TResponse>
        where TCommand : ICommand<TResponse>
    {
        public Task<Result<TResponse>> Handle(TCommand command, CancellationToken cancellationToken) =>
            LogAsync(loggerFactory, RequestName<TCommand>(), () => inner.Handle(command, cancellationToken));
    }

    public sealed class QueryHandler<TQuery, TResponse>(
        IQueryHandler<TQuery, TResponse> inner,
        ILoggerFactory loggerFactory) : IQueryHandler<TQuery, TResponse>
        where TQuery : IQuery<TResponse>
    {
        public Task<Result<TResponse>> Handle(TQuery query, CancellationToken cancellationToken) =>
            LogAsync(loggerFactory, RequestName<TQuery>(), () => inner.Handle(query, cancellationToken));
    }

    /// <summary>Runs the next step and logs before and after it.</summary>
    private static async Task<TResult> LogAsync<TResult>(ILoggerFactory loggerFactory, string requestName, Func<Task<TResult>> next)
        where TResult : Result
    {
        var logger = loggerFactory.CreateLogger(LoggerCategory);
        logger.LogInformation("Handling {Request}", requestName);

        var start = Stopwatch.GetTimestamp();
        var result = await next();
        var elapsedMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;

        if (result.IsSuccess)
        {
            logger.LogInformation("Handled {Request} in {ElapsedMs:0.0} ms", requestName, elapsedMs);
        }
        else
        {
            // An expected failure (validation, not found, ...) is a warning, not an error.
            logger.LogWarning("{Request} failed in {ElapsedMs:0.0} ms: {ErrorCode} - {ErrorDescription}",
                requestName, elapsedMs, result.Error.Code, result.Error.Description);
        }

        return result;
    }

    // "GetServerTime.Query" instead of "DailyTaskManager.Web.Features.Server.GetServerTime+Query".
    private static string RequestName<TRequest>() =>
        typeof(TRequest).DeclaringType is { } slice ? $"{slice.Name}.{typeof(TRequest).Name}" : typeof(TRequest).Name;
}
