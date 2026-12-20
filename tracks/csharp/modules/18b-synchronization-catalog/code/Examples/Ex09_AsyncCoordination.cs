// Example: coordination in async code — TaskCompletionSource, Channel, CancellationToken.
// Module: csharp/18b-synchronization-catalog (advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~AsyncCoordination"
using System.Threading.Channels;

namespace Examples;

public static class AsyncCoordination
{
    #region tcs
    // TaskCompletionSource turns a callback or an event into a Task.
    // RunContinuationsAsynchronously keeps the awaiting code off the thread that calls SetResult.
    public static bool ContinuationRunsOnSetter(TaskCreationOptions options)
    {
        var tcs = new TaskCompletionSource(options);
        var continuationThread = 0;
        var continuation = tcs.Task.ContinueWith(
            _ => continuationThread = Environment.CurrentManagedThreadId,
            TaskContinuationOptions.ExecuteSynchronously);
        var setter = new Thread(() => tcs.SetResult());
        setter.Start();
        setter.Join();
        continuation.Wait();
        return continuationThread == setter.ManagedThreadId;
    }
    #endregion

    #region channel
    // A bounded channel: the producer waits (asynchronously) when the buffer is full.
    public static async Task<int> SumThroughChannel(int count, int capacity)
    {
        var channel = Channel.CreateBounded<int>(new BoundedChannelOptions(capacity)
        {
            SingleReader = true,
            FullMode = BoundedChannelFullMode.Wait,
        });

        var producer = Task.Run(async () =>
        {
            for (var i = 1; i <= count; i++) await channel.Writer.WriteAsync(i);
            channel.Writer.Complete();
        });

        var sum = 0;
        await foreach (var item in channel.Reader.ReadAllAsync()) sum += item;
        await producer;
        return sum;
    }
    #endregion

    #region cancellation
    // CancellationToken is a one-way broadcast signal: many listeners, one Cancel.
    public static async Task<int> StopWorkers(int workers)
    {
        using var cts = new CancellationTokenSource();
        var stopped = 0;
        var tasks = Enumerable.Range(0, workers).Select(_ => Task.Run(async () =>
        {
            try { await Task.Delay(Timeout.Infinite, cts.Token); }
            catch (OperationCanceledException) { Interlocked.Increment(ref stopped); }
        })).ToArray();
        await cts.CancelAsync();
        await Task.WhenAll(tasks);
        return stopped;
    }
    #endregion
}
