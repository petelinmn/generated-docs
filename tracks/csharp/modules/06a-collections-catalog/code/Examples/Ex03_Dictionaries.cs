// Example: Dictionary, SortedDictionary, SortedList, OrderedDictionary, lookups.
// Module: csharp/06a-collections-catalog (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Dictionaries"
using System.Runtime.InteropServices;

namespace Examples;

public static class Dictionaries
{
    #region word-count
    // One hash lookup per word: GetValueRefOrAddDefault returns a ref to the value slot.
    public static Dictionary<string, int> WordCount(string text)
    {
        var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            CollectionsMarshal.GetValueRefOrAddDefault(counts, word, out _)++;
        return counts;
    }
    #endregion

    #region alternate-lookup
    // Look up string keys by ReadOnlySpan<char> without allocating a substring (.NET 9+).
    public static int CountKnown(Dictionary<string, int> known, string csvLine)
    {
        var lookup = known.GetAlternateLookup<ReadOnlySpan<char>>();
        var total = 0;
        foreach (var range in csvLine.AsSpan().Split(','))
            if (lookup.TryGetValue(csvLine.AsSpan(range).Trim(), out var value)) total += value;
        return total;
    }
    #endregion

    #region sorted
    // SortedDictionary (red-black tree) and SortedList (two sorted arrays) keep keys ordered.
    public static (string Tree, string Arrays) SortedViews(IEnumerable<KeyValuePair<int, string>> pairs)
    {
        var tree = new SortedDictionary<int, string>();
        var arrays = new SortedList<int, string>();
        foreach (var (k, v) in pairs) { tree[k] = v; arrays[k] = v; }
        // Only SortedList has an index: the k-th key in O(1).
        return (string.Join(",", tree.Keys), $"{arrays.GetKeyAtIndex(0)}..{arrays.GetKeyAtIndex(arrays.Count - 1)}");
    }
    #endregion

    #region ordered
    // OrderedDictionary<TKey, TValue> (.NET 9+): hash lookup and insertion order with an index.
    public static string Ordered()
    {
        var steps = new OrderedDictionary<string, int> { ["build"] = 3, ["test"] = 5 };
        steps.Insert(0, "restore", 1);       // insert by position
        steps["test"] = 6;                   // update keeps the position
        var (key, value) = steps.GetAt(2);   // by index, not by key
        return $"{string.Join(",", steps.Keys)} | [2]={key}:{value} | IndexOf(build)={steps.IndexOf("build")}";
    }
    #endregion

    #region lookup
    // ILookup: one key -> many values; a missing key gives an empty sequence, not an exception.
    public static (int Words, int Missing) ByFirstLetter(string[] words)
    {
        var byLetter = words.ToLookup(w => char.ToLowerInvariant(w[0]));
        return (byLetter['a'].Count(), byLetter['z'].Count());
    }
    #endregion
}
