using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Projects.RestoreProject;

/// <summary>Slice: POST /api/projects/{id}/restore — the opposite of ArchiveProject.</summary>
public sealed class RestoreProjectEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapPost("projects/{id:guid}/restore", HandleAsync)
            .WithName("RestoreProject")
            .WithTags("Projects")
            .WithSummary("Restore one of my archived projects")
            .WithDescription("Shows the project in the list again. Restoring a project that isn't archived is fine.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<IResult> HandleAsync(
        Guid id,
        ICommandHandler<RestoreProjectCommand> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(new RestoreProjectCommand(id), cancellationToken);
        return result.ToHttpResult();   // success → 204 No Content
    }
}
