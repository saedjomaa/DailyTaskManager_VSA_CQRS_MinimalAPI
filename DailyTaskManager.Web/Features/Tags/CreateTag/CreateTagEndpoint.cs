using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Tags.CreateTag;

/// <summary>Slice: POST /api/tags — creates a tag for the logged-in user.</summary>
public sealed class CreateTagEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapPost("tags", HandleAsync)
            .WithName("CreateTag")
            .WithTags("Tags")
            .WithSummary("Create a tag")
            .WithDescription("Name unique per user (case ignored) → 409 if taken. Color optional (default #64748b). " +
                             "Use the returned id in tagIds of CreateTask / UpdateTask.")
            .Produces<CreateTagResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<IResult> HandleAsync(
        CreateTagCommand command,
        ICommandHandler<CreateTagCommand, CreateTagResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(command, cancellationToken);

        // No Location header: there is no "GET one tag"; GET /api/tags lists them all.
        return result.ToHttpResult(tag => TypedResults.Created((string?)null, tag));
    }
}
