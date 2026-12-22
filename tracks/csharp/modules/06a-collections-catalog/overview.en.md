---
title: ".NET collections catalog"
lang: en
track: csharp
kind: module
doc: overview
slug: 06a-collections-catalog
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [collections, list, dictionary, hashset, queue, stack, priority-queue, linked-list, sorted-collections, immutable-collections, frozen-collections, concurrent-collections]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# .NET collections catalog

🌐 [Русский](overview.ru.md) · **English**

## In short

The .NET standard library has about forty collections in six namespaces: generic (`System.Collections.Generic`), for custom types and UI (`ObjectModel`), immutable (`Immutable`), frozen (`Frozen`), thread-safe (`Concurrent`) and the old non-generic ones. This module is a reference for all of them: what each one is, when to use it, how it works inside and where the gotchas are. The basics of collections and generics are in [module 06](../06-collections-and-generics/overview.en.md).

## Key ideas

- Choose a collection by the operation that must be fast: index — `List<T>`, lookup by key — `Dictionary`, uniqueness — `HashSet`, minimum — `PriorityQueue`, key order — `SortedDictionary`/`SortedSet`.
- `Dictionary` and `HashSet` do not keep insertion order; there is `OrderedDictionary<TKey, TValue>` (.NET 9) for that.
- `PriorityQueue` is a 4-ary min-heap: the smallest priority comes out first, the order of equals is not guaranteed.
- Immutable collections create new versions with shared structure; frozen ones never change and read fastest of all.
- Thread-safe collections are atomic per operation: `GetOrAdd` may call the factory several times.
- Set a `StringComparer` for string keys; one lookup instead of two — `TryGetValue`, `TryAdd`, `CollectionsMarshal`.
- Keys of hash collections must not change after being added.

## Minimal example

```csharp
var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
var counts = new Dictionary<string, int>();
var queue = new PriorityQueue<string, int>();

foreach (var word in "b a B c a".Split(' '))
    if (seen.Add(word)) counts[word] = word.Length;

queue.Enqueue("low", 10);
queue.Enqueue("high", 1);
Console.WriteLine($"{seen.Count} {queue.Dequeue()}");   // 3 high
```

## When to use and when not

- ✅ Choosing a collection for a task, performance analysis, interview preparation, reviewing code with collections.
- ❌ A first introduction to `List<T>`, `Dictionary` and interfaces — start with [module 06](../06-collections-and-generics/basics.en.md).

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a map of all collections, the purpose and a minimal example of each, how to choose |
| [2. Advanced](advanced.en.md) | operation complexity, comparers, span lookups, heap algorithms, ranges, builders, `GetOrAdd` + `Lazy`, `CollectionsMarshal` |
| [3. Expert](expert.en.md) | the internals of each collection, an interface reference, gotchas, code review, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md): top-K, LRU, bookings, memoization, merging |
| 5. Runnable examples | [code/Examples](code/Examples/Ex01_Sequences.cs) |
| 6. Tests | [code/Tests](code/Tests/Tests.cs): `dotnet test` in `code/` |

## Related materials

- Prerequisites: [06 · Collections and generics](../06-collections-and-generics/overview.en.md), [05 · Interfaces, structs, records](../05-interfaces-structs-records/overview.en.md)
- Next: [07 · LINQ](../07-linq/overview.en.md), [12a · Span and Memory](../12a-span-and-memory/overview.en.md), [18 · Concurrency](../18-concurrency/overview.en.md), [19 · Performance](../19-performance/overview.en.md)
- Data structures: [stacks, queues, hash tables](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md), [heaps](../../../algorithms/modules/07-heaps-and-priority-queues/overview.en.md)
- Counterparts: [Python](../../../python/modules/02-types-and-data-structures/overview.en.md), [JavaScript](../../../javascript/modules/07-arrays-and-collections/overview.en.md), [Go](../../../golang/modules/02-slices-maps-strings/overview.en.md), [Rust](../../../rust/modules/04-collections-and-strings/overview.en.md)
- Thread synchronization mechanisms: [18b · .NET synchronization catalog](../18b-synchronization-catalog/overview.en.md)
- Strings and text: [02a · Strings and text in .NET](../02a-strings-and-text/overview.en.md) — comparison, cultures, Unicode, encodings, formatting, regular expressions
- All operators: [07a · LINQ operator catalog](../07a-linq-operators-catalog/overview.en.md) — behavior, execution and cost
