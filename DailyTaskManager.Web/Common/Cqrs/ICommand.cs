using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Common.Cqrs;

/// <summary>
/// A command CHANGES data (create, update, delete) and returns no value.
/// Example: DeleteProject.
/// </summary>
public interface ICommand;

/// <summary>
/// A command that CHANGES data and returns a value.
/// Example: CreateProject returns the new project's id.
/// </summary>
public interface ICommand<TResponse>;

/// <summary>Executes a command that returns no value.</summary>
public interface ICommandHandler<in TCommand>
    where TCommand : ICommand
{
    Task<Result> Handle(TCommand command, CancellationToken cancellationToken);
}

/// <summary>Executes a command that returns a value.</summary>
public interface ICommandHandler<in TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    Task<Result<TResponse>> Handle(TCommand command, CancellationToken cancellationToken);
}
