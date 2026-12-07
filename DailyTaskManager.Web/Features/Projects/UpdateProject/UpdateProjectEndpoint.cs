using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Projects.UpdateProject;

/// <summary>Slice: PUT /api/projects/{id} — replaces the name, description and color of one of the caller's projects.</summary>
public sealed class UpdateProjectEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapPut("projects/{id:guid}", HandleAsync)
            .WithName("UpdateProject")
            .WithTags("Projects")
            .WithSummary("Update one of my projects")
            .WithDescription("PUT replaces all three fields: send the description and color again to keep them. " +
                             "An empty color resets it to the default.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<IResult> HandleAsync(
        Guid id,
        UpdateProjectRequest request,
        ICommandHandler<UpdateProjectCommand> handler,
        CancellationToken cancellationToken)
    {
        var command = new UpdateProjectCommand(id, request.Name, request.Description, request.Color);
        var result = await handler.Handle(command, cancellationToken);
        return result.ToHttpResult();   // success → 204 No Content
    }
}
