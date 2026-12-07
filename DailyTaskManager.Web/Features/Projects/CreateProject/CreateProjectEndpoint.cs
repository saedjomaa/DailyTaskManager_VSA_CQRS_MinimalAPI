using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Projects.CreateProject;

/// <summary>Slice: POST /api/projects — creates a project owned by the logged-in user.</summary>
public sealed class CreateProjectEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapPost("projects", HandleAsync)
            .WithName("CreateProject")
            .WithTags("Projects")
            .WithSummary("Create a project")
            .WithDescription("The project belongs to the logged-in user. Color is optional (default #3b82f6).")
            .Produces<CreateProjectResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized);

    private static async Task<IResult> HandleAsync(
        CreateProjectCommand command,
        ICommandHandler<CreateProjectCommand, CreateProjectResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(command, cancellationToken);

        // 201 Created + Location header: where the new project can be read (GetProjectById).
        return result.ToHttpResult(project => TypedResults.Created($"/api/projects/{project.Id}", project));
    }
}
