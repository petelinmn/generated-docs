using static Examples.Data;

namespace Examples;

public static class AsyncLinq
{
    #region async
    private static async IAsyncEnumerable<int> Numbers()
    {
        for (var i = 1; i <= 6; i++) { await Task.Yield(); yield return i; }
    }

    public static async Task<(string, int, int)> Operators()
    {
        var evens = await Numbers().Where(x => x % 2 == 0).Select(x => x * x).ToListAsync();
        var sum = await Numbers().SumAsync();
        var first = await Numbers()
            .Where(async (x, token) => { await Task.Delay(1, token); return x > 3; })
            .FirstAsync();
        return (Join(evens), sum, first);                 // "4 16 36", 21, 4
    }
    #endregion

    #region to-async
    public static async Task<int> FromSync() =>
        await new[] { 1, 2, 3 }.ToAsyncEnumerable().CountAsync();
    #endregion
}
