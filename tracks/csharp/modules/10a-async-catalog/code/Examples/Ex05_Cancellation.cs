// Example: cancellation — timeout vs caller cancellation, linked tokens, Register, exception types.
// Module: csharp/10a-async-catalog (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Cancellation"
namespace Examples;

public static class Cancellation
{
    #region linked-timeout
    // Caller token + own timeout; tell the two apart afterwards.
    public static async Task<string> Fetch(Func<CancellationToken, Task<string>> op, TimeSpan timeout,
        TimeProvider time, CancellationToken callerToken)
    {
        using var timeoutCts = new CancellationTokenSource(timeout, time);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(callerToken, timeoutCts.Token);
        try
        {
            return await op(linked.Token);
        }
        catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested && !callerToken.IsCancellationRequested)
        {
            return "timeout";
        }
    }
    #endregion

    #region register
    // Register runs the callback on Cancel (or immediately, if already canceled).
    public static List<string> RegisterOrder()
    {
        var log = new List<string>();
        using var cts = new CancellationTokenSource();
        using CancellationTokenRegistration r1 = cts.Token.Register(() => log.Add("first"));
        using CancellationTokenRegistration r2 = cts.Token.Register(() => log.Add("second"));
        cts.Cancel();                                       // callbacks run in reverse order
        cts.Token.Register(() => log.Add("late"));          // already canceled: runs now
        return log;
    }
    #endregion

    #region exception-types
    public static async Task<string[]> ExceptionTypes()
    {
        var canceled = new CancellationToken(canceled: true);
        var names = new List<string>();
        try { await Task.Delay(1000, canceled); } catch (Exception e) { names.Add(e.GetType().Name); }
        try { canceled.ThrowIfCancellationRequested(); } catch (Exception e) { names.Add(e.GetType().Name); }
        Task notStarted = Task.Run(() => { }, canceled);   // the delegate never runs
        try { await notStarted; } catch (Exception e) { names.Add(e.GetType().Name); }
        names.Add(notStarted.Status.ToString());
        return names.ToArray();
    }
    #endregion

    #region cooperative
    public static int CountUntilCanceled(CancellationToken token, int max)
    {
        int i = 0;
        for (; i < max; i++)
        {
            if (token.IsCancellationRequested) break;   // polling: no exception
        }
        return i;
    }
    #endregion
}
