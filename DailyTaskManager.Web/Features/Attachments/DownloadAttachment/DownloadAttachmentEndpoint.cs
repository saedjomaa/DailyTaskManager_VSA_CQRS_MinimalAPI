using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Attachments.DownloadAttachment;

/// <summary>Slice: GET /api/attachments/{id}/download — sends the file itself (bytes, not JSON).</summary>
public sealed class DownloadAttachmentEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapGet("attachments/{id:guid}/download", HandleAsync)
            .WithName("DownloadAttachment")
            .WithTags("Attachments")
            .WithSummary("Download a file of one of my tasks")
            .WithDescription("Answers with the file and Content-Disposition: attachment (the browser saves it, " +
                             "with its original name). Needs the bearer token like every /api call.")
            .Produces(StatusCodes.Status200OK, contentType: "application/octet-stream")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<IResult> HandleAsync(
        Guid id,
        IQueryHandler<DownloadAttachmentQuery, DownloadAttachmentResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(new DownloadAttachmentQuery(id), cancellationToken);

        // fileDownloadName → "Content-Disposition: attachment; filename=...": the browser DOWNLOADS the file
        // instead of opening it. Important for safety: an uploaded .html or .svg is never run on our site.
        // enableRangeProcessing: big files can be resumed / downloaded in parts.
        return result.ToHttpResult(file => TypedResults.File(
            file.Content,
            file.ContentType,
            fileDownloadName: file.FileName,
            enableRangeProcessing: true));
    }
}
