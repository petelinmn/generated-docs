// Solutions to the exercises.
// Module: csharp/06a-collections-catalog (exercises)
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
using System.Collections.Concurrent;

namespace Solutions;

#region first-repeated
// Exercise 1: the first element that appears a second time. HashSet.Add returns false for a duplicate.
public static class Repeats
{
    public static bool TryFirstRepeated<T>(IEnumerable<T> items, out T? repeated)
    {
        var seen = new HashSet<T>();
        foreach (var item in items)
        {
            if (!seen.Add(item))
            {
                repeated = item;
                return true;
            }
        }
        repeated = default;
        return false;
    }
}
#endregion

#region top-k
// Exercise 2: the k most frequent words. A min-heap of size k keeps the current top: O(n log k).
public static class TopWords
{
    public static List<string> Top(IEnumerable<string> words, int k)
    {
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var w in words) counts[w] = counts.GetValueOrDefault(w) + 1;

        // The heap root is the "weakest" entry: fewer occurrences, then alphabetically later.
        var weakestFirst = Comparer<(int Count, string Word)>.Create((a, b) =>
            a.Count != b.Count ? a.Count.CompareTo(b.Count) : string.CompareOrdinal(b.Word, a.Word));
        var heap = new PriorityQueue<string, (int, string)>(weakestFirst);
        foreach (var (word, count) in counts)
        {
            heap.Enqueue(word, (count, word));
            if (heap.Count > k) heap.Dequeue();
        }

        var result = new List<string>(heap.Count);
        while (heap.Count > 0) result.Add(heap.Dequeue());
        result.Reverse(); // strongest first
        return result;
    }
}
#endregion

#region lru
// Exercise 3: an LRU cache with O(1) Get and Put: Dictionary for lookup, LinkedList for recency.
public sealed class LruCache<TKey, TValue>(int capacity) where TKey : notnull
{
    private readonly Dictionary<TKey, LinkedListNode<(TKey Key, TValue Value)>> _map = new(capacity);
    private readonly LinkedList<(TKey Key, TValue Value)> _order = new(); // First = most recent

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
        if (_map.TryGetValue(key, out var existing))
        {
            existing.Value = (key, value);
            _order.Remove(existing);
            _order.AddFirst(existing);
            return;
        }
        if (_map.Count == capacity)
        {
            var oldest = _order.Last!;
            _order.RemoveLast();
            _map.Remove(oldest.Value.Key);
        }
        _map[key] = _order.AddFirst((key, value));
    }

    public IEnumerable<TKey> KeysByRecency() => _order.Select(x => x.Key);
}
#endregion

#region booking
// Exercise 4: book [start, end) intervals without overlaps. Only the neighbours by start can overlap.
public sealed class Bookings
{
    private readonly SortedSet<(int Start, int End)> _booked = new();

    public bool TryBook(int start, int end)
    {
        if (end <= start) throw new ArgumentException("empty interval");
        // The last booking that starts before `end`.
        var before = _booked.GetViewBetween((int.MinValue, int.MinValue), (end - 1, int.MaxValue));
        // Max is O(log n), Count would walk the whole view. Max of an empty view is default: check membership.
        var last = before.Max;
        if (before.Contains(last) && last.End > start) return false;
        _booked.Add((start, end));
        return true;
    }

    public IEnumerable<(int Start, int End)> All => _booked;
}
#endregion

#region memo
// Exercise 5: a thread-safe memo that computes each key once and does not cache failures.
public sealed class Memo<TKey, TValue>(Func<TKey, TValue> compute) where TKey : notnull
{
    private readonly ConcurrentDictionary<TKey, Lazy<TValue>> _cache = new();

    public TValue Get(TKey key)
    {
        var lazy = _cache.GetOrAdd(key, k => new Lazy<TValue>(() => compute(k), LazyThreadSafetyMode.ExecutionAndPublication));
        try
        {
            return lazy.Value;
        }
        catch
        {
            // Remove only this exact entry: another thread may already have replaced it.
            _cache.TryRemove(new KeyValuePair<TKey, Lazy<TValue>>(key, lazy));
            throw;
        }
    }
}
#endregion

#region merge
// Exercise 6: merge k sorted sequences lazily. The heap holds one current element per source: O(n log k).
public static class Merge
{
    public static IEnumerable<T> Sorted<T>(IEnumerable<IEnumerable<T>> sources, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        var heap = new PriorityQueue<IEnumerator<T>, T>(comparer);
        var all = new List<IEnumerator<T>>();
        try
        {
            foreach (var source in sources)
            {
                var e = source.GetEnumerator();
                all.Add(e);
                if (e.MoveNext()) heap.Enqueue(e, e.Current);
            }
            while (heap.TryDequeue(out var e, out var value))
            {
                yield return value;
                if (e.MoveNext()) heap.Enqueue(e, e.Current);
            }
        }
        finally
        {
            foreach (var e in all) e.Dispose();
        }
    }
}
#endregion
