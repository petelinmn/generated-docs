---
title: ".NET collections catalog: advanced"
lang: en
track: csharp
kind: module
doc: advanced
slug: 06a-collections-catalog
part: 1
tags: [collections, dictionary, priority-queue, sorted-collections, immutable-collections, frozen-collections, concurrent-collections, collections-marshal, alternate-lookup]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# .NET collections catalog: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). This level is about scenarios: which collection fits a task, how to avoid paying extra and where collections break. `List<T>` capacity, modification during enumeration and variance are covered in [module 06](../06-collections-and-generics/advanced.en.md) and not repeated here.

## Complexity of the main operations

| Collection | Index access | Lookup | Add | Remove | Memory per item |
|---|---|---|---|---|---|
| `T[]` | O(1) | O(n) | — | — | the item only |
| `List<T>` | O(1) | O(n) | O(1) at the end (amort.), O(n) in the middle | O(n) | item + spare capacity |
| `LinkedList<T>` | — | O(n) | O(1) next to a node | O(1) by node | a node: item + 3 references + object header |
| `Queue<T>`, `Stack<T>` | — | O(n) | O(1) amort. | O(1) | as for `List<T>` |
| `PriorityQueue<E, P>` | — | O(n) | O(log n) | O(log n) minimum | an (E, P) pair |
| `Dictionary`, `HashSet` | — | O(1) | O(1) amort. | O(1) | an entry: hash, next index, key, value + a bucket |
| `OrderedDictionary` | O(1) | O(1) | O(1) at the end | O(n) | as for `Dictionary` |
| `SortedDictionary`, `SortedSet` | — | O(log n) | O(log n) | O(log n) | a tree node |
| `SortedList` | O(1) | O(log n) | O(n) | O(n) | two arrays, no per-node overhead |
| `ImmutableArray<T>` | O(1) | O(n) | O(n) — a copy | O(n) — a copy | as for an array |
| `ImmutableList<T>` | O(log n) | O(n) | O(log n) | O(log n) | a tree node |
| `ImmutableDictionary` | — | O(log n) | O(log n) | O(log n) | a tree node + a bucket |
| `FrozenDictionary`, `FrozenSet` | — | O(1), faster than `Dictionary` | — | — | chosen at creation |
| `ConcurrentDictionary` | — | O(1), lock-free | O(1) with a partial lock | O(1) | a list node in a bucket |

"Amort." means amortized: a single operation can cost O(n) when the array grows, but on average it is O(1). How this works is in the [expert level](expert.en.md#under-the-hood).

## Dictionaries: one lookup instead of two

Every dictionary access computes a hash and searches a bucket. A common mistake is doing it twice:

```csharp
if (counts.ContainsKey(word)) counts[word]++;   // two lookups, then a third on write
else counts[word] = 1;
```

| Task | One lookup |
|---|---|
| read if present | `TryGetValue(key, out var v)` |
| read or a default | `GetValueOrDefault(key, fallback)` |
| add if absent | `TryAdd(key, value)` |
| remove and get the value | `Remove(key, out var v)` |
| change the value in place | `CollectionsMarshal.GetValueRefOrAddDefault` |

`CollectionsMarshal.GetValueRefOrAddDefault` returns a `ref` to the value slot: an increment or a struct change happens right inside the dictionary.

```csharp
// One hash lookup per word: GetValueRefOrAddDefault returns a ref to the value slot.
public static Dictionary<string, int> WordCount(string text)
{
    var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
    foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        CollectionsMarshal.GetValueRefOrAddDefault(counts, word, out _)++;
    return counts;
}
```

Do not keep the reference past the next change of the dictionary: on growth the entries array is replaced, and the `ref` points into the old one.

### Comparers

A key is compared through `IEqualityComparer<TKey>`. String keys almost always need an explicit `StringComparer`:

| Comparer | What it compares |
|---|---|
| default (`EqualityComparer<string>.Default`) | byte by byte, case-sensitive |
| `StringComparer.Ordinal` | the same, explicitly |
| `StringComparer.OrdinalIgnoreCase` | case-insensitive, culture-agnostic — identifiers, headers, file extensions |
| `StringComparer.InvariantCultureIgnoreCase`, `CurrentCultureIgnoreCase` | by culture rules — text for humans |

Your own key types need consistent `Equals` and `GetHashCode` ([module 05](../05-interfaces-structs-records/advanced.en.md)); a `record` provides them automatically. A key must not change while it is in a dictionary: the hash changes, and the item is "lost" ([gotcha](expert.en.md#a-mutated-key-is-lost)).

### Lookup by `ReadOnlySpan<char>` without a string

Since .NET 9 a dictionary and a set can look up by an "alternate" key. For `string` it is `ReadOnlySpan<char>`: you can look up a piece of a string without `Substring` and without allocations.

```csharp
// Look up string keys by ReadOnlySpan<char> without allocating a substring (.NET 9+).
public static int CountKnown(Dictionary<string, int> known, string csvLine)
{
    var lookup = known.GetAlternateLookup<ReadOnlySpan<char>>();
    var total = 0;
    foreach (var range in csvLine.AsSpan().Split(','))
        if (lookup.TryGetValue(csvLine.AsSpan(range).Trim(), out var value)) total += value;
    return total;
}
```

`CountKnown(new() { ["apple"] = 2, ["pear"] = 3 }, "apple, kiwi ,pear")` returns `5`. It works only if the comparer implements `IAlternateEqualityComparer<ReadOnlySpan<char>, string>`: the default comparer and the built-in `StringComparer`s do. With a custom comparer, `GetAlternateLookup` throws `InvalidOperationException`, and `TryGetAlternateLookup` returns `false`.

## Priority queue: algorithms

`PriorityQueue` has no "decrease key" operation. In Dijkstra's algorithm an item is simply enqueued again with a new priority, and stale entries are skipped on dequeue:

```csharp
// Dijkstra with PriorityQueue: no "decrease key", so stale entries are skipped.
public static Dictionary<string, int> ShortestDistances(
    Dictionary<string, (string To, int Weight)[]> graph, string start)
{
    var dist = new Dictionary<string, int> { [start] = 0 };
    var queue = new PriorityQueue<string, int>();
    queue.Enqueue(start, 0);
    while (queue.TryDequeue(out var node, out var d))
    {
        if (d > dist[node]) continue; // a stale entry: a shorter path was found later
        foreach (var (to, w) in graph.GetValueOrDefault(node, []))
        {
            var nd = d + w;
            if (nd < dist.GetValueOrDefault(to, int.MaxValue))
            {
                dist[to] = nd;
                queue.Enqueue(to, nd);
            }
        }
    }
    return dist;
}
```

Two more standard techniques:

- **top-K** — a heap of size K whose root is the "weakest" of the best: enqueue each new item, and if the heap grows beyond K, dequeue the root. O(n log K) instead of an O(n log n) sort ([exercise 2](exercises.en.md)).
- **merging K sorted sequences** — the heap holds one current item from each source ([exercise 6](exercises.en.md)).

The order of items with **equal** priority is not guaranteed: the queue is not stable. If it matters, add a sequence number to the priority: `(priority, sequence)`.

Since .NET 9 there is `Remove(element, out e, out p)`, but it searches linearly — O(n).

## Sorted collections: ranges

`SortedSet<T>` does more than sort: `Min`, `Max`, `Reverse()` and `GetViewBetween(low, high)` — a **live** view of a range that sees later changes.

```csharp
// SortedSet<T>.GetViewBetween is a live view over the tree, not a copy.
public static (string Before, string After) Range(int[] values, int low, int high, int added)
{
    var set = new SortedSet<int>(values);
    var view = set.GetViewBetween(low, high);
    var before = string.Join(",", view);
    set.Add(added); // visible through the view if it falls in [low, high]
    return (before, string.Join(",", view));
}

// The nearest value at or above x: Min of a view, O(log n).
public static int? Ceiling(SortedSet<int> set, int x) =>
    set.Count == 0 || x > set.Max ? null : set.GetViewBetween(x, set.Max).Min;
```

`Range([1, 5, 10, 15], 4, 12, 7)` returns `("5,10", "5,7,10")`. You cannot add a value outside the range to the view: `ArgumentOutOfRangeException`. Nearest-neighbour search and interval overlap checks are built on this ([exercise 4](exercises.en.md)).

| | `SortedDictionary` | `SortedList` |
|---|---|---|
| Structure | a red-black tree | two sorted arrays |
| Insert, remove | O(log n) | O(n): arrays shift |
| Access by position | no | `GetKeyAtIndex`, `GetValueAtIndex`, `IndexOfKey` |
| Memory | a node per item | two arrays |
| When | data changes often | loaded once, then read |

## ObjectModel: events and keys

`ObservableCollection<T>` reports every change: add, remove, move, replace, reset.

```csharp
// ObservableCollection raises CollectionChanged for every change (UI binding, change tracking).
public static List<string> Events()
{
    var log = new List<string>();
    var items = new ObservableCollection<string>();
    items.CollectionChanged += (_, e) => log.Add(e.Action switch
    {
        NotifyCollectionChangedAction.Add => $"add {e.NewItems![0]} at {e.NewStartingIndex}",
        NotifyCollectionChangedAction.Remove => $"remove {e.OldItems![0]}",
        NotifyCollectionChangedAction.Move => $"move {e.OldStartingIndex}->{e.NewStartingIndex}",
        _ => e.Action.ToString().ToLowerInvariant(),
    });
    items.Add("a");
    items.Add("b");
    items.Move(1, 0);
    items.Remove("a");
    items.Clear();
    return log;
}
```

Result: `add a at 0`, `add b at 1`, `move 1->0`, `remove a`, `reset`. Two limitations:

- There is no `AddRange`: each `Add` is a separate event and a UI redraw. For bulk loading, create a new collection from a ready list: `new ObservableCollection<T>(items)`.
- You may change the collection inside a `CollectionChanged` handler only if there is a single subscriber; with two or more you get `InvalidOperationException` ([gotcha](expert.en.md#changing-an-observablecollection-in-a-handler)).

`KeyedCollection<TKey, TItem>` — when an item has a natural key and you need both order and lookup by key:

```csharp
// KeyedCollection: a list with an index by a key taken from the item itself.
public sealed record Product(string Sku, string Name);

public sealed class Catalog : KeyedCollection<string, Product>
{
    protected override string GetKeyForItem(Product item) => item.Sku;
}
```

The `string` indexer looks up by key, the `int` one by position. If an item's key changes, call the protected `ChangeItemKey`, otherwise the inner dictionary goes out of sync with the data.

## Immutable collections: working fast

Every change of an immutable collection allocates. For many changes in a row, use a **builder** — a mutable version that is "sealed" at the end:

```csharp
// Many changes: a builder mutates in place, ToImmutable seals the result.
public static ImmutableDictionary<string, int> Index(IEnumerable<string> words)
{
    var builder = ImmutableDictionary.CreateBuilder<string, int>();
    foreach (var w in words) builder[w] = builder.GetValueOrDefault(w) + 1;
    return builder.ToImmutable();
}

// MoveToImmutable hands the builder's array over without copying; Count must equal Capacity.
public static ImmutableArray<int> Squares(int n)
{
    var builder = ImmutableArray.CreateBuilder<int>(n);
    for (var i = 1; i <= n; i++) builder.Add(i * i);
    return builder.MoveToImmutable();
}
```

`MoveToImmutable` hands over the builder's array without copying, but only when `Count == Capacity`; otherwise it throws `InvalidOperationException`. If the size is not known in advance, use `ToImmutable()` (it copies).

The main use is shared data read without locks: a writer thread builds a new version and atomically swaps the reference.

```csharp
// A shared configuration that readers use without locks: swap the whole reference.
public sealed class FeatureFlags
{
    private ImmutableHashSet<string> _enabled = [];

    public bool IsOn(string flag) => _enabled.Contains(flag); // reads see one consistent version

    public void Enable(string flag) =>
        ImmutableInterlocked.Update(ref _enabled, (set, f) => set.Add(f), flag); // CAS retry loop
}
```

`ImmutableInterlocked.Update` repeats the transformation if another thread swapped the reference first (a compare-and-swap loop). So the transformation must be a pure function.

**`ImmutableArray<T>` or `ImmutableList<T>`?** `ImmutableArray` is an array: O(1) index, minimal memory, but each `Add` copies everything. `ImmutableList` is a tree: O(log n) index, but `Add` and `SetItem` are O(log n). You read more than you change — `ImmutableArray`; many point changes of a large collection — `ImmutableList`.

## Frozen collections: when they pay off

`ToFrozenDictionary` and `ToFrozenSet` analyse the keys and choose an implementation: buckets by length for short strings, a hash of a substring for strings with a common prefix, an array indexed directly for dense integers ([expert level](expert.en.md#frozen-collections)). That costs time at creation, so:

- ✅ lookup tables, routes, allowed values, MIME types — everything built at startup and kept until the process ends;
- ❌ data rebuilt on every request: a plain `Dictionary` is cheaper.

The comparer is passed at creation (`ToFrozenDictionary(StringComparer.OrdinalIgnoreCase)`) and cannot be changed later. Enumeration order is not guaranteed.

## Thread-safe collections: atomic, but not everything

`ConcurrentDictionary.GetOrAdd(key, factory)` atomically **adds** a value, but the factory runs outside the lock. If several threads miss the key at the same time, each calls the factory, and the dictionary keeps the result of one of them:

```csharp
// GetOrAdd is atomic for the dictionary, not for the factory: under a race the factory runs several times.
public static int FactoryCalls(int threads)
{
    var cache = new ConcurrentDictionary<int, int>();
    var calls = 0;
    RunTogether(threads, () =>
        cache.GetOrAdd(1, k => { Interlocked.Increment(ref calls); Thread.Sleep(50); return k; }));
    return calls;
}

// Lazy<T> inside the value: many Lazy objects may be created, but only the stored one runs.
public static int FactoryCallsWithLazy(int threads)
{
    var cache = new ConcurrentDictionary<int, Lazy<int>>();
    var calls = 0;
    RunTogether(threads, () =>
        _ = cache.GetOrAdd(1, k => new Lazy<int>(() => { Interlocked.Increment(ref calls); Thread.Sleep(50); return k; })).Value);
    return calls;
}

// Dedicated threads released by one barrier: they hit GetOrAdd at the same moment.
private static void RunTogether(int count, Action action)
{
    using var start = new Barrier(count);
    var threads = Enumerable.Range(0, count)
        .Select(_ => new Thread(() => { start.SignalAndWait(); action(); }))
        .ToList();
    threads.ForEach(t => t.Start());
    threads.ForEach(t => t.Join());
}
```

In the experiment with 8 threads, `FactoryCalls(8)` returned `8` and `FactoryCallsWithLazy(8)` returned `1`. Several `Lazy` objects are created too, but only the one stored in the dictionary runs the computation. If the factory is expensive or has side effects, store `Lazy<T>`.

`AddOrUpdate` may call the update delegate more than once for the same reason:

```csharp
// AddOrUpdate retries the update delegate on contention, so it must have no side effects.
public static long CountParallel(IEnumerable<string> words)
{
    var counts = new ConcurrentDictionary<string, long>();
    Parallel.ForEach(words, w => counts.AddOrUpdate(w, 1, (_, old) => old + 1));
    return counts.Values.Sum();
}
```

Other rules:

- `Count`, `IsEmpty`, `Keys`, `Values`, `ToArray()` take **all** locks — do not call them in a hot loop.
- Enumeration (`foreach`) takes no locks and does not throw on changes, but it is not a snapshot either: you may see some of the changes.
- `ConcurrentBag<T>` is not FIFO: each thread has its own local list and takes its own items first. It is good when the same threads both add and take (an object pool); for a work queue use `ConcurrentQueue<T>` or `Channel<T>`.

`BlockingCollection<T>` is a producer–consumer with a bounded buffer:

```csharp
// BlockingCollection: a bounded producer/consumer buffer over ConcurrentQueue (FIFO by default).
public static List<int> Pipeline(int items, int capacity)
{
    using var buffer = new BlockingCollection<int>(boundedCapacity: capacity);
    var consumed = new List<int>();
    var consumer = Task.Run(() =>
    {
        foreach (var item in buffer.GetConsumingEnumerable()) consumed.Add(item);
    });
    for (var i = 0; i < items; i++) buffer.Add(i); // blocks while the buffer is full
    buffer.CompleteAdding();                         // ends GetConsumingEnumerable
    consumer.Wait();
    return consumed;
}
```

In asynchronous code use `System.Threading.Channels` instead of `BlockingCollection`: channels do not block threads ([module 18](../18-concurrency/advanced.en.md)).

## Direct memory access: `CollectionsMarshal`

`CollectionsMarshal` exposes collection internals for speed:

| Method | What it gives |
|---|---|
| `AsSpan(List<T>)` | a `Span<T>` over the list's inner array |
| `SetCount(List<T>, n)` | changes `Count` without filling (items are garbage or `default`) |
| `GetValueRefOrNullRef(dict, key)` | a `ref` to the value or a null ref |
| `GetValueRefOrAddDefault(dict, key, out exists)` | a `ref` to the value, adding `default` if absent |

```csharp
// CollectionsMarshal.AsSpan gives direct access to the list's array (no copy).
// The span becomes stale after the list grows: never Add while holding it.
public static int SumViaSpan(List<int> list)
{
    var sum = 0;
    foreach (var x in CollectionsMarshal.AsSpan(list)) sum += x;
    return sum;
}
```

There is one rule: while you hold the span or the `ref`, do not change the collection. After growth the array is replaced, and the span reads an old copy.

## What to return from an API

| Return type | What it promises the caller |
|---|---|
| `IEnumerable<T>` | enumeration only, possibly lazy and single-use |
| `IReadOnlyCollection<T>` | enumeration and `Count` |
| `IReadOnlyList<T>` | index and `Count` |
| `IReadOnlyDictionary<TKey, TValue>`, `IReadOnlySet<T>` | lookups without the right to change |
| `ImmutableArray<T>`, `FrozenDictionary` | the data never changes — safe to cache and share between threads |
| `List<T>`, `T[]` | the caller gets its own copy and may change it |

`IReadOnlyList<T>` is only an interface: if a `List<T>` is behind it, the caller can cast back and change your data ([module 06](../06-collections-and-generics/expert.en.md)). For real protection return `AsReadOnly()` or an immutable copy.

## Best practices

- Start with `List<T>`, `Dictionary`, `HashSet`; take a specialized collection for a specific operation that is slow otherwise.
- Pass the expected size to the constructor: `new Dictionary<K, V>(count)`, `new HashSet<T>(count)`, `EnsureCapacity`.
- Always specify a `StringComparer` for string keys.
- One lookup instead of two: `TryGetValue`, `TryAdd`, `GetValueRefOrAddDefault`.
- Data that is "built at startup and only read" — `Frozen*`; "share a snapshot" — `Immutable*`.
- Writes from many threads — `Concurrent*` or `Channel<T>`; `GetOrAdd` factories without side effects or through `Lazy<T>`.

## Common mistakes

- ❌ `ContainsKey` + the indexer → ✅ `TryGetValue`.
- ❌ Relying on `PriorityQueue` to keep equal priorities stable → ✅ `(priority, sequence)`.
- ❌ `SortedList` for frequently changing data → ✅ `SortedDictionary`.
- ❌ `ObservableCollection.Add` in a loop over a thousand items → ✅ a new collection from a ready list.
- ❌ An expensive factory in `ConcurrentDictionary.GetOrAdd` → ✅ `Lazy<T>`.
- ❌ `ConcurrentDictionary.Count` on a hot path → ✅ your own counter with `Interlocked`.
- ❌ `ToFrozenDictionary` on every request → ✅ a plain `Dictionary`.
- ❌ Changing a `List<T>` while holding `CollectionsMarshal.AsSpan` → ✅ finish working with the span first.

## Comparison with other tracks

| .NET | Python | JavaScript | Go | Rust |
|---|---|---|---|---|
| `List<T>` | `list` | `Array` | slice | `Vec<T>` |
| `Dictionary<K, V>` | `dict` (keeps insertion order) | `Map` (keeps order) | `map` (random order) | `HashMap` |
| `OrderedDictionary<K, V>` | `dict` | `Map` | — | — (the `indexmap` crate) |
| `SortedDictionary<K, V>` | — | — | — | `BTreeMap` |
| `HashSet<T>` | `set` | `Set` | `map[T]struct{}` | `HashSet` |
| `Queue<T>` | `collections.deque` | — | — | `VecDeque` |
| `PriorityQueue<E, P>` | `heapq` | — | `container/heap` | `BinaryHeap` (max-heap) |
| `ImmutableList<T>` | `tuple` (a copy) | — | — | — |

More: [Python: types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md), [JavaScript: arrays and collections](../../../javascript/modules/07-arrays-and-collections/overview.en.md), [Go: slices, maps, strings](../../../golang/modules/02-slices-maps-strings/overview.en.md), [Rust: collections and strings](../../../rust/modules/04-collections-and-strings/overview.en.md).

## Related materials

- Next: [expert level](expert.en.md) — the internals of each collection, gotchas, interview questions
- Capacity, modification during enumeration, variance: [06 · Collections and generics](../06-collections-and-generics/advanced.en.md)
- `Span<T>` and allocation-free code: [12a · Span and Memory](../12a-span-and-memory/overview.en.md)
- Channels and thread-safe collections: [18 · Concurrency](../18-concurrency/advanced.en.md)
- Measurement and allocations: [19 · Performance](../19-performance/overview.en.md)

## Sources

- [`CollectionsMarshal` class](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.collectionsmarshal)
- [`Dictionary<TKey,TValue>.GetAlternateLookup`](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2.getalternatelookup)
- [`PriorityQueue<TElement,TPriority>` class](https://learn.microsoft.com/dotnet/api/system.collections.generic.priorityqueue-2)
- [`SortedSet<T>.GetViewBetween`](https://learn.microsoft.com/dotnet/api/system.collections.generic.sortedset-1.getviewbetween)
- [`OrderedDictionary<TKey,TValue>` class](https://learn.microsoft.com/dotnet/api/system.collections.generic.ordereddictionary-2)
- [`ConcurrentDictionary<TKey,TValue>` class](https://learn.microsoft.com/dotnet/api/system.collections.concurrent.concurrentdictionary-2)
- [When to use a thread-safe collection](https://learn.microsoft.com/dotnet/standard/collections/thread-safe/when-to-use-a-thread-safe-collection)
- [`ImmutableInterlocked` class](https://learn.microsoft.com/dotnet/api/system.collections.immutable.immutableinterlocked)
