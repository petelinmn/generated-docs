// Example: System.Threading.RateLimiting - a concurrency limiter with a bounded queue.
// Module: csharp/18a-synchronization-primitives (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Limiter"
using System.Threading.RateLimiting;

namespace Examples;

#region limiter
public static class Limiters
{
    public static ConcurrencyLimiter Create(int permits, int queue) => new(new ConcurrencyLimiterOptions
    {
        PermitLimit = permits,
        QueueLimit = queue,
        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
    });

    // Unlike a semaphore, the limiter refuses when the queue is full instead of growing it.
    public static async Task<bool> TryRunAsync(RateLimiter limiter, Func<Task> action, CancellationToken token = default)
    {
        using var lease = await limiter.AcquireAsync(1, token);
        if (!lease.IsAcquired) return false;
        await action();
        return true;
    }
}
#endregion
