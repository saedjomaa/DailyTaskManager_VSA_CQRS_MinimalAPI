using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Comments.DeleteComment;

/// <summary>Slice: DELETE /api/comments/{id} — deletes a comment the caller wrote.</summary>
public sealed class DeleteCommentEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapDelete("comments/{id:guid}", HandleAsync)
            .WithName("DeleteComment")
            .WithTags("Comments")
            .WithSummary("Delete one of my comments")
            .WithDescription("Only the author can delete a comment. Cannot be undone.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<IResult> HandleAsync(
        Guid id,
        ICommandHandler<DeleteCommentCommand> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(new DeleteCommentCommand(id), cancellationToken);
        return result.ToHttpResult();   // success → 204 No Content
    }
}
