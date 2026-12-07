using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Tasks.UpdateTask;

/// <summary>
/// Slice: PUT /api/tasks/{id} — replaces title, description, priority, due date and tags of one of the caller's tasks.
/// Not nested under the project: a task id is unique on its own, so /api/tasks/{id} is enough.
/// </summary>
public sealed class UpdateTaskEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapPut("tasks/{id:guid}", HandleAsync)
            .WithName("UpdateTask")
            .WithTags("Tasks")
            .WithSummary("Update one of my tasks")
            .WithDescription("PUT replaces all fields: a missing description, dueDate or tagIds means none. " +
                             "priority is required. The status changes with PATCH /api/tasks/{id}/status.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<IResult> HandleAsync(
        Guid id,
        UpdateTaskRequest request,
        ICommandHandler<UpdateTaskCommand> handler,
        CancellationToken cancellationToken)
    {
        var command = new UpdateTaskCommand(
            id, request.Title, request.Description, request.Priority, request.DueDate, request.TagIds);

        var result = await handler.Handle(command, cancellationToken);
        return result.ToHttpResult();   // success → 204 No Content
    }
}
