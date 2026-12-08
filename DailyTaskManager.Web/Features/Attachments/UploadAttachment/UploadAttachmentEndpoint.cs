using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Domain;
using Microsoft.AspNetCore.Mvc;

namespace DailyTaskManager.Web.Features.Attachments.UploadAttachment;

/// <summary>
/// Slice: POST /api/tasks/{taskId}/attachments — uploads ONE file to one of the caller's tasks.
/// The body is multipart/form-data (what an HTML file input / FormData sends), not JSON: field name "file".
/// </summary>
public sealed class UploadAttachmentEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapPost("tasks/{taskId:guid}/attachments", HandleAsync)
            .WithName("UploadAttachment")
            .WithTags("Attachments")
            .WithSummary("Upload a file to one of my tasks")
            .WithDescription("multipart/form-data with one file in the field \"file\". Maximum 10 MB.")
            // Antiforgery protects COOKIE logins from forged forms on other sites. We log in with a bearer
            // token that a foreign site can't send, so the check isn't needed (and would need extra setup).
            .DisableAntiforgery()
            // Stop a too-big upload early, while it is still arriving (10 MB file + a little for the form
            // around it). Bigger → 413 Payload Too Large, without reading the rest.
            .WithMetadata(new RequestSizeLimitAttribute(Attachment.MaximumSizeBytes + 64 * 1024))
            .Accepts<IFormFile>("multipart/form-data")
            .Produces<UploadAttachmentResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status413PayloadTooLarge);

    // IFormFile: Minimal APIs read it from the multipart form field with the same name ("file").
    private static async Task<IResult> HandleAsync(
        Guid taskId,
        IFormFile file,
        ICommandHandler<UploadAttachmentCommand, UploadAttachmentResponse> handler,
        CancellationToken cancellationToken)
    {
        await using var content = file.OpenReadStream();

        var command = new UploadAttachmentCommand(
            taskId,
            // Some browsers send a full path ("C:\Users\...\photo.png"): keep only the name.
            Path.GetFileName(file.FileName).Trim(),
            string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType,
            file.Length,
            content);

        var result = await handler.Handle(command, cancellationToken);

        // Location: where the file can be downloaded.
        return result.ToHttpResult(attachment =>
            TypedResults.Created($"/api/attachments/{attachment.Id}/download", attachment));
    }
}
