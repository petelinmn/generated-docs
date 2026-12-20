// Example: SynchronizationContext, ConfigureAwait, ConfigureAwaitOptions, sync-over-async deadlock.
// Module: csharp/10a-async-catalog (advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Context"
using System.Collections.Concurrent;

namespace Examples;

#region single-thread-context
// A UI-like context: every continuation posted to it runs on one dedicated thread.
public sealed class SingleThreadContext : SynchronizationContext, IDisposable
{
    private readonly BlockingCollection<(SendOrPostCallback Callback, object? State)> _queue = new();
    private readonly Thread _thread;

    public SingleThreadContext()
    {
        _thread = new Thread(Pump) { IsBackground = true, Name = "single-thread-context" };
        _thread.Start();
    }

    public int ThreadId => _thread.ManagedThreadId;

    public override void Post(SendOrPostCallback d, object? state) => _queue.Add((d, state));

    public Task<T> Run<T>(Func<Task<T>> func)
    {
        var tcs = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        Post(async _ =>
        {
            try { tcs.SetResult(await func()); }
            catch (Exception e) { tcs.SetException(e); }
        }, null);
        return tcs.Task;
    }

    public void Dispose() => _queue.CompleteAdding();

    private void Pump()
    {
        SetSynchronizationContext(this);
        foreach (var (callback, state) in _queue.GetConsumingEnumerable()) callback(state);
    }
}
#endregion

public static class ContextExamples
{
    #region configure-await
    // Where does the code after await run: on the context thread or on the pool?
    public static Task<bool> ContinuesOnContextThread(SingleThreadContext ctx, bool continueOnCapturedContext) =>
        ctx.Run(async () =>
        {
            await Task.Delay(10).ConfigureAwait(continueOnCapturedContext);
            return Environment.CurrentManagedThreadId == ctx.ThreadId;
        });
    #endregion

    #region deadlock
    // .Result blocks the only context thread; the continuation of GetAsync needs that same thread.
    public static async Task<string> SyncOverAsync(SingleThreadContext ctx, bool libraryUsesConfigureAwaitFalse, TimeSpan wait)
    {
        Task<int> call = ctx.Run(() => Task.FromResult(GetAsync(libraryUsesConfigureAwaitFalse).Result));
        try { return (await call.WaitAsync(wait)).ToString(); }
        catch (TimeoutException) { return "deadlock"; }
    }

    private static async Task<int> GetAsync(bool configureAwaitFalse)
    {
        await Task.Delay(10).ConfigureAwait(!configureAwaitFalse);
        return 42;
    }
    #endregion

    #region await-options
    // .NET 8: ConfigureAwaitOptions.
    public static async Task<(bool Faulted, bool ForcedCompletedSync)> AwaitOptions()
    {
        Task failing = Task.FromException(new InvalidOperationException("ignored"));
        await failing.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing); // no exception here

        using var release = new ManualResetEventSlim();
        Task forced = Forced(release);
        bool sync = forced.IsCompleted;
        release.Set();
        await forced;
        return (failing.IsFaulted, sync);

        static async Task Forced(ManualResetEventSlim release)
        {
            await Task.CompletedTask.ConfigureAwait(ConfigureAwaitOptions.ForceYielding); // yields anyway
            release.Wait();
        }
    }
    #endregion
}
