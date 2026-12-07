using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Paging;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Projects.GetProjects;

/// <summary>Slice: GET /api/projects — one page of the caller's projects, with search, sort and paging done in SQL.</summary>
public sealed class GetProjectsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapGet("projects", HandleAsync)
            .WithName("GetProjects")
            .WithTags("Projects")
            .WithSummary("List my projects (search, sort, paging)")
            .WithDescription("sort: name, -name, createdAt, -createdAt (default -createdAt). " +
                             "page starts at 1; pageSize 1–50 (default 10). Archived projects only with includeArchived=true.")
            .Produces<PagedResponse<GetProjectsResponse>>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized);

    // [AsParameters]: the properties of the query are read from the query string one by one
    // (?search=...&page=2), instead of the whole query being read from a JSON body.
    private static async Task<IResult> HandleAsync(
        [AsParameters] GetProjectsQuery query,
        IQueryHandler<GetProjectsQuery, PagedResponse<GetProjectsResponse>> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(query, cancellationToken);
        return result.ToHttpResult();
    }
}
