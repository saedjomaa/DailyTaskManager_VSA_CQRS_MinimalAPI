using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Projects.GetProjectById;

/// <summary>Slice: GET /api/projects/{id} — one of the caller's projects.</summary>
public sealed class GetProjectByIdEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapGet("projects/{id:guid}", HandleAsync)
            .WithName("GetProjectById")
            .WithTags("Projects")
            .WithSummary("Get one of my projects")
            .WithDescription("Includes the number of tasks and of done tasks. Another user's project → 404.")
            .Produces<GetProjectByIdResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<IResult> HandleAsync(
        Guid id,
        IQueryHandler<GetProjectByIdQuery, GetProjectByIdResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(new GetProjectByIdQuery(id), cancellationToken);
        return result.ToHttpResult();
    }
}
