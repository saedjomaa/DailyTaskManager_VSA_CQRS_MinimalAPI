using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Projects.DeleteProject;

/// <summary>
/// Slice: DELETE /api/projects/{id} — deletes one of the caller's projects FOR GOOD, with all its tasks.
/// To hide a project but keep it, use ArchiveProject instead.
/// </summary>
public sealed class DeleteProjectEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapDelete("projects/{id:guid}", HandleAsync)
            .WithName("DeleteProject")
            .WithTags("Projects")
            .WithSummary("Delete one of my projects")
            .WithDescription("Deletes the project and all its tasks. Cannot be undone.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<IResult> HandleAsync(
        Guid id,
        ICommandHandler<DeleteProjectCommand> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(new DeleteProjectCommand(id), cancellationToken);
        return result.ToHttpResult();   // success → 204 No Content
    }
}
