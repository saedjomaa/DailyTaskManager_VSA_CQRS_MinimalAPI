using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Paging;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Attachments.GetAttachments;

/// <summary>Slice: GET /api/tasks/{taskId}/attachments — one page of a task's files, newest first.</summary>
public sealed class GetAttachmentsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapGet("tasks/{taskId:guid}/attachments", HandleAsync)
            .WithName("GetAttachments")
            .WithTags("Attachments")
            .WithSummary("List the files of one of my tasks")
            .WithDescription("Newest first. Each item has a downloadUrl. page from 1, pageSize 1–50 (default 10).")
            .Produces<PagedResponse<GetAttachmentsResponse>>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<IResult> HandleAsync(
        [AsParameters] GetAttachmentsQuery query,
        IQueryHandler<GetAttachmentsQuery, PagedResponse<GetAttachmentsResponse>> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(query, cancellationToken);
        return result.ToHttpResult();
    }
}
