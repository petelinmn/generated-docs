---
title: "Exercises: .NET collections catalog"
lang: en
track: csharp
kind: module
doc: exercises
slug: 06a-collections-catalog
part: 1
tags: [collections, hashset, priority-queue, linked-list, sorted-collections, concurrent-collections]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Exercises: .NET collections catalog

🌐 [Русский](exercises.ru.md) · **English**

> Solutions and tests: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~Solution"`.

## 1. 🟢 First repeat

**Task:** return the first item of a sequence that occurs a second time. For `[3, 1, 4, 1, 5, 3]` the answer is `1`: it repeated before `3` did. If there are no repeats, return `false`. Signature: `bool TryFirstRepeated<T>(IEnumerable<T> items, out T? repeated)`.

<details><summary>Hint</summary>

`HashSet<T>.Add` returns `false` if the item is already there.

</details>

<details><summary>Solution</summary>

```csharp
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
```

One pass, O(n) time and memory.

</details>

## 2. 🟢 Most frequent words

**Task:** return the `k` most frequent words, from frequent to rare; on equal frequency — alphabetically. For `"a b c b a b d c e"` and `k = 3` the answer is `b, a, c`. Do not sort all the words: keep only the `k` best.

<details><summary>Hint</summary>

Count frequencies in a `Dictionary`. Then use a `PriorityQueue` of size `k` whose root is the "worst" of the best: a lower frequency, and on equal frequency the word that is later alphabetically. If the queue grows beyond `k`, dequeue the root.

</details>

<details><summary>Solution</summary>

```csharp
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
```

O(n log k): the heap is never larger than `k`. Items come out from worst to best, so the list is reversed at the end.

</details>

## 3. 🟡 LRU cache

**Task:** a cache for `capacity` items. `TryGet` and `Put` run in O(1); on overflow `Put` evicts the item that was used least recently. `KeysByRecency()` returns keys from the most recently used to the oldest.

<details><summary>Hint</summary>

A `LinkedList<T>` keeps the order of use: the freshest at the start. A `Dictionary<TKey, LinkedListNode<T>>` finds a node by key, and `LinkedList.Remove(node)` and `AddFirst(node)` are O(1).

</details>

<details><summary>Solution</summary>

```csharp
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
```

The node is moved, not created anew: no extra allocations. The cache is not thread-safe.

</details>

## 4. 🟡 Bookings without overlaps

**Task:** a `Bookings` class with a `bool TryBook(int start, int end)` method that books the half-open interval `[start, end)` if it does not overlap with existing bookings. Touching is allowed: `[10, 20)` and `[20, 30)` do not overlap. The `All` property returns bookings in ascending order of start. Time — O(log n) per booking.

<details><summary>Hint</summary>

Bookings do not overlap, so when sorted by start they are sorted by end as well. Only the last booking that **starts before `end`** can get in the way of a new interval: find it with `SortedSet.GetViewBetween(...).Max`.

</details>

<details><summary>Solution</summary>

```csharp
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
```

Tuples are compared by `Start` first, then by `End`, so the upper bound `(end - 1, int.MaxValue)` captures all bookings that start before `end`. Creating the view and `Max` are O(log n), while `Count` walks the whole range: on a set of a million items 100 `Count` calls on the full view took 861 ms, `Max` less than 1 ms. `Max` of an empty view returns `default`, so membership is checked with `Contains`.

</details>

## 5. 🔴 Thread-safe memoization

**Task:** a `Memo<TKey, TValue>` with a `Get(key)` method: with concurrent calls for the same key the function runs exactly once; if the function threw an exception, it is not cached — the next `Get` tries again.

<details><summary>Hint</summary>

`ConcurrentDictionary<TKey, Lazy<TValue>>`. A `Lazy` with `ExecutionAndPublication` caches the exception too — so the failed entry has to be removed. Remove exactly the `Lazy` that failed: another thread may have already put a new one.

</details>

<details><summary>Solution</summary>

```csharp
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
```

`TryRemove(KeyValuePair)` removes the entry only if the value matches — an atomic "compare and remove".

</details>

## 6. 🔴 Merging sorted sequences

**Task:** lazily merge `k` sorted sequences into one sorted sequence. `Merge.Sorted([[1, 4, 9], [2, 3, 10], [], [5]])` → `1, 2, 3, 4, 5, 9, 10`. If the consumer stops early (`Take(2)`), the remaining items are not read, and the enumerators are closed.

<details><summary>Hint</summary>

A `PriorityQueue<IEnumerator<T>, T>` holds one enumerator from each source with a priority — its current item. Dequeue the minimal one, yield `Current`, advance with `MoveNext` and, if there are more items, enqueue it back.

</details>

<details><summary>Solution</summary>

```csharp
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
```

O(n log k) for n items in total. The `try`/`finally` in an iterator runs on an early `Dispose` of the enumerator too — that is how all sources get closed.

</details>
