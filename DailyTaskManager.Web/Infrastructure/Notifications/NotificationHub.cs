using System.Collections.Concurrent;
using System.Threading.Channels;

namespace DailyTaskManager.Web.Infrastructure.Notifications;

/// <summary>
/// Delivers live notifications to the users who are connected right now. Singleton, in memory.
///
///   handler ── Publish(userId, n) ──► every open connection of THAT user ──► its Channel ──► SSE response
///
/// Every open stream (a browser tab, a phone) gets its own Channel: a thread-safe queue that one side writes
/// to (Publish) and the other side reads from (the stream endpoint), waiting without blocking a thread.
///
/// Limits (fine for this project, see ARCHITECTURE.md): one server only (two servers would need Redis pub/sub),
/// and nothing is stored — a user who is not connected misses the message.
/// </summary>
public sealed class NotificationHub(ILogger<NotificationHub> logger)
{
    /// <summary>
    /// A slow client must not fill the server's memory: each queue holds at most 100 messages,
    /// then the oldest is dropped. A client that far behind should reload anyway.
    /// </summary>
    private const int QueueCapacity = 100;

    // userId → (connectionId → that connection's channel). Concurrent: many requests use it at the same time.
    private readonly ConcurrentDictionary<Guid, ConcurrentDictionary<Guid, Channel<Notification>>> _connections = new();

    /// <summary>Sends the notification to every open connection of the user. Never waits, never throws.</summary>
    public void Publish(Guid userId, Notification notification)
    {
        if (!_connections.TryGetValue(userId, out var userConnections))
        {
            return;   // the user has no open stream: nobody to tell
        }

        foreach (var channel in userConnections.Values)
        {
            channel.Writer.TryWrite(notification);
        }

        logger.LogDebug("Notification {Type} sent to {ConnectionCount} connection(s) of user {UserId}",
            notification.Type, userConnections.Count, userId);
    }

    /// <summary>
    /// Opens a queue for one new connection. Dispose the subscription when the connection ends,
    /// otherwise the hub would keep writing into a queue nobody reads.
    /// </summary>
    public Subscription Subscribe(Guid userId)
    {
        var channel = Channel.CreateBounded<Notification>(new BoundedChannelOptions(QueueCapacity)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true   // only the one SSE response reads it
        });

        var connectionId = Guid.NewGuid();
        _connections.GetOrAdd(userId, _ => new ConcurrentDictionary<Guid, Channel<Notification>>())[connectionId] = channel;

        logger.LogInformation("Notification stream opened for user {UserId}", userId);
        return new Subscription(this, userId, connectionId, channel.Reader);
    }

    private void Unsubscribe(Guid userId, Guid connectionId)
    {
        if (_connections.TryGetValue(userId, out var userConnections) &&
            userConnections.TryRemove(connectionId, out var channel))
        {
            channel.Writer.TryComplete();

            // Remove the user's (now empty) entry so the dictionary doesn't grow forever.
            if (userConnections.IsEmpty)
            {
                _connections.TryRemove(new KeyValuePair<Guid, ConcurrentDictionary<Guid, Channel<Notification>>>(
                    userId, userConnections));
            }
        }

        logger.LogInformation("Notification stream closed for user {UserId}", userId);
    }

    /// <summary>One open connection: read its notifications from Reader; dispose it to close.</summary>
    public sealed class Subscription(NotificationHub hub, Guid userId, Guid connectionId, ChannelReader<Notification> reader)
        : IDisposable
    {
        public ChannelReader<Notification> Reader { get; } = reader;

        public void Dispose() => hub.Unsubscribe(userId, connectionId);
    }
}
