using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Tags.GetTags;

/// <summary>Slice: GET /api/tags — all the caller's tags, by name, with how many tasks use each.</summary>
public sealed class GetTagsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapGet("tags", HandleAsync)
            .WithName("GetTags")
            .WithTags("Tags")
            .WithSummary("List my tags")
            .WithDescription("All tags (no paging: it is a short lookup list), sorted by name, with taskCount.")
            .Produces<IReadOnlyList<GetTagsResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized);

    private static async Task<IResult> HandleAsync(
        IQueryHandler<GetTagsQuery, IReadOnlyList<GetTagsResponse>> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(new GetTagsQuery(), cancellationToken);
        return result.ToHttpResult();
    }
}
