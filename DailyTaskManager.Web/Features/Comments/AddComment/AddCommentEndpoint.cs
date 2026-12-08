using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Comments.AddComment;

/// <summary>Slice: POST /api/tasks/{taskId}/comments — adds a comment to one of the caller's tasks.</summary>
public sealed class AddCommentEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapPost("tasks/{taskId:guid}/comments", HandleAsync)
            .WithName("AddComment")
            .WithTags("Comments")
            .WithSummary("Add a comment to one of my tasks")
            .WithDescription("Body: { \"text\": \"...\" } (1–2000 characters). The author is the logged-in user.")
            .Produces<AddCommentResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<IResult> HandleAsync(
        Guid taskId,
        AddCommentRequest request,
        ICommandHandler<AddCommentCommand, AddCommentResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(new AddCommentCommand(taskId, request.Text), cancellationToken);

        // Location: the list the comment now belongs to (there is no "GET one comment").
        return result.ToHttpResult(comment =>
            TypedResults.Created($"/api/tasks/{comment.TaskId}/comments", comment));
    }
}
