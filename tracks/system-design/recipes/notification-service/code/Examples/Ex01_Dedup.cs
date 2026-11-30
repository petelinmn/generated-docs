// Example: accept a request once - an idempotency key stops duplicate notifications.
//
// Module: system-design/recipes/notification-service (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Dedup"
using System.Collections.Concurrent;
using System.Threading.Channels;

namespace Notify.Examples;

public enum Priority { Transactional, Marketing }

public sealed record Notification(string Key, string User, string Text, Priority Priority = Priority.Transactional);

#region intake
public sealed class Intake
{
    public enum Result { Accepted, Duplicate, Busy }

    private readonly ConcurrentDictionary<string, bool> _seen = new();
    private readonly Channel<Notification> _queue = Channel.CreateBounded<Notification>(1_000);

    public ChannelReader<Notification> Queue => _queue.Reader;

    public Result Submit(Notification notification)
    {
        // TryAdd is atomic: of two concurrent requests with one key only one wins.
        if (!_seen.TryAdd(notification.Key, true)) return Result.Duplicate;
        if (_queue.Writer.TryWrite(notification)) return Result.Accepted;

        _seen.TryRemove(notification.Key, out _);   // not accepted: the caller may retry
        return Result.Busy;
    }
}
#endregion
