// Example: bounded async parallelism — Parallel.ForEachAsync and SemaphoreSlim with WhenAll.
// Module: csharp/10a-async-catalog (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Parallel"
namespace Examples;

public static class Parallelism
{
    #region foreach-async
    public static async Task<int> PeakWithForEachAsync(int items, int degree)
    {
        int current = 0, peak = 0;
        await Parallel.ForEachAsync(Enumerable.Range(0, items),
            new ParallelOptions { MaxDegreeOfParallelism = degree },
            async (_, ct) =>
            {
                int now = Interlocked.Increment(ref current);
                InterlockedMax(ref peak, now);
                await Task.Delay(5, ct);
                Interlocked.Decrement(ref current);
            });
        return peak;
    }
    #endregion

    #region semaphore-whenall
    // The same limit by hand: start everything, let a semaphore admit `degree` at a time.
    public static async Task<int> PeakWithSemaphore(int items, int degree)
    {
        using var gate = new SemaphoreSlim(degree);
        int current = 0, peak = 0;
        await Task.WhenAll(Enumerable.Range(0, items).Select(async _ =>
        {
            await gate.WaitAsync();
            try
            {
                InterlockedMax(ref peak, Interlocked.Increment(ref current));
                await Task.Delay(5);
                Interlocked.Decrement(ref current);
            }
            finally { gate.Release(); }
        }));
        return peak;
    }
    #endregion

    private static void InterlockedMax(ref int target, int value)
    {
        int seen = Volatile.Read(ref target);
        while (value > seen)
        {
            int prev = Interlocked.CompareExchange(ref target, value, seen);
            if (prev == seen) break;
            seen = prev;
        }
    }
}
