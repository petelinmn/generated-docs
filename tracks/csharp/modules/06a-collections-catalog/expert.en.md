---
title: ".NET collections catalog: expert"
lang: en
track: csharp
kind: module
doc: expert
slug: 06a-collections-catalog
part: 1
tags: [collections, hash-table, red-black-tree, binary-heap, ring-buffer, immutable-collections, frozen-collections, concurrent-collections, collections-marshal]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# .NET collections catalog: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [advanced level](advanced.en.md). This level covers how each collection works inside, a full reference of interfaces and features, gotchas with real output and interview questions.

> Private fields (`_buckets`, `_head` and so on) are implementation details of .NET 11. They are read by reflection in [Ex10_Internals.cs](code/Examples/Ex10_Internals.cs) and checked by the `InternalsTests` tests; another runtime version may differ. Production code must not rely on them.

## Under the hood

### Array and `List<T>`

`List<T>` is an array `_items`, a counter `_size` and a version number `_version`. On overflow it creates an array twice as large and copies the items: capacity grows 0 → 4 → 8 → 16 → 32 → 64 ([module 06](../06-collections-and-generics/advanced.en.md)). So `Add` is amortized O(1): there are O(n) copies in total for n additions. `Insert(0, x)` and `RemoveAt(0)` shift the whole tail with `Array.Copy` — O(n).

`_version` increases on every change. The enumerator remembers the version at creation and checks it on each `MoveNext`: that is where the "Collection was modified" exception comes from.

The `List<T>.Enumerator` enumerator is a struct. `foreach` over a variable of type `List<T>` does not allocate; through `IEnumerable<T>` the enumerator is boxed on the heap ([gotcha](#enumerating-through-an-interface-allocates)).

### `Dictionary<TKey, TValue>` and `HashSet<T>`

A hash table with chaining built on arrays — without a separate object per item:

```mermaid
flowchart LR
    subgraph buckets["_buckets: int[]"]
        b0["0: 0"]
        b1["1: 3"]
        b2["2: 2"]
    end
    subgraph entries["_entries: Entry[]"]
        e0["0: hash, next=-1, key a, value"]
        e1["1: hash, next=-1, key b, value"]
        e2["2: hash, next=0, key c, value"]
    end
    b1 --> e2
    e2 --> e0
    b2 --> e1
```

- `_buckets[i]` stores **the entry index plus 1** (0 means an empty bucket) of the first entry of the chain.
- `_entries` is a dense array of entries `Entry { uint hashCode; int next; TKey key; TValue value; }`; `next` is the index of the next entry in the same bucket.
- The bucket index is `hashCode % _buckets.Length`. The division is sped up: a 64-bit process stores `_fastModMultiplier`, and the remainder is computed with multiplication.
- The table size is a prime: 3, 7, 17, 37, 89, 197, 431, … (the `Prime_bucket_sizes` test). On growth it takes a prime at least twice the size, and all entries are redistributed over the new buckets.
- A removed entry goes to the free list (`_freeList`, `_freeCount`); the next addition takes it. So enumeration order is the order in `_entries`, not insertion order: `{a, b, c}`, remove `a`, add `d` → `d,b,c` (the `Free_slot_is_reused` test).
- `Remove` and `Clear` do not change `_version` (since .NET Core 3.0): you may remove during `foreach`, but not add ([gotcha](#removing-in-foreach-over-a-dictionary-is-allowed)).

`HashSet<T>` is built the same way, only the entry has no value.

**Protection against hash attacks.** `string.GetHashCode()` is randomized: the value changes from run to run (in our two runs the hash of `"abc"` was `1552369725` and `-20873691`). But for a dictionary with string keys and the default comparer .NET substitutes the internal `NonRandomizedStringEqualityComparer` (the `Misc` test): it is faster because the hash is not randomized. The public `Comparer` property still returns the ordinary comparer.

When the collision chain gets long, the dictionary switches to a randomized comparer and rebuilds the table with new hashes. Verified: we picked through reflection keys whose non-randomized hashes fall into one bucket; with 101 such keys the internal comparer was still `NonRandomizedStringEqualityComparer+OrdinalComparer`, and after the 102nd key (more than 100 steps along the chain) it became `RandomizedStringEqualityComparer+OrdinalComparer`. The public `Comparer` did not change.

### `OrderedDictionary<TKey, TValue>`

It appeared in .NET 9. The structure is like `Dictionary` (`_buckets`, `_entries`, `_fastModMultiplier`), but the entries are always kept **dense and in order**: removal shifts the tail of `_entries` and fixes the indices in the chains. Hence O(1) access by position (`GetAt`, `SetAt`) and O(n) removal and insertion in the middle.

### `Queue<T>` and `Stack<T>`

`Stack<T>` is an array `_array` and `_size`, the top is the last item. `Queue<T>` is a **ring buffer**: `_array`, `_head`, `_tail`, `_size`. The indices move forward and wrap from the end of the array to its start:

```csharp
// Queue<T> is a ring buffer: _head and _tail move forward and wrap around the array.
public static (int Head, int Tail, int Capacity) QueueRing()
{
    var queue = new Queue<int>(4);
    foreach (var i in new[] { 1, 2, 3, 4 }) queue.Enqueue(i);
    queue.Dequeue();
    queue.Dequeue();
    queue.Enqueue(5); // goes to slot 0: no shifting, no growth
    return ((int)Field(queue, "_head")!, (int)Field(queue, "_tail")!, ((int[])Field(queue, "_array")!).Length);
}
```

After four `Enqueue`, two `Dequeue` and one more `Enqueue` in a queue of capacity 4: `_head = 2`, `_tail = 1`, the array still has 4 slots — nothing was shifted. Growth (doubling) copies the items into a new array in order, starting from `_head`.

### `LinkedList<T>`

A doubly linked **circular** list: `LinkedList<T>` stores only `head`, and `head.prev` is the last node (the `Misc` test). A `LinkedListNode<T>` node has the fields `list`, `next`, `prev`, `item`. The `Next` and `Previous` properties return `null` at the ends, although the list is closed inside. The `list` field prevents inserting a node into another list.

The price is a separate object per item (an object header, 3 references and the item itself: about 48 bytes on a 64-bit platform for `int`) and cache misses during enumeration. So even for insertions in the middle `List<T>` is often faster until n gets really large.

### `PriorityQueue<TElement, TPriority>`

A **4-ary** min-heap in the `_nodes` array of `(TElement, TPriority)` pairs: node `i` has children `4i+1 … 4i+4`, and its parent is `(i−1)/4`. A wide heap is shallower (log₄ n levels), so `Dequeue` does fewer swaps, and the children are compared in adjacent memory cells.

```csharp
// PriorityQueue keeps a 4-ary heap in an array. With a binary heap the order below would be a,b,d,e,c,f.
public static string HeapArray()
{
    var queue = new PriorityQueue<string, int>();
    foreach (var (e, p) in new[] { ("e", 5), ("a", 1), ("d", 4), ("b", 2), ("c", 3), ("f", 6) })
        queue.Enqueue(e, p);
    return string.Join(",", queue.UnorderedItems.Select(x => x.Element));
}
```

`UnorderedItems` shows the array as is: `a,e,d,b,c,f`. A binary heap would give `a,b,d,e,c,f`: there `b` would bubble up above `e`, while in the 4-ary heap the parent of `b` (index 3) is the root.

The constructor from a sequence (and `EnqueueRange` into an empty queue) builds the heap in O(n) (heapify), not in O(n log n).

### Trees: `SortedSet<T>`, `SortedDictionary<TKey, TValue>`

`SortedSet<T>` is a **red-black tree**: a node `Node { Item, Left, Right, Color }`. The height is at most 2·log₂(n+1), so lookup, insertion and removal are O(log n). `SortedDictionary` keeps in its `_set` field an internal `TreeSet<KeyValuePair<TKey, TValue>>` (derived from `SortedSet`) that compares pairs by key only.

`GetViewBetween` returns a view object over the same tree with bounds — in O(log n). `Min`, `Max`, `Contains` of a view are O(log n) too, but `Count` walks the range: 100 `Count` calls on a view of a million items took 861 ms.

### `SortedList<TKey, TValue>`

Two parallel arrays `keys[]` and `values[]` sorted by key. Lookup is a binary search (`Array.BinarySearch`), insertion shifts the tail of both arrays. It needs less memory than a tree and enumerates faster, but insertion at a random position is O(n).

### Immutable collections

Immutable collections **share structure** (structural sharing): a new version reuses almost the whole tree of the old one and recreates only the path from the root to the changed node — O(log n) new nodes.

| Type | Inside |
|---|---|
| `ImmutableArray<T>` | a struct the size of one reference — a wrapper over `T[]`; any change copies the array |
| `ImmutableList<T>` | an AVL tree: a node has `_key`, `_left`, `_right`, `_height` (byte), `_count`, `_frozen`; indexing descends by `_count` |
| `ImmutableDictionary`, `ImmutableHashSet` | an AVL tree `SortedInt32KeyNode` by hash code; collisions are a small list in the node |
| `ImmutableSortedSet`, `ImmutableSortedDictionary` | an AVL tree by comparer |
| `ImmutableStack<T>` | a singly linked list `_head`, `_tail`: `Push` is a new node in O(1) |
| `ImmutableQueue<T>` | two stacks `_forwards` and `_backwards`: `Enqueue` pushes onto `_backwards`; when `_forwards` is exhausted, `Dequeue` reverses `_backwards` into a new `_forwards` (amortized O(1)) |

The builder needs the `_frozen` flag: it may change the nodes it created in place until `ToImmutable()` is called, after which the nodes are "frozen". That is why a builder is faster than a chain of `Add` calls.

`ImmutableArray<T>` is a struct, and `default(ImmutableArray<T>)` holds `null` instead of an array ([gotcha](#defaultimmutablearrayt)).

### Frozen collections

`ToFrozenDictionary` and `ToFrozenSet` analyse all keys and choose an implementation. The concrete types obtained in .NET 11 ([Ex07_Frozen.cs](code/Examples/Ex07_Frozen.cs), `Strategy`):

| Keys | Implementation | Idea |
|---|---|---|
| `"a"`, `"bb"`, `"ccc"` | `LengthBucketsFrozenDictionary` | a bucket by string length, a linear scan inside |
| `"key0"` … `"key99"` | `OrdinalStringFrozenDictionary_RightJustifiedSubstring` | the hash is computed only over the distinguishing end of the string |
| `"k000xyz"`, `"k001xyz"`, … | `OrdinalStringFrozenDictionary_LeftJustifiedSubstring` | the hash over a substring from the start |
| `0 … 999` | `DenseIntegralFrozenDictionary+WithFullValues` | the key is directly an array index |
| `1, 2, 3` or `0, 7, 14, …` | `DenseIntegralFrozenDictionary+WithOptionalValues` | an array by index with gaps |
| `i * 1000003` | `Int32FrozenDictionary` | a hash table without comparer calls |
| 2 `Guid`s | `SmallValueTypeComparableFrozenDictionary` | a small sorted array |
| 100 `Guid`s | `ValueTypeDefaultComparerFrozenDictionary` | a hash table with `EqualityComparer<T>.Default` |

The hash table of a frozen collection picks its size so that there are few collisions and stores entries densely, without free lists or versions. Hence fast reads and slow creation.

### `ConcurrentDictionary<TKey, TValue>`

A table of buckets, each one a singly linked list of immutable nodes `Node { key, value, hashcode, next }`. Everything lives in the `_tables` object: `_buckets` (37 at creation), `_locks` — by default one lock per processor (`Environment.ProcessorCount`, the `Concurrent_dictionary_locks_per_cpu` test) — and `_countPerLock`.

- **Reads** take no locks: they read `volatile` references to nodes.
- **Writes** take one lock — the one responsible for the bucket (`bucket % locks.Length`).
- **Growth** takes all locks and builds new `_tables`.
- `Count` and `IsEmpty` sum `_countPerLock` under all locks.

If a value cannot be written atomically (a large struct), replacing the value of an existing key creates a new node — so a lock-free read never sees "half" of a write. References and small primitives are written into the old node.

### Other thread-safe collections

| Type | Inside |
|---|---|
| `ConcurrentQueue<T>` | a linked list of ring-buffer segments; the first segment has 32 slots, the next ones twice as many (after 100 items the tail segment has 128 slots); lock-free, on `Interlocked` |
| `ConcurrentStack<T>` | a lock-free singly linked list (CAS on the head); a node per `Push` |
| `ConcurrentBag<T>` | `ThreadLocal` with a work-stealing queue per thread; a thread takes its own items from the end (LIFO) and steals others' from the start |
| `BlockingCollection<T>` | a wrapper over `IProducerConsumerCollection<T>` (`ConcurrentQueue<T>` by default) and two semaphores — for occupied and free slots |

### Non-generic collections

`ArrayList` is `object[] _items`, like `List<object>`. `Hashtable` uses open addressing with double hashing: a `Bucket[]` array (3 buckets at creation), load factor 0.72. Value types are boxed. `BitArray` in .NET 11 stores bits in a `byte[]` rounded up to 4 bytes: 100 bits take 16 bytes (the `Misc` test).

## Reference

### Interfaces

| Interface | What it adds | Implemented by |
|---|---|---|
| `IEnumerable<T>` | `GetEnumerator()` | all |
| `IReadOnlyCollection<T>` | `Count` | all generic ones |
| `ICollection<T>` | `Add`, `Remove`, `Clear`, `Contains`, `CopyTo`, `IsReadOnly` | mutable ones, except `Queue`, `Stack`, `PriorityQueue` |
| `IReadOnlyList<T>` | a read indexer | `T[]`, `List`, `ImmutableArray`, `ImmutableList`, `ReadOnlyCollection`, `Collection` |
| `IList<T>` | indexer, `Insert`, `RemoveAt`, `IndexOf` | `T[]` (with `NotSupportedException` on resizing), `List`, `Collection` |
| `IReadOnlyDictionary<TKey, TValue>` | `TryGetValue`, `ContainsKey`, `Keys`, `Values` | all dictionaries |
| `IDictionary<TKey, TValue>` | `Add`, `Remove`, a write indexer | mutable dictionaries |
| `IReadOnlySet<T>` (.NET 5) | `Contains`, `IsSubsetOf` and so on | `HashSet`, `SortedSet`, `ImmutableHashSet`, `FrozenSet`, `ReadOnlySet` |
| `ISet<T>` | `Add` → `bool`, `UnionWith`, `IntersectWith`, `ExceptWith`, `SymmetricExceptWith` | `HashSet`, `SortedSet` |
| `IProducerConsumerCollection<T>` | `TryAdd`, `TryTake` | `ConcurrentQueue`, `ConcurrentStack`, `ConcurrentBag` |
| `IImmutableList<T>` and others | methods returning a new version | immutable collections |

### All collections

| Collection | Namespace | Since | Enumeration order | `null` as a key or item |
|---|---|---|---|---|
| `List<T>` | `System.Collections.Generic` | .NET Framework 2.0 | by index | yes |
| `LinkedList<T>` | same | 2.0 | from `First` to `Last` | yes |
| `Queue<T>`, `Stack<T>` | same | 2.0 | FIFO / LIFO | yes |
| `PriorityQueue<E, P>` | same | .NET 6 | undefined (`UnorderedItems`) | item — yes |
| `Dictionary<K, V>` | same | 2.0 | not guaranteed | key — no |
| `HashSet<T>` | same | 3.5 | not guaranteed | yes |
| `OrderedDictionary<K, V>` | same | .NET 9 | insertion order | key — no |
| `SortedDictionary<K, V>`, `SortedList<K, V>` | same | 2.0 | by key | key — no |
| `SortedSet<T>` | same | 4.0 | by comparer | yes, if the comparer handles it |
| `Collection<T>`, `ReadOnlyCollection<T>`, `KeyedCollection<K, T>` | `System.Collections.ObjectModel` | 2.0 | by index | yes |
| `ObservableCollection<T>` | same | 3.0 / .NET Core 1.0 | by index | yes |
| `ReadOnlyDictionary<K, V>` | same | 4.5 | as the wrapped one | — |
| `ReadOnlySet<T>` | same | .NET 9 | as the wrapped one | — |
| `ImmutableArray<T>`, `ImmutableList<T>`, `ImmutableStack<T>`, `ImmutableQueue<T>` | `System.Collections.Immutable` | 4.5 (NuGet), part of .NET Core | in order | yes |
| `ImmutableDictionary<K, V>`, `ImmutableHashSet<T>` | same | same | not guaranteed | key — no |
| `ImmutableSortedDictionary<K, V>`, `ImmutableSortedSet<T>` | same | same | by comparer | key — no |
| `FrozenDictionary<K, V>`, `FrozenSet<T>` | `System.Collections.Frozen` | .NET 8 | not guaranteed | key — no |
| `ConcurrentDictionary<K, V>` | `System.Collections.Concurrent` | 4.0 | not guaranteed, not a snapshot | key — no |
| `ConcurrentQueue<T>`, `ConcurrentStack<T>` | same | 4.0 | FIFO / LIFO, a snapshot | yes |
| `ConcurrentBag<T>` | same | 4.0 | not guaranteed, a snapshot | yes |
| `BlockingCollection<T>` | same | 4.0 | as the wrapped one | yes |
| `ArrayList`, `Hashtable`, `Queue`, `Stack`, `SortedList` | `System.Collections` | 1.0 | as the generic ones | `Hashtable`: key — no |
| `BitArray` | same | 1.0 | by index | — |
| `NameValueCollection`, `StringCollection`, `StringDictionary`, `HybridDictionary`, `ListDictionary`, `OrderedDictionary`, `BitVector32` | `System.Collections.Specialized` | 1.0 | varies | varies |

### Constructors and settings

| Parameter | Where | Default |
|---|---|---|
| `capacity` | `List`, `Dictionary`, `HashSet`, `Queue`, `Stack`, `PriorityQueue`, `SortedList`, `OrderedDictionary` | 0 — the array is allocated on the first addition |
| `IEqualityComparer<T>` | hash collections, `ConcurrentDictionary`, `ImmutableDictionary`, `ToFrozen*` | `EqualityComparer<T>.Default` |
| `IComparer<T>` | `Sorted*`, `PriorityQueue`, `ImmutableSorted*` | `Comparer<T>.Default` |
| `concurrencyLevel` | `ConcurrentDictionary` | `Environment.ProcessorCount` |
| `boundedCapacity` | `BlockingCollection` | unbounded |
| `EnsureCapacity(n)` | `List`, `Dictionary`, `HashSet`, `Queue`, `Stack`, `PriorityQueue` | — |
| `TrimExcess()` | the same, plus `SortedList` | `List`, `Queue`, `Stack`, `PriorityQueue`, `SortedList` shrink the array if it is less than 90 % full; `Dictionary`, `HashSet` rebuild the table for `Count` |

### Collection expressions

| Target type | `[1, 2, 3]` creates |
|---|---|
| `T[]`, `List<T>`, `Span<T>`, `ReadOnlySpan<T>` | the corresponding type |
| `IEnumerable<T>`, `IReadOnlyCollection<T>`, `IReadOnlyList<T>` | a hidden read-only type (`<>z__ReadOnlyArray`) |
| `ICollection<T>`, `IList<T>` | `List<T>` |
| `HashSet<T>`, `SortedSet<T>` | through `Add` (the type has `Add` and `IEnumerable`) |
| `ImmutableArray<T>`, `ImmutableList<T>`, `ImmutableHashSet<T>`, `FrozenSet<T>` | through `[CollectionBuilder]` |
| `ISet<T>` | error CS9174: the interface is not supported |
| `Queue<T>`, `Stack<T>`, `LinkedList<T>` | an error: the type has no `Add` |

Dictionary expressions `["a": 1]` are not supported in C# 15 (a syntax error). A dictionary is initialized with `new() { ["a"] = 1 }`.

## Gotchas

### A mutated key is lost

```csharp
var points = new HashSet<Point>();
var p = new Point { X = 1 };
points.Add(p);
p.X = 2;                                 // the hash code changes, the bucket does not
Console.WriteLine(points.Contains(p));   // False
Console.WriteLine(points.Count);         // 1

class Point { public int X; public override bool Equals(object? o) => o is Point p && p.X == X; public override int GetHashCode() => X; }
```

Output: `False`, `1`. The item sits in the bucket computed from the old hash; the lookup goes to the bucket of the new hash. You cannot remove it with `Remove(p)` either. Keys of hash collections must be immutable — a `record` with `init` properties, `string`, numbers.

### Removing in `foreach` over a dictionary is allowed

```csharp
var dict = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2, ["c"] = 3 };
foreach (var k in dict.Keys)
    if (k != "b") dict.Remove(k);        // allowed since .NET Core 3.0
Console.WriteLine(string.Join(",", dict.Keys));
foreach (var k in dict.Keys) dict["x"] = 0;
```

Output: `b`, then `InvalidOperationException: Collection was modified; enumeration operation may not execute.` `Remove` does not change the dictionary version, while writing a new key does. In `List<T>`, `HashSet<T>` and other collections, removal inside `foreach` still throws.

### `default(ImmutableArray<T>)`

```csharp
ImmutableArray<int> numbers = default;
Console.WriteLine(numbers.IsDefault);   // True
Console.WriteLine(numbers.Length);      // NullReferenceException
```

A struct cannot be `null`, but the array field inside it can. An uninitialized class field of type `ImmutableArray<T>` holds exactly this value. Check `IsDefault` or `IsDefaultOrEmpty`, and initialize with `[]` or `ImmutableArray<T>.Empty`.

### The result of an immutable collection is discarded

```csharp
var list = ImmutableList<int>.Empty;
list.Add(1);                             // the result is thrown away
Console.WriteLine(list.Count);           // 0
```

`Add` returns a new collection. The analyzer does not always warn: write `list = list.Add(1)`.

### Copying a stack reverses the order

```csharp
var source = new Stack<int>([1, 2, 3]);
var copy = new Stack<int>(source);
Console.WriteLine($"{source.Peek()} {copy.Peek()}");   // 3 1
```

The constructor pushes items in enumeration order, and a stack is enumerated from the top (3, 2, 1). A copy with the same order: `new Stack<int>(source.Reverse())`.

### Changing an `ObservableCollection` in a handler

```csharp
var items = new ObservableCollection<int> { 1 };
items.CollectionChanged += (_, _) => { if (items.Count < 3) items.Add(items.Count + 1); };
items.Add(2);
Console.WriteLine(items.Count);          // 3: one subscriber may change the collection

items.CollectionChanged += (_, _) => { };
items.RemoveAt(0);                       // count 2 < 3: the first handler tries to Add
```

Output: `3`, then `InvalidOperationException: Cannot change ObservableCollection during a CollectionChanged event.` With one subscriber a reentrant change is allowed, with two it is not: the second subscriber would get an event about a state that no longer exists.

### The `OrderedDictionary<int, TValue>` indexer is by key

```csharp
var od = new OrderedDictionary<int, string> { [10] = "ten", [0] = "zero" };
Console.WriteLine(od[0]);                // zero — by key, not by position
Console.WriteLine(od.GetAt(0));          // [10, ten]
Console.WriteLine(od.IndexOf(0));        // 1
```

The indexer always takes a key. By position, use only `GetAt`, `SetAt`, `RemoveAt`.

### A node belongs to one list

```csharp
var a = new LinkedList<int>([1, 2]);
var b = new LinkedList<int>();
b.AddLast(a.First!);
```

`InvalidOperationException: The LinkedList node already belongs to a LinkedList.` Remove the node from the old list first (`a.Remove(node)`), or add the value: `b.AddLast(a.First!.Value)`.

### A `SortedSet` view is live and bounded

```csharp
var set = new SortedSet<int> { 1, 5, 10 };
var view = set.GetViewBetween(4, 12);
set.Add(7);
Console.WriteLine(string.Join(",", view));   // 5,7,10
view.Add(20);                                // ArgumentOutOfRangeException
```

### Alternate lookup and a custom comparer

```csharp
var dict = new Dictionary<string, int>(new MyComparer()) { ["a"] = 1 };
Console.WriteLine(dict.TryGetAlternateLookup<ReadOnlySpan<char>>(out _));   // False
dict.GetAlternateLookup<ReadOnlySpan<char>>();

class MyComparer : IEqualityComparer<string>
{
    public bool Equals(string? x, string? y) => string.Equals(x, y);
    public int GetHashCode(string s) => s.GetHashCode();
}
```

`False`, then `InvalidOperationException: The collection's comparer does not support the requested operation.` Your comparer must also implement `IAlternateEqualityComparer<ReadOnlySpan<char>, string>`.

### Enumerating through an interface allocates

```csharp
var list = new List<int>(Enumerable.Range(0, 100));
static long Sum(IEnumerable<int> xs) { long s = 0; foreach (var x in xs) s += x; return s; }
static long SumList(List<int> xs) { long s = 0; foreach (var x in xs) s += x; return s; }
```

Measuring `GC.GetAllocatedBytesForCurrentThread()` around the calls: `List<int>: 0 B, IEnumerable<int>: 40 B`. The struct enumerator is boxed. On a hot path accept the concrete type or `ReadOnlySpan<T>`.

### Equal priorities come out of order

```csharp
var queue = new PriorityQueue<string, int>();
foreach (var e in new[] { "a", "b", "c", "d", "e" }) queue.Enqueue(e, 0);
// dequeued: a,e,d,c,b
```

A heap is not stable. For FIFO among equals use the priority `(priority, sequence)`.

### A read-only view is not a copy

```csharp
var list = new List<int> { 1, 2, 3 };
var view = list.AsReadOnly();
list.Add(4);
Console.WriteLine(view.Count);           // 4
IReadOnlyList<int> ro = list;
((List<int>)ro).Add(5);
Console.WriteLine(list.Count);           // 5
```

`ReadOnlyCollection<T>` sees the changes of the source list. The `IReadOnlyList<T>` interface over a `List<T>` does not protect at all: the type can be cast back.

## Code review checklist

1. **Lookup complexity.** Is there `List.Contains`, `IndexOf`, `Any(x => x == …)` inside a loop? Such places are O(n²); they need `HashSet` or `Dictionary`.
2. **Double lookup.** `ContainsKey` + indexer, `Contains` + `Add`, `ContainsKey` + `Remove` → `TryGetValue`, `HashSet.Add` (returns `bool`), `Remove(key, out value)`.
3. **String comparer.** String keys have an explicit `StringComparer`, and it matches the meaning of the data (identifiers — `Ordinal`, HTTP headers — `OrdinalIgnoreCase`).
4. **Changes during enumeration.** No `Remove`/`Add` inside `foreach` over the same collection → `RemoveAll`, a reverse loop by index, collecting into a new list.
5. **Keys are immutable.** Objects in a `HashSet` and dictionary keys do not change after being added; `Equals` and `GetHashCode` are consistent.
6. **Types in the API.** Public methods return `IReadOnlyList<T>`, `IReadOnlyDictionary` or an immutable collection, not the internal `List<T>`; they accept the most general type they need.
7. **Threads.** A shared mutable collection is protected by a lock or replaced with `Concurrent*`/`Immutable*`; there is no "check, then act" (`ContainsKey` + `TryAdd`) on a `ConcurrentDictionary`; `GetOrAdd` factories have no side effects.

### Review example

The change: a method returns active users without duplicates, in order of first appearance.

```csharp
public static List<string> ActiveUnique(List<string> users, List<string> banned)
{
    var unique = new List<string>();
    foreach (var u in users)
        if (!unique.Contains(u)) unique.Add(u);
    foreach (var u in unique)
        if (banned.Contains(u)) unique.Remove(u);
    return unique;
}
```

Reviewer comments:

- 🔴 **Lines 6–7:** `unique.Remove(u)` inside `foreach (var u in unique)` throws `InvalidOperationException: Collection was modified` at the first banned user. The method does not work.
- 🟠 **Lines 4–5:** `unique.Contains` inside a loop is O(n²). On 20,000 users (15,000 unique) and 2,000 banned ones, the `List.Contains` version (even with removal fixed via `RemoveAll`) took 330 ms, the `HashSet` version 8 ms (Release, our machine).
- 🟠 **Line 7:** `banned.Contains` is a linear search too: the ban list should become a `HashSet`.
- 🟡 **Signature:** the parameters can be `IEnumerable<string>` — the method only enumerates them. It is better to set the string comparer explicitly.

The fixed code:

```csharp
public static List<string> ActiveUnique(IEnumerable<string> users, IEnumerable<string> banned)
{
    var bannedSet = new HashSet<string>(banned, StringComparer.Ordinal);
    var seen = new HashSet<string>(StringComparer.Ordinal);
    var result = new List<string>();
    foreach (var u in users)
        if (!bannedSet.Contains(u) && seen.Add(u)) result.Add(u);
    return result;
}
```

The result matched the slow version (13,000 users, the same order). `seen.Add` both checks and adds — one lookup instead of two. A trap for the reviewer: `List<string> result` is correct here — the order of first appearance is required, and a `HashSet` does not guarantee it.

## Trade-offs and alternatives

| Task | Default choice | When something else |
|---|---|---|
| A sequence | `List<T>` | `T[]` — the size is known and fixed; `ImmutableArray<T>` — hand out without copying; `LinkedList<T>` — only for frequent insertions next to already found nodes and large n |
| Lookup by key | `Dictionary` | `FrozenDictionary` — read-only after startup; `SortedDictionary` — order or ranges are needed; `OrderedDictionary` — insertion order and access by position; `ConcurrentDictionary` — writes from many threads |
| A set | `HashSet` | `SortedSet` — order, `Min`/`Max`, ranges; `BitArray` — a dense range of small integers; `FrozenSet` — read-only |
| A work queue between threads | `Channel<T>` | `BlockingCollection<T>` — synchronous code; `ConcurrentQueue<T>` — no waiting |
| Shared data read by many threads | `Immutable*` or `Frozen*` + swapping the reference | `ReaderWriterLockSlim` over a plain collection — if the data is huge and changes often |
| A small collection (up to ~10) | `List<T>` or an array | for 5 items a linear search is often faster than hashing — check with a measurement ([19 · Performance](../19-performance/overview.en.md)) |

## Interview questions

<details>
<summary>1. Why is <code>List&lt;T&gt;.Add</code> O(1) if the array is sometimes copied entirely?</summary>

Capacity doubles, so n additions copy 1 + 2 + 4 + … + n < 2n items. On average that is O(1) per operation: an amortized estimate. A single `Add` on growth costs O(n).
</details>

<details>
<summary>2. How is <code>Dictionary&lt;TKey, TValue&gt;</code> built and why is its size a prime?</summary>

An `int[]` array of buckets and a dense array of entries with a `next` field; collisions form a chain through `next` inside the entries array. The bucket index is the hash modulo the size. A prime size spreads even "bad" hashes that are multiples of some number over the buckets. The remainder is computed with a fast multiplication (`_fastModMultiplier`).
</details>

<details>
<summary>3. Does <code>Dictionary</code> keep insertion order?</summary>

No. While there were no removals, enumeration goes over the entries array, and the order matches insertion order — but this is an implementation detail. After a removal the free slot is reused: `{a, b, c}`, remove `a`, add `d` → `d, b, c`. For a guaranteed order — `OrderedDictionary<TKey, TValue>` (.NET 9).
</details>

<details>
<summary>4. What happens if you change an object in a <code>HashSet</code> so that its hash changes?</summary>

The item stays in the bucket of the old hash. `Contains` and `Remove` search the bucket of the new hash and do not find it, but `Count` includes it. It is a "lost" item; only rebuilding the set helps. That is why keys must be immutable.
</details>

<details>
<summary>5. Can you remove dictionary items inside a <code>foreach</code> over it?</summary>

Since .NET Core 3.0 — yes: `Remove` and `Clear` do not change the dictionary version. Adding a new key or writing to a new key throws `InvalidOperationException`. In `List<T>` and `HashSet<T>` removal inside `foreach` throws.
</details>

<details>
<summary>6. Which heap is inside <code>PriorityQueue</code> and is it stable?</summary>

A 4-ary min-heap in an array. It is not stable: items with equal priority come out in arbitrary order (in the experiment — `a, e, d, c, b` after inserting `a…e`). For stability — a composite priority `(priority, sequence)`. There is no "decrease key" operation: the item is enqueued again and stale entries are skipped.
</details>

<details>
<summary>7. How does <code>SortedDictionary</code> differ from <code>SortedList</code>?</summary>

`SortedDictionary` is a red-black tree: insertion and removal O(log n), a node per item. `SortedList` is two sorted arrays: lookup O(log n), insertion O(n) because of shifting, but less memory, fast enumeration and access by position (`GetKeyAtIndex`). For "load sorted data and read" — `SortedList`; for frequent changes — `SortedDictionary`.
</details>

<details>
<summary>8. Why does <code>Queue&lt;T&gt;.Dequeue</code> not shift the array?</summary>

A queue is a ring buffer: `_head` simply moves forward, the freed slot is cleared (for reference types), and `_tail` wraps to the start when it reaches the end of the array. The array is copied only on growth.
</details>

<details>
<summary>9. How does <code>ImmutableList&lt;T&gt;.Add</code> run in O(log n) instead of copying everything?</summary>

It is an AVL tree with structural sharing: the new version recreates only the nodes on the path from the root to the insertion point (O(log n)), the other subtrees are shared with the old version. Both versions stay valid.
</details>

<details>
<summary>10. When is <code>ImmutableArray&lt;T&gt;</code> better than <code>ImmutableList&lt;T&gt;</code> and what is its trap?</summary>

`ImmutableArray` is a wrapper over an array: O(1) index, minimal memory, fast enumeration; but every change copies the whole array. It is better when reads are frequent and changes are rare. The trap: it is a struct, and `default(ImmutableArray<T>)` holds a `null` array — `Length` throws `NullReferenceException`; you need an `IsDefault` check.
</details>

<details>
<summary>11. Why does <code>FrozenDictionary</code> read faster than <code>Dictionary</code> and when should you not use it?</summary>

At creation it analyses the keys and chooses a strategy: buckets by string length, a hash over the distinguishing substring only, a direct index for dense integers, a table with minimal collisions. There are no changes, so there are no versions and no free lists. Creation is noticeably more expensive — for data built often (on every request) it does not pay off.
</details>

<details>
<summary>12. Does <code>ConcurrentDictionary.GetOrAdd</code> call the factory only once?</summary>

Not necessarily. The factory runs outside the lock: if several threads miss the key at the same time, each calls it, and the dictionary keeps one value. In the experiment with 8 threads the factory ran 8 times. The fix is to store `Lazy<T>`: the `Lazy` value is computed once (1 call in the experiment).
</details>

<details>
<summary>13. How does <code>ConcurrentDictionary</code> read without locks?</summary>

Buckets are singly linked lists of immutable nodes; references are read as `volatile`. A write takes one of the locks (by default as many as there are processors) and publishes a new node with an atomic reference write. A reader sees either the old node or the new one, but never a partially written one.
</details>

<details>
<summary>14. A trap: what does <code>new Stack&lt;int&gt;(new Stack&lt;int&gt;([1, 2, 3])).Peek()</code> print?</summary>

`1`. The source stack is enumerated from the top: 3, 2, 1. The constructor pushes items in this order, and 1 ends up on top last. The copy's order is reversed.
</details>

<details>
<summary>15. A trap: why does <code>foreach</code> over a parameter of type <code>IEnumerable&lt;int&gt;</code> allocate while over <code>List&lt;int&gt;</code> it does not?</summary>

`List<T>.GetEnumerator()` returns a struct, and `foreach` over `List<T>` uses it directly. Through the interface, `IEnumerable<T>.GetEnumerator()` is called, which returns `IEnumerator<T>` — the struct is boxed (40 bytes per enumeration in the experiment).
</details>

<details>
<summary>16. Is <code>ConcurrentBag&lt;T&gt;</code> a thread-safe queue?</summary>

No. Each thread has its own local list; a thread adds and takes from its own end (LIFO), and steals from others when its local list is empty. The order is not guaranteed (`new ConcurrentBag<int>([1, 2, 3])` enumerates as 3, 2, 1). It is good when the same threads both add and take; for FIFO — `ConcurrentQueue<T>` or `Channel<T>`.
</details>

<details>
<summary>17. What does "enumerating a <code>ConcurrentDictionary</code> is safe but not a snapshot" mean?</summary>

`foreach` takes no locks and does not throw if the dictionary changes meanwhile. But changes made during the enumeration may or may not show up in it. For a consistent snapshot — `ToArray()`, which takes all locks (expensive).
</details>

<details>
<summary>18. What is <code>CollectionsMarshal.AsSpan</code> for and why is it dangerous?</summary>

It gives a `Span<T>` over the inner array of a `List<T>`: enumeration and changes without version and list bounds checks, handy for vectorization. The danger: if the list grew, the array was replaced, and the span keeps showing the old one — changes are lost. While you hold the span, do not change the list.
</details>

## Cheat sheet

| Need | Take |
|---|---|
| a list with an index | `List<T>` |
| uniqueness, "seen it already?" | `HashSet<T>` |
| lookup by key | `Dictionary<K, V>` |
| insertion order + lookup | `OrderedDictionary<K, V>` |
| always sorted | `SortedDictionary<K, V>`, `SortedSet<T>` |
| next larger, a range | `SortedSet<T>.GetViewBetween` |
| FIFO, LIFO | `Queue<T>`, `Stack<T>` |
| a minimum among many, Dijkstra, top-K | `PriorityQueue<E, P>` |
| an LRU cache | `Dictionary<K, LinkedListNode<T>>` + `LinkedList<T>` |
| a lookup table built at startup | `FrozenDictionary`, `FrozenSet` |
| a snapshot read by many threads | `ImmutableArray`, `ImmutableDictionary` + `ImmutableInterlocked` |
| writes from many threads | `ConcurrentDictionary`, `ConcurrentQueue` |
| producer–consumer | `Channel<T>`, `BlockingCollection<T>` |
| UI binding | `ObservableCollection<T>` |
| your own collection type with checks | a subclass of `Collection<T>` or `KeyedCollection<K, T>` |
| several values per key | `ILookup<K, V>` (`ToLookup`), `Dictionary<K, List<V>>` |
| many flags | `BitArray`, `BitVector32`, a `[Flags] enum` |

## Related materials

- Prerequisites: [advanced level](advanced.en.md), [06 · Collections and generics](../06-collections-and-generics/expert.en.md)
- Equality and hash codes: [05 · Interfaces, structs, records](../05-interfaces-structs-records/advanced.en.md)
- `Span<T>`: [12a · Span and Memory](../12a-span-and-memory/overview.en.md)
- Threads and channels: [18 · Concurrency](../18-concurrency/advanced.en.md)
- Language-agnostic data structures: [stacks, queues, hash tables](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md), [heaps and priority queues](../../../algorithms/modules/07-heaps-and-priority-queues/overview.en.md)
- How `dict` and `list` work in CPython: [Python: data model internals](../../../python/modules/17-data-model-internals/overview.en.md)
- Thread synchronization mechanisms: [18b · .NET synchronization catalog](../18b-synchronization-catalog/overview.en.md)

## Sources

- [`Dictionary<TKey,TValue>` source (dotnet/runtime)](https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/Collections/Generic/Dictionary.cs)
- [`PriorityQueue<TElement,TPriority>` source](https://github.com/dotnet/runtime/blob/main/src/libraries/System.Collections/src/System/Collections/Generic/PriorityQueue.cs)
- [`ConcurrentDictionary<TKey,TValue>` source](https://github.com/dotnet/runtime/blob/main/src/libraries/System.Collections.Concurrent/src/System/Collections/Concurrent/ConcurrentDictionary.cs)
- [`FrozenDictionary<TKey,TValue>`](https://learn.microsoft.com/dotnet/api/system.collections.frozen.frozendictionary-2)
- [Collections and data structures](https://learn.microsoft.com/dotnet/standard/collections/)
- [Immutable collections](https://learn.microsoft.com/dotnet/api/system.collections.immutable)
- [Collection expressions](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/collection-expressions)
- [Thread-safe collections](https://learn.microsoft.com/dotnet/standard/collections/thread-safe/)
