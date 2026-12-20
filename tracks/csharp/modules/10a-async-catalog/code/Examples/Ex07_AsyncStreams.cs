// Example: async streams — IAsyncEnumerable producers, cancellation, System.Linq.AsyncEnumerable.
// Module: csharp/10a-async-catalog (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~AsyncStreams"
using System.Runtime.CompilerServices;

namespace Examples;

public static class AsyncStreams
{
    #region producer
    // Pages are fetched lazily: nothing runs until someone enumerates.
    public static async IAsyncEnumerable<int> Pages(int count, Action<int>? onFetch = null,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        for (int page = 1; page <= count; page++)
        {
            ct.ThrowIfCancellationRequested();
            await Task.Yield();                // pretend I/O
            onFetch?.Invoke(page);
            yield return page;
        }
    }
    #endregion

    #region consume
    public static async Task<int> SumFirst(int take)
    {
        int sum = 0, n = 0;
        await foreach (int page in Pages(100))
        {
            sum += page;
            if (++n == take) break;            // break disposes the enumerator: no more fetches
        }
        return sum;
    }
    #endregion

    #region linq
    // .NET 10: LINQ over IAsyncEnumerable is part of the framework.
    public static ValueTask<List<int>> EvenSquares(int count) =>
        Pages(count).Where(p => p % 2 == 0).Select(p => p * p).ToListAsync();
    #endregion

    #region with-cancellation
    // WithCancellation passes a token to a stream obtained elsewhere.
    public static async Task<int> CountUntilCanceled(IAsyncEnumerable<int> source, CancellationTokenSource cts, int cancelAfter)
    {
        int n = 0;
        try
        {
            await foreach (int _ in source.WithCancellation(cts.Token))
                if (++n == cancelAfter) cts.Cancel();
        }
        catch (OperationCanceledException) { }
        return n;
    }
    #endregion
}
