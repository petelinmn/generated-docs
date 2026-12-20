namespace Examples;

public static class Execution
{
    #region trace
    private static IEnumerable<int> Source(List<string> log, int count)
    {
        for (var i = 1; i <= count; i++) { log.Add($"yield{i}"); yield return i; }
    }

    public static string Streaming()
    {
        var log = new List<string>();
        foreach (var x in Source(log, 3).Where(x => x > 0).Select(x => x * 10)) log.Add($"got{x}");
        return string.Join(" ", log);       // one element travels the whole chain at a time
    }

    public static string Buffering()
    {
        var log = new List<string>();
        foreach (var x in Source(log, 3).OrderByDescending(x => x)) log.Add($"got{x}");
        return string.Join(" ", log);       // the whole source is read before the first result
    }
    #endregion

    #region pulled
    public static (int, int, int, int) PulledElements()
    {
        static int Pulled(Action<IEnumerable<int>> consume)
        {
            var log = new List<string>();
            consume(Source(log, 100));
            return log.Count;
        }
        return (
            Pulled(s => s.First()),                       // 1
            Pulled(s => s.Take(5).ToList()),              // 5
            Pulled(s => s.Any(x => x == 7)),              // 7
            Pulled(s => s.Count()));                      // 100
    }
    #endregion

    #region order-first
    public static (string, int) OrderThenFirst()
    {
        var comparisons = 0;
        var comparer = Comparer<int>.Create((a, b) => { comparisons++; return a.CompareTo(b); });
        var data = new int[1000];
        for (var i = 0; i < data.Length; i++) data[i] = (i * 7919) % 1000;
        var smallest = data.OrderBy(x => x, comparer).First();
        return (smallest.ToString(), comparisons);        // linear, not a full sort
    }
    #endregion

    #region side-effects
    public static (int, int, int) SelectorCalls()
    {
        int[] data = [1, 2, 3];
        var calls = 0;
        int Run(Action<IEnumerable<int>> consume)
        {
            calls = 0;
            consume(data.Select(x => { calls++; return x; }));
            return calls;
        }
        return (
            Run(s => s.Count()),    // 3: every selector runs
            Run(s => s.Last()),     // 1: only the needed element is projected
            Run(s => s.Any()));     // 0: the length of the array is enough
    }
    #endregion

    #region deferred-errors
    public static (bool, bool) DeferredArguments()
    {
        IEnumerable<int> nothing = null!;
        bool immediate;
        try { _ = nothing.Where(x => true); immediate = false; }
        catch (ArgumentNullException) { immediate = true; }     // argument checks are eager
        var query = new[] { 0 }.Select(x => 10 / x);            // the lambda has not run yet
        bool deferred;
        try { _ = query.ToList(); deferred = false; }
        catch (DivideByZeroException) { deferred = true; }
        return (immediate, deferred);
    }
    #endregion
}
