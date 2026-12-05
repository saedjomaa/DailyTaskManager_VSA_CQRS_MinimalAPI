using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Common.Cqrs;

/// <summary>
/// A query READS data and never changes it. It always returns a value.
/// Example: GetProjects returns a page of projects.
/// </summary>
public interface IQuery<TResponse>;

/// <summary>Executes a query.</summary>
public interface IQueryHandler<in TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    Task<Result<TResponse>> Handle(TQuery query, CancellationToken cancellationToken);
}
