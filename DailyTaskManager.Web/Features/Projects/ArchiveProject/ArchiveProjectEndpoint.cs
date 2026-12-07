using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Projects.ArchiveProject;

/// <summary>
/// Slice: POST /api/projects/{id}/archive — hides a finished project from the list without deleting anything.
/// POST, not PUT/PATCH: "archive" is an action on the project, not new field values.
/// </summary>
public sealed class ArchiveProjectEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapPost("projects/{id:guid}/archive", HandleAsync)
            .WithName("ArchiveProject")
            .WithTags("Projects")
            .WithSummary("Archive one of my projects")
            .WithDescription("Hides the project from the list (its tasks are kept). Archiving twice is fine.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<IResult> HandleAsync(
        Guid id,
        ICommandHandler<ArchiveProjectCommand> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(new ArchiveProjectCommand(id), cancellationToken);
        return result.ToHttpResult();   // success → 204 No Content
    }
}
