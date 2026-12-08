using System.Net.ServerSentEvents;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Results;

namespace DailyTaskManager.Web.Features.Notifications.StreamNotifications;

/// <summary>
/// Slice: GET /api/notifications/stream — Server-Sent Events. The response never ends by itself: it stays open
/// and sends "event: ...\ndata: {...}\n\n" blocks while the client is connected.
/// Authentication is the normal "Authorization: Bearer" header (the user's choice): the Vue client reads the
/// stream with fetch(), because the browser's EventSource can't send headers.
/// </summary>
public sealed class StreamNotificationsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapGet("notifications/stream", HandleAsync)
            .WithName("StreamNotifications")
            .WithTags("Notifications")
            .WithSummary("Live notifications (Server-Sent Events)")
            .WithDescription("text/event-stream. Events: connected (once), heartbeat (every 25 s when quiet), " +
                             "task-created, task-status-changed, comment-added. Only the caller's own changes, " +
                             "also those made from another tab or device. Scalar can't show a stream: use curl -N.")
            .Produces(StatusCodes.Status200OK, contentType: "text/event-stream")
            .ProducesProblem(StatusCodes.Status401Unauthorized);

    private static async Task<IResult> HandleAsync(
        IQueryHandler<StreamNotificationsQuery, IAsyncEnumerable<SseItem<object>>> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(new StreamNotificationsQuery(), cancellationToken);

        // TypedResults.ServerSentEvents (.NET 10+): sets "Content-Type: text/event-stream", turns every item
        // into an SSE block (data as JSON) and flushes it at once, so the client sees it immediately.
        return result.ToHttpResult(stream => TypedResults.ServerSentEvents(stream));
    }
}
