// Example: starting work — Task.Run, StartNew with an async lambda, LongRunning, Task.Yield.
// Module: csharp/10a-async-catalog (basics, advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Starting"
namespace Examples;

public static class Starting
{
    #region task-run
    // CPU-bound work off the caller's thread; Task.Run unwraps async lambdas.
    public static Task<long> SumAsync(int n) => Task.Run(() =>
    {
        long sum = 0;
        for (int i = 1; i <= n; i++) sum += i;
        return sum;
    });
    #endregion

    #region startnew
    public static async Task<(bool InnerPendingWhenOuterDone, int Result)> StartNewWithAsyncLambda()
    {
        var gate = new TaskCompletionSource();
        Task<Task<int>> outer = Task.Factory.StartNew(async () => { await gate.Task; return 42; });
        Task<int> inner = await outer;   // outer finishes at the lambda's first await
        bool pending = !inner.IsCompleted;
        gate.SetResult();
        return (pending, await inner);   // fix: Task.Run(...) or outer.Unwrap()
    }
    #endregion

    #region long-running
    // LongRunning asks for a dedicated thread instead of a pool thread.
    public static Task<bool> RunsOnPoolThread(TaskCreationOptions options) =>
        Task.Factory.StartNew(() => Thread.CurrentThread.IsThreadPoolThread,
            CancellationToken.None, options, TaskScheduler.Default);
    #endregion

    #region yield
    // Awaiting a completed task does not yield; Task.Yield always does.
    public static async Task<(bool PlainCompletedSync, bool YieldCompletedSync)> CompletedSynchronously()
    {
        Task plain = Plain();
        using var release = new ManualResetEventSlim();
        Task yielded = WithYield(release);
        var result = (plain.IsCompleted, yielded.IsCompleted);
        release.Set();
        await yielded;
        return result;

        static async Task Plain() => await Task.CompletedTask;   // continues synchronously

        static async Task WithYield(ManualResetEventSlim release)
        {
            await Task.Yield();          // the caller gets control back here
            release.Wait();
        }
    }
    #endregion
}
