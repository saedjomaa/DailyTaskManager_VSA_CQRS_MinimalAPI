using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Tasks.DeleteTask;

/// <summary>Slice: DELETE /api/tasks/{id} — deletes one of the caller's tasks for good, with its comments and attachments.</summary>
public sealed class DeleteTaskEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapDelete("tasks/{id:guid}", HandleAsync)
            .WithName("DeleteTask")
            .WithTags("Tasks")
            .WithSummary("Delete one of my tasks")
            .WithDescription("Deletes the task with its comments and attachments. Cannot be undone.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<IResult> HandleAsync(
        Guid id,
        ICommandHandler<DeleteTaskCommand> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(new DeleteTaskCommand(id), cancellationToken);
        return result.ToHttpResult();   // success → 204 No Content
    }
}
