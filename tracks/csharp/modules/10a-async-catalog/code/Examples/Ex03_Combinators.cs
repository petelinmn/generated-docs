// Example: combinators — WhenAll errors, WhenAny race, WhenEach, WaitAsync.
// Module: csharp/10a-async-catalog (basics, advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Combinators"
namespace Examples;

public static class Combinators
{
    #region whenall
    public static async Task<int[]> LoadAll(IEnumerable<int> ids) =>
        await Task.WhenAll(ids.Select(async id => { await Task.Yield(); return id * 10; }));
    #endregion

    #region whenall-errors
    public static async Task<(string Caught, string[] All)> WhenAllErrors()
    {
        var a = new TaskCompletionSource();
        var b = new TaskCompletionSource();
        Task all = Task.WhenAll(a.Task, b.Task);
        b.SetException(new InvalidOperationException("b"));   // fails first
        a.SetException(new InvalidOperationException("a"));
        try
        {
            await all;
            return ("none", []);
        }
        catch (InvalidOperationException e)                   // await rethrows only one exception
        {
            return (e.Message, all.Exception!.InnerExceptions.Select(x => x.Message).ToArray());
        }
    }
    #endregion

    #region whenany
    // Race two sources, take the first, cancel the other.
    public static async Task<string> Race(Func<CancellationToken, Task<string>> a, Func<CancellationToken, Task<string>> b)
    {
        using var cts = new CancellationTokenSource();
        Task<string> ta = a(cts.Token), tb = b(cts.Token);
        Task<string> first = await Task.WhenAny(ta, tb);
        cts.Cancel();                        // the loser should stop
        return await first;                  // rethrows if the winner failed
    }
    #endregion

    #region wheneach
    // .NET 9: handle tasks in completion order, not in start order.
    public static async Task<List<string>> InCompletionOrder(params Task<string>[] tasks)
    {
        var order = new List<string>();
        await foreach (Task<string> t in Task.WhenEach(tasks))
            order.Add(await t);
        return order;
    }
    #endregion

    #region waitasync
    // WaitAsync stops waiting, not the work: the task keeps running.
    public static async Task<string> WithTimeout(Task<string> work, TimeSpan timeout, TimeProvider time)
    {
        try { return await work.WaitAsync(timeout, time); }
        catch (TimeoutException) { return "timeout"; }
    }
    #endregion
}
