namespace Examples;

public static class AsyncErrors
{
    private static async Task Fail(string message, int delay)
    {
        await Task.Delay(delay);
        throw new InvalidOperationException(message);
    }

    #region wait-vs-await
    // Wait() wraps the exception into AggregateException, await rethrows the original.
    public static async Task<(string, string)> WaitVsAwait()
    {
        var viaWait = "";
        try { Fail("boom", 1).Wait(); }
        catch (Exception e) { viaWait = $"{e.GetType().Name}({e.InnerException!.GetType().Name})"; }

        var viaAwait = "";
        try { await Fail("boom", 1); }
        catch (Exception e) { viaAwait = e.GetType().Name; }

        return (viaWait, viaAwait);
    }
    #endregion

    #region when-all
    // await WhenAll throws only the first exception; the task keeps all of them.
    public static async Task<(string, int, string)> WhenAll()
    {
        var all = Task.WhenAll(Fail("first", 1), Fail("second", 30), Task.CompletedTask);
        string thrown;
        try { await all; thrown = "no exception"; }
        catch (Exception e) { thrown = e.Message; }
        return (thrown, all.Exception!.InnerExceptions.Count, all.Status.ToString());
    }
    #endregion

    #region cancellation
    // Cancellation is not a failure: the task ends as Canceled, not Faulted - but only if the
    // exception carries the token the task was started with.
    public static async Task<(string, string, string, string, string)> Cancellation()
    {
        using var cts = new CancellationTokenSource();
        var matching = Task.Run(() => { cts.Cancel(); cts.Token.ThrowIfCancellationRequested(); }, cts.Token);
        using var other = new CancellationTokenSource();
        using var mine = new CancellationTokenSource();
        var foreign = Task.Run((Action)(() => throw new OperationCanceledException(other.Token)), mine.Token);   // another token: a plain failure
        var asyncAny = Task.Run(async () => { await Task.Yield(); throw new OperationCanceledException(other.Token); });   // async: any OCE cancels
        var delay = Task.Delay(1000, cts.Token);
        var failed = Fail("x", 1);

        foreach (var t in new[] { matching, foreign, asyncAny, delay, failed })
        {
            try { await t; } catch (Exception) { }
        }
        return (matching.Status.ToString(), foreign.Status.ToString(), asyncAny.Status.ToString(), delay.Status.ToString(), failed.Status.ToString());
    }
    #endregion

    #region lazy-throw
    // An async method does not throw on the call: the exception lands in the returned task.
    private static async Task<int> AsyncParse(string? text)
    {
        ArgumentNullException.ThrowIfNull(text);
        await Task.Yield();
        return text.Length;
    }

    // Validating eagerly: check arguments in a plain method and delegate to a local async function.
    private static Task<int> EagerParse(string? text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return Core(text);
        static async Task<int> Core(string text) { await Task.Yield(); return text.Length; }
    }

    public static (bool, bool) ThrowOnCall()
    {
        bool Throws(Func<Task<int>> f) { try { f(); return false; } catch (ArgumentNullException) { return true; } }
        return (Throws(() => AsyncParse(null)), Throws(() => EagerParse(null)));
    }
    #endregion

    #region aggregate-handle
    public static (string, string, string) AggregateOps()
    {
        var inner = new AggregateException(new IOException("io"), new AggregateException(new TimeoutException("t"), new InvalidOperationException("op")));
        var flat = string.Join(",", inner.Flatten().InnerExceptions.Select(e => e.GetType().Name));

        // Handle: the predicate returns true for the ones that are handled; the rest are rethrown together.
        string left;
        try { inner.Flatten().Handle(e => e is IOException or TimeoutException); left = "all handled"; }
        catch (AggregateException e) { left = string.Join(",", e.InnerExceptions.Select(x => x.GetType().Name)); }

        return (flat, left, inner.GetBaseException().GetType().Name);
    }
    #endregion

    #region parallel
    // Parallel.For stops scheduling new iterations after a failure and collects what was thrown.
    public static (string, bool) ParallelFor()
    {
        try
        {
            Parallel.For(0, 4, new ParallelOptions { MaxDegreeOfParallelism = 1 }, i =>
            {
                if (i == 1) throw new InvalidOperationException("i=1");
            });
            return ("none", false);
        }
        catch (AggregateException e) { return (string.Join(",", e.InnerExceptions.Select(x => x.Message)), true); }
    }
    #endregion

    #region completion-source
    // A TaskCompletionSource turns a callback-style failure into a faulted task.
    public static async Task<string> FromSource()
    {
        var tcs = new TaskCompletionSource<int>();
        tcs.SetException(new TimeoutException("callback timed out"));
        try { return (await tcs.Task).ToString(); }
        catch (TimeoutException e) { return e.Message + " / " + Task.FromException(new Exception()).Status; }
    }
    #endregion

    #region unobserved
    // A faulted task nobody awaited reports its exception through TaskScheduler.UnobservedTaskException
    // when the task is finalized. Since .NET 4.5 the process is not terminated.
    public static async Task<string> Unobserved()
    {
        string? seen = null;
        void Handler(object? s, UnobservedTaskExceptionEventArgs e) { if (e.Exception.InnerExceptions.Any(x => x.Message == "nobody looked")) seen = "nobody looked"; e.SetObserved(); }
        TaskScheduler.UnobservedTaskException += Handler;
        try
        {
            Forget();
            for (var i = 0; i < 20 && seen is null; i++)
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                await Task.Delay(10);
            }
            return seen ?? "not reported";
        }
        finally { TaskScheduler.UnobservedTaskException -= Handler; }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        static void Forget() => _ = Task.Run(() => throw new InvalidOperationException("nobody looked"));
    }
    #endregion
}
