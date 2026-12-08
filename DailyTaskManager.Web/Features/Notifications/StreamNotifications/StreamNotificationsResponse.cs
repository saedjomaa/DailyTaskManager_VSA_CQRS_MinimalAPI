namespace DailyTaskManager.Web.Features.Notifications.StreamNotifications;

// The "data:" of the two events this slice sends itself. The real notifications ("task-created",
// "task-status-changed", "comment-added") use the Notification record from Infrastructure/Notifications.

/// <summary>event: connected — sent once, right away: the client knows the stream is open.</summary>
public sealed record StreamConnectedEvent(DateTime ConnectedAtUtc, int HeartbeatSeconds);

/// <summary>
/// event: heartbeat — sent when nothing else happened for a while. A client that receives nothing at all
/// for much longer knows the connection is dead (e.g. Wi-Fi lost) and reconnects.
/// </summary>
public sealed record StreamHeartbeatEvent(DateTime SentAtUtc);
