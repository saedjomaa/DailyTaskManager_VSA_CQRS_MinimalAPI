using System.Net.ServerSentEvents;
using DailyTaskManager.Web.Common.Cqrs;

namespace DailyTaskManager.Web.Features.Notifications.StreamNotifications;

/// <summary>
/// The request of GET /api/notifications/stream: no input. The answer is not one value but an endless
/// sequence of events (IAsyncEnumerable): each item is sent to the client the moment it is produced.
/// </summary>
public sealed record StreamNotificationsQuery : IQuery<IAsyncEnumerable<SseItem<object>>>;
