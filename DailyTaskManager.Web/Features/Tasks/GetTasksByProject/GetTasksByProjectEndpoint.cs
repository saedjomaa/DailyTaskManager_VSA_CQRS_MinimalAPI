using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Paging;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Tasks.GetTasksByProject;

/// <summary>Slice: GET /api/projects/{projectId}/tasks — one page of a project's tasks, with filters.</summary>
public sealed class GetTasksByProjectEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapGet("projects/{projectId:guid}/tasks", HandleAsync)
            .WithName("GetTasksByProject")
            .WithTags("Tasks")
            .WithSummary("List the tasks of one of my projects (filters, sort, paging)")
            .WithDescription("Filters (all optional, combined with AND): status (Todo, InProgress, Done), " +
                             "priority (Low, Medium, High), tagId, dueFrom/dueTo (\"2026-12-31\"), overdue (true/false), " +
                             "search (title + description). sort: dueDate (default), -dueDate, priority, -priority, " +
                             "createdAt, -createdAt, title, -title. page from 1, pageSize 1–50 (default 10).")
            .Produces<PagedResponse<GetTasksByProjectResponse>>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<IResult> HandleAsync(
        [AsParameters] GetTasksByProjectQuery query,
        IQueryHandler<GetTasksByProjectQuery, PagedResponse<GetTasksByProjectResponse>> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(query, cancellationToken);
        return result.ToHttpResult();
    }
}
