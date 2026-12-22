---
title: ".NET collections catalog: basics"
lang: en
track: csharp
kind: module
doc: basics
slug: 06a-collections-catalog
part: 1
tags: [collections, list, dictionary, hashset, queue, stack, priority-queue, linked-list, sorted-collections, immutable-collections, frozen-collections, concurrent-collections]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# .NET collections catalog: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · Collections and generics](../06-collections-and-generics/basics.en.md) — `List<T>`, `Dictionary<TKey,TValue>`, collection interfaces, collection expressions · **Time:** ~2 h

Module 06 explains the main collections and generics. This module covers **all** collections of the .NET 11 standard library: for each one, what it is, when to use it and a minimal example. Scenarios are in the [advanced level](advanced.en.md), internals in the [expert level](expert.en.md). All examples live in [code/Examples](code/Examples/Ex01_Sequences.cs) and are checked by tests (`dotnet test` in `code/`).

## Collections map

.NET collections live in six namespaces:

| Namespace | What is there | When to use |
|---|---|---|
| `System.Collections.Generic` | `List<T>`, `Dictionary`, `HashSet`, `Queue`, `Stack`, `PriorityQueue`, `LinkedList`, sorted collections and `OrderedDictionary` | by default, in a single thread |
| `System.Collections.ObjectModel` | `Collection<T>`, `ObservableCollection<T>`, `KeyedCollection`, `ReadOnly*` | your own collection type, change notifications, read-only wrappers |
| `System.Collections.Immutable` | `ImmutableArray`, `ImmutableList`, `ImmutableDictionary` and others | values nobody changes: snapshots, data shared between threads |
| `System.Collections.Frozen` | `FrozenDictionary`, `FrozenSet` | build once, read very often |
| `System.Collections.Concurrent` | `ConcurrentDictionary`, `ConcurrentQueue`, `ConcurrentStack`, `ConcurrentBag`, `BlockingCollection` | simultaneous access from several threads |
| `System.Collections`, `System.Collections.Specialized` | `ArrayList`, `Hashtable`, `BitArray`, `NameValueCollection`, `BitVector32` | legacy code and a few narrow tasks |

Next to them are types that are not formally collections but solve the same problems: arrays `T[]`, `Span<T>` and `Memory<T>` ([module 12a](../12a-span-and-memory/basics.en.md)), channels `Channel<T>` ([module 18](../18-concurrency/basics.en.md)), the array pool `ArrayPool<T>` ([module 19](../19-performance/overview.en.md)).

## Sequences: array, `List<T>`, `LinkedList<T>`

**An array `T[]`** is a contiguous block of fixed length. The fastest index access, no overhead. Use it when the size is known in advance.

**`List<T>`** is an array that grows by itself. The default collection for "an ordered set of items". Capacity doubles: 4, 8, 16, 32…

```csharp
// List<T> doubles its backing array: 0 -> 4 -> 8 -> 16 ...
public static IReadOnlyList<int> CapacityHistory(int count)
{
    var list = new List<int>();
    var history = new List<int>();
    for (var i = 0; i < count; i++)
    {
        list.Add(i);
        if (history.Count == 0 || history[^1] != list.Capacity) history.Add(list.Capacity);
    }
    return history;
}
```

`CapacityHistory(40)` returns `[4, 8, 16, 32, 64]`. If you know the number of items, pass it to the constructor: `new List<T>(count)` — and there are no copies.

Remove by a condition in one pass with `RemoveAll`, not with `Remove` in a loop (that one shifts the tail on every removal):

```csharp
// RemoveAll compacts in one pass: O(n). Remove inside a loop is O(n^2).
public static List<int> WithoutEven(IEnumerable<int> source)
{
    var list = new List<int>(source);
    list.RemoveAll(x => x % 2 == 0);
    return list;
}
```

**`LinkedList<T>`** is a doubly linked list of `LinkedListNode<T>` nodes. Insertion and removal are O(1) **if you already have the node**. Finding a node is O(n), there is no index. Rarely needed: mostly for an LRU cache ([exercise 3](exercises.en.md)) and queues that lose items from the middle.

```csharp
// LinkedList<T>: O(1) insert and remove when you already hold the node.
public static string MoveToFront(string[] items, string item)
{
    var list = new LinkedList<string>(items);
    var node = list.Find(item) ?? throw new ArgumentException("not found", nameof(item));
    list.Remove(node);   // O(1): unlink, no shifting
    list.AddFirst(node); // the same node object is reused
    return string.Join(",", list);
}
```

**`ArraySegment<T>`** is a window into an array without copying; writing through it changes the source array. New code usually takes `Span<T>` instead.

```csharp
// ArraySegment<T> is a view: writes go to the original array.
public static int[] DoubleMiddle(int[] data)
{
    var middle = new ArraySegment<int>(data, 1, data.Length - 2);
    for (var i = 0; i < middle.Count; i++) middle[i] *= 2;
    return data;
}
```

## Queues and stacks

| Type | Order | Main operations |
|---|---|---|
| `Queue<T>` | FIFO: first in, first out | `Enqueue`, `Dequeue`, `TryDequeue`, `Peek` |
| `Stack<T>` | LIFO: last in, first out | `Push`, `Pop`, `TryPop`, `Peek` |
| `PriorityQueue<TElement, TPriority>` | by priority, smallest first | `Enqueue(e, p)`, `Dequeue`, `TryDequeue(out e, out p)` |

A queue gives breadth-first search — the shortest path in steps:

```csharp
// Queue<T> gives breadth-first order: the shortest path in steps on an unweighted graph.
public static int Steps(Dictionary<string, string[]> graph, string from, string to)
{
    var queue = new Queue<(string Node, int Depth)>();
    var seen = new HashSet<string> { from };
    queue.Enqueue((from, 0));
    while (queue.TryDequeue(out var current))
    {
        if (current.Node == to) return current.Depth;
        foreach (var next in graph.GetValueOrDefault(current.Node, []))
            if (seen.Add(next)) queue.Enqueue((next, current.Depth + 1));
    }
    return -1;
}
```

A stack checks brackets: the last opened one must close first.

```csharp
// Stack<T>: the last opened bracket must be closed first.
public static bool Balanced(string text)
{
    var stack = new Stack<char>();
    foreach (var c in text)
    {
        switch (c)
        {
            case '(' or '[' or '{': stack.Push(c); break;
            case ')' when !stack.TryPop(out var o) || o != '(': return false;
            case ']' when !stack.TryPop(out var o) || o != '[': return false;
            case '}' when !stack.TryPop(out var o) || o != '{': return false;
        }
    }
    return stack.Count == 0;
}
```

`PriorityQueue` is a min-heap: `Dequeue` returns the item with the smallest priority. For "largest first", pass an inverted comparer:

```csharp
// PriorityQueue is a min-heap: Dequeue returns the smallest priority first.
public static List<string> ByPriority(IEnumerable<(string Task, int Priority)> tasks)
{
    var queue = new PriorityQueue<string, int>(tasks);
    var order = new List<string>();
    while (queue.TryDequeue(out var task, out _)) order.Add(task);
    return order;
}

// Max-heap: invert the comparer.
public static List<int> Descending(IEnumerable<int> values)
{
    var queue = new PriorityQueue<int, int>(Comparer<int>.Create((a, b) => b.CompareTo(a)));
    foreach (var v in values) queue.Enqueue(v, v);
    var result = new List<int>();
    while (queue.Count > 0) result.Add(queue.Dequeue());
    return result;
}
```

`PriorityQueue` does not implement `IEnumerable<T>` in priority order: the `UnorderedItems` property returns items in heap-array order.

## Dictionaries

| Type | Key order | Lookup | When |
|---|---|---|---|
| `Dictionary<TKey, TValue>` | not guaranteed | O(1) | by default |
| `SortedDictionary<TKey, TValue>` | ascending | O(log n) | key order is needed, many insertions |
| `SortedList<TKey, TValue>` | ascending, with an index | O(log n) | order is needed, data barely changes, memory matters |
| `OrderedDictionary<TKey, TValue>` | insertion order, with an index | O(1) | insertion order matters (.NET 9+) |
| `ILookup<TKey, TElement>` | order of appearance | O(1) | one key → many values, read-only |

Counting words — one hash-table access per word:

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

Sorted dictionaries:

```csharp
// SortedDictionary (red-black tree) and SortedList (two sorted arrays) keep keys ordered.
public static (string Tree, string Arrays) SortedViews(IEnumerable<KeyValuePair<int, string>> pairs)
{
    var tree = new SortedDictionary<int, string>();
    var arrays = new SortedList<int, string>();
    foreach (var (k, v) in pairs) { tree[k] = v; arrays[k] = v; }
    // Only SortedList has an index: the k-th key in O(1).
    return (string.Join(",", tree.Keys), $"{arrays.GetKeyAtIndex(0)}..{arrays.GetKeyAtIndex(arrays.Count - 1)}");
}
```

`OrderedDictionary<TKey, TValue>` remembers insertion order and gives access by position. Note: the `steps[...]` indexer is by **key**, by position it is `GetAt`:

```csharp
// OrderedDictionary<TKey, TValue> (.NET 9+): hash lookup and insertion order with an index.
public static string Ordered()
{
    var steps = new OrderedDictionary<string, int> { ["build"] = 3, ["test"] = 5 };
    steps.Insert(0, "restore", 1);       // insert by position
    steps["test"] = 6;                   // update keeps the position
    var (key, value) = steps.GetAt(2);   // by index, not by key
    return $"{string.Join(",", steps.Keys)} | [2]={key}:{value} | IndexOf(build)={steps.IndexOf("build")}";
}
```

Result: `restore,build,test | [2]=test:6 | IndexOf(build)=1`.

`ToLookup` groups once; a missing key gives an empty sequence, not an exception:

```csharp
// ILookup: one key -> many values; a missing key gives an empty sequence, not an exception.
public static (int Words, int Missing) ByFirstLetter(string[] words)
{
    var byLetter = words.ToLookup(w => char.ToLowerInvariant(w[0]));
    return (byLetter['a'].Count(), byLetter['z'].Count());
}
```

## Sets

| Type | Order | When |
|---|---|---|
| `HashSet<T>` | not guaranteed | uniqueness, fast `Contains`, set operations |
| `SortedSet<T>` | ascending | unique and ordered, ranges, `Min`/`Max` |
| `BitArray` | by index | a set of numbers `0..n` or flags: one bit per item |

Set operations change the object they are called on:

```csharp
// Set algebra in place: the receiver changes, the argument is any IEnumerable<T>.
public static (string Both, string OnlyA, bool Subset) Compare(int[] a, int[] b)
{
    var both = new HashSet<int>(a);
    both.IntersectWith(b);
    var onlyA = new HashSet<int>(a);
    onlyA.ExceptWith(b);
    return (string.Join(",", both.Order()), string.Join(",", onlyA.Order()), both.IsSubsetOf(a));
}
```

`HashSet<T>.Add` returns `false` if the item is already there — handy for deduplication ([exercise 1](exercises.en.md)).

`BitArray` — the sieve of Eratosthenes: one bit per number.

```csharp
// BitArray: one bit per flag. A sieve of Eratosthenes for n numbers needs n bits.
public static List<int> Primes(int max)
{
    var composite = new BitArray(max + 1);
    var primes = new List<int>();
    for (var i = 2; i <= max; i++)
    {
        if (composite[i]) continue;
        primes.Add(i);
        for (long j = (long)i * i; j <= max; j += i) composite[(int)j] = true;
    }
    return primes;
}
```

## ObjectModel: custom collections and notifications

- **`Collection<T>`** is a base class for your own collection: override `InsertItem`, `SetItem`, `RemoveItem`, `ClearItems` — and every way of changing it goes through your check.
- **`ObservableCollection<T>`** raises `CollectionChanged` on every change: data binding in WPF, MAUI, Avalonia.
- **`KeyedCollection<TKey, TItem>`** is a list with an index by a key taken from the item itself.
- **`ReadOnlyCollection<T>`, `ReadOnlyDictionary<TKey, TValue>`, `ReadOnlySet<T>`** (.NET 9+) are read-only wrappers over a mutable collection.

```csharp
// Collection<T> is a base class with hooks: every Add/Insert/indexer set goes through InsertItem/SetItem.
public sealed class Tags : Collection<string>
{
    protected override void InsertItem(int index, string item) =>
        base.InsertItem(index, Normalize(item));

    protected override void SetItem(int index, string item) =>
        base.SetItem(index, Normalize(item));

    private static string Normalize(string tag) =>
        string.IsNullOrWhiteSpace(tag) ? throw new ArgumentException("empty tag") : tag.Trim().ToLowerInvariant();
}
```

A read-only wrapper is a **view**, not a copy: it sees changes of the source.

```csharp
// A read-only wrapper is a view: it sees later changes of the source.
// A frozen or immutable copy does not.
public static (int View, int Copy) ViewVersusCopy()
{
    var source = new List<int> { 1, 2 };
    ReadOnlyCollection<int> view = source.AsReadOnly();
    IReadOnlyList<int> copy = [.. source];
    source.Add(3);
    return (view.Count, copy.Count);
}
```

`ViewVersusCopy()` returns `(3, 2)`.

## Immutable collections

`System.Collections.Immutable` contains collections that cannot be changed after creation. A "change" returns a new collection, the old one stays as it was:

```csharp
// Every "change" returns a new collection; the old version stays valid and shares nodes.
public static (int V1, int V2, int V3) Versions()
{
    var v1 = ImmutableList.Create(1, 2, 3);
    var v2 = v1.Add(4);
    var v3 = v2.RemoveAt(0);
    return (v1.Count, v2.Count, v3.Count);
}
```

Result: `(3, 4, 3)`. The main types:

| Type | Structure | When |
|---|---|---|
| `ImmutableArray<T>` | a struct wrapping an array | read often, change rarely; the fastest access |
| `ImmutableList<T>` | a balanced tree | frequent "changes" of large lists |
| `ImmutableDictionary`, `ImmutableHashSet` | a tree of hash buckets | a dictionary or set snapshot |
| `ImmutableSortedDictionary`, `ImmutableSortedSet` | a balanced tree | the same with key order |
| `ImmutableQueue`, `ImmutableStack` | linked nodes | immutable FIFO and LIFO |

## Frozen collections

`FrozenDictionary<TKey, TValue>` and `FrozenSet<T>` (.NET 8+) are read-only collections optimized for lookups. Creation is more expensive than for `Dictionary`, lookups are faster. Use them for data built once at startup and read for the whole lifetime of the process:

```csharp
// Built once at startup, read millions of times: creation is slower, lookups are faster.
private static readonly FrozenDictionary<string, string> s_mime = new Dictionary<string, string>
{
    [".html"] = "text/html",
    [".css"] = "text/css",
    [".js"] = "text/javascript",
    [".png"] = "image/png",
    [".svg"] = "image/svg+xml",
}.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

public static string MimeType(string fileName) =>
    s_mime.GetValueOrDefault(Path.GetExtension(fileName), "application/octet-stream");
```

## Thread-safe collections

| Type | What it is |
|---|---|
| `ConcurrentDictionary<TKey, TValue>` | a dictionary for several threads; atomic `GetOrAdd`, `AddOrUpdate`, `TryRemove` |
| `ConcurrentQueue<T>` | a lock-free FIFO |
| `ConcurrentStack<T>` | a lock-free LIFO |
| `ConcurrentBag<T>` | an unordered "bag": fastest when a thread adds and takes its own items |
| `BlockingCollection<T>` | a producer–consumer wrapper: bounded capacity, blocking `Add`/`Take` |

A plain `Dictionary` or `List` written from several threads can corrupt its internal state. More on concurrency in [module 18](../18-concurrency/basics.en.md).

## Non-generic collections

`ArrayList`, `Hashtable`, `Queue`, `Stack`, `SortedList` from `System.Collections` store `object`: value types are boxed, there is no type checking. New code replaces them with generic counterparts. From this set, still useful are:

- `BitArray` — a compact set of bits;
- `NameValueCollection` — several values per key, case-insensitive (query strings, headers);
- `BitVector32` — 32 bits in a struct with named sections.

```csharp
// Hashtable stores object: value types are boxed, a missing key returns null instead of throwing.
public static (object? Missing, bool Boxed) HashtableBehaviour()
{
    var table = new Hashtable { ["port"] = 8080 };
    return (table["host"], table["port"] is int);
}
```

`Hashtable` returns `null` for a missing key, while `Dictionary` throws `KeyNotFoundException`.

## Choosing a collection

```mermaid
flowchart TD
    A[Need a collection] --> B{Several threads write?}
    B -- yes --> C[Concurrent* or Channel]
    B -- no --> D{Data changes after creation?}
    D -- no --> E{Only lookups by key?}
    E -- yes --> F[FrozenDictionary / FrozenSet]
    E -- no --> G[ImmutableArray]
    D -- yes --> H{Lookups by key?}
    H -- yes --> I{Order needed?}
    I -- no --> J[Dictionary / HashSet]
    I -- insertion order --> K[OrderedDictionary]
    I -- by key --> L[SortedDictionary / SortedSet]
    H -- no --> M{Processing order?}
    M -- FIFO --> N[Queue]
    M -- LIFO --> O[Stack]
    M -- by priority --> P[PriorityQueue]
    M -- by index --> Q[List / array]
```

## Beginner mistakes

- ❌ `List.Contains` in a loop for uniqueness → ✅ `HashSet<T>`: O(1) instead of O(n) per check.
- ❌ `LinkedList<T>` "because insertion is O(1)" → ✅ `List<T>` is almost always faster: finding the node is still O(n), and nodes are scattered in memory.
- ❌ Expecting `Dictionary` and `HashSet` to keep insertion order → ✅ `OrderedDictionary` or a separate `List`.
- ❌ Treating the `OrderedDictionary<int, T>` indexer as a position → ✅ it looks up by key; position is `GetAt`.
- ❌ `ImmutableList.Add` without assigning the result → ✅ `list = list.Add(x)`.
- ❌ `List<T>` or `Dictionary` from several threads → ✅ `Concurrent*` or a lock.
- ❌ `ArrayList` and `Hashtable` in new code → ✅ `List<T>` and `Dictionary<TKey, TValue>`.

## Related materials

- Next: [advanced level](advanced.en.md) — scenarios and recipes for each collection
- Collections and generics basics: [06 · Collections and generics](../06-collections-and-generics/overview.en.md)
- Querying collections: [07 · LINQ](../07-linq/overview.en.md)
- Thread-safe collections and channels: [18 · Concurrency](../18-concurrency/overview.en.md)
- Language-agnostic data structures: [stacks, queues, hash tables](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md), [heaps and priority queues](../../../algorithms/modules/07-heaps-and-priority-queues/overview.en.md)

## Sources

- [Collections and data structures (.NET)](https://learn.microsoft.com/dotnet/standard/collections/)
- [Selecting a collection class](https://learn.microsoft.com/dotnet/standard/collections/selecting-a-collection-class)
- [System.Collections.Generic namespace](https://learn.microsoft.com/dotnet/api/system.collections.generic)
- [System.Collections.Immutable namespace](https://learn.microsoft.com/dotnet/api/system.collections.immutable)
- [System.Collections.Frozen namespace](https://learn.microsoft.com/dotnet/api/system.collections.frozen)
- [Thread-safe collections](https://learn.microsoft.com/dotnet/standard/collections/thread-safe/)
