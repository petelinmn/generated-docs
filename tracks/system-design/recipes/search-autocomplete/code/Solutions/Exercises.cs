// Solutions to the autocomplete exercises.
//
// Module: system-design/recipes/search-autocomplete (exercises)
// Tests: dotnet test --filter "FullyQualifiedName~Solutions"
namespace Suggest.Solutions;

public static class Exercises
{
    #region shard
    // Exercise 1: route by the first letters, using ranges chosen from real traffic.
    public static int Shard(string prefix, IReadOnlyList<string> upperBounds)
    {
        for (var i = 0; i < upperBounds.Count; i++)
            if (string.CompareOrdinal(prefix, upperBounds[i]) < 0) return i;
        return upperBounds.Count;
    }
    #endregion

    #region client
    // Exercise 2: does the client need a request at all?
    public static bool ShouldQuery(string text, TimeSpan sinceLastKey, int minLength, TimeSpan pause) =>
        text.Trim().Length >= minLength && sinceLastKey >= pause;
    #endregion

    #region top
    // Exercise 3: the k heaviest items without sorting everything.
    public static IReadOnlyList<string> TopK(IEnumerable<(string Text, long Weight)> items, int k)
    {
        var heap = new PriorityQueue<string, long>();
        foreach (var (text, weight) in items)
        {
            heap.Enqueue(text, weight);
            if (heap.Count > k) heap.Dequeue();   // drop the lightest
        }
        var result = new List<string>(heap.Count);
        while (heap.TryDequeue(out var text, out _)) result.Add(text);
        result.Reverse();
        return result;
    }
    #endregion
}
