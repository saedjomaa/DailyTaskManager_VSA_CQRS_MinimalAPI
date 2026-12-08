using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Tags.DeleteTag;

/// <summary>Slice: DELETE /api/tags/{id} — deletes one of the caller's tags and removes it from all their tasks.</summary>
public sealed class DeleteTagEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapDelete("tags/{id:guid}", HandleAsync)
            .WithName("DeleteTag")
            .WithTags("Tags")
            .WithSummary("Delete one of my tags")
            .WithDescription("The tag is removed from every task that had it; the tasks themselves stay.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<IResult> HandleAsync(
        Guid id,
        ICommandHandler<DeleteTagCommand> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(new DeleteTagCommand(id), cancellationToken);
        return result.ToHttpResult();   // success → 204 No Content
    }
}
