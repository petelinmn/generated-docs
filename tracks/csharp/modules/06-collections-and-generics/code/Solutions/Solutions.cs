// Solutions to the exercises of module csharp/06-collections-and-generics.
// Tests: dotnet test --filter "FullyQualifiedName~SolutionsTests"
namespace Solutions;

public static class Exercises
{
    // Exercise 1: counting with a dictionary and a case-insensitive comparer.
    public static Dictionary<string, int> WordFrequency(string text)
    {
        var freq = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var w in text.Split([' ', ',', '.', '!', '?'], StringSplitOptions.RemoveEmptyEntries))
            freq[w] = freq.GetValueOrDefault(w) + 1;
        return freq;
    }

    // Exercise 2: de-duplicate while preserving order.
    public static List<T> Distinct<T>(IEnumerable<T> src) where T : notnull
    {
        var seen = new HashSet<T>();
        var result = new List<T>();
        foreach (var x in src)
            if (seen.Add(x)) result.Add(x);
        return result;
    }

    // Exercise 3: never remove from a list inside foreach; use RemoveAll.
    public static void RemoveEvensInForeach(List<int> nums)
    {
        foreach (var n in nums) if (n % 2 == 0) nums.Remove(n);
    }

    public static int RemoveEvens(List<int> nums) => nums.RemoveAll(n => n % 2 == 0);

    // Exercise 4: a generic method with a constraint.
    public static T Max<T>(IEnumerable<T> items) where T : IComparable<T>
    {
        using var e = items.GetEnumerator();
        if (!e.MoveNext()) throw new InvalidOperationException("Sequence is empty.");
        var max = e.Current;
        while (e.MoveNext())
            if (e.Current.CompareTo(max) > 0) max = e.Current;
        return max;
    }
}

// Exercise 5: LRU cache — a dictionary for O(1) lookup plus a linked list for recency order.
public class LruCache<TKey, TValue> where TKey : notnull
{
    private readonly int _capacity;
    private readonly Dictionary<TKey, LinkedListNode<(TKey Key, TValue Value)>> _map = new();
    private readonly LinkedList<(TKey Key, TValue Value)> _order = new();   // front = most recent

    public LruCache(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        _capacity = capacity;
    }

    public int Count => _map.Count;

    public bool TryGet(TKey key, out TValue value)
    {
        if (_map.TryGetValue(key, out var node))
        {
            _order.Remove(node);
            _order.AddFirst(node);
            value = node.Value.Value;
            return true;
        }
        value = default!;
        return false;
    }

    public void Put(TKey key, TValue value)
    {
        if (_map.TryGetValue(key, out var existing)) { _order.Remove(existing); _map.Remove(key); }
        else if (_map.Count == _capacity)
        {
            var last = _order.Last!;
            _order.RemoveLast();
            _map.Remove(last.Value.Key);
        }
        _map[key] = _order.AddFirst((key, value));
    }
}
