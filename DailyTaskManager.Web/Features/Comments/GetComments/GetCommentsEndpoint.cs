using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Paging;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Comments.GetComments;

/// <summary>Slice: GET /api/tasks/{taskId}/comments — one page of a task's comments, oldest first.</summary>
public sealed class GetCommentsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapGet("tasks/{taskId:guid}/comments", HandleAsync)
            .WithName("GetComments")
            .WithTags("Comments")
            .WithSummary("List the comments of one of my tasks")
            .WithDescription("Oldest first, with the author's name and canDelete. page from 1, pageSize 1–50 (default 10).")
            .Produces<PagedResponse<GetCommentsResponse>>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<IResult> HandleAsync(
        [AsParameters] GetCommentsQuery query,
        IQueryHandler<GetCommentsQuery, PagedResponse<GetCommentsResponse>> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(query, cancellationToken);
        return result.ToHttpResult();
    }
}
