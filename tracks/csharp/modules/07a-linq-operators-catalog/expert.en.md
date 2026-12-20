---
title: "LINQ operator catalog: expert"
lang: en
track: csharp
kind: module
doc: expert
slug: 07a-linq-operators-catalog
part: 1
tags: [linq, performance, deferred-execution, expression-trees, interview-questions]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-20
---

# LINQ operator catalog: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md), [07 · expert](../07-linq/expert.en.md) · **Time:** ~3 h

How operators execute, which fast paths they have, what they cost; the full table; gotchas; code review; questions. Measurements: .NET 11, x64, Windows 11, Release.

## Under the hood

### Streaming and buffering

A streaming operator yields an element as soon as it gets one. Each element travels the whole chain:

```csharp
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
```

Result: `Streaming` — `yield1 got10 yield2 got20 yield3 got30`; `Buffering` — `yield1 yield2 yield3 got3 got2 got1`.

How many source elements an operation reads (a source of 100 elements):

```csharp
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
```

### Fast paths

Operators check the source type and merge iterators: `Where(…).Select(…)` over an array has one combined iterator, `OrderBy` has its own that can do `First`, `Take` and `ElementAt` without a full sort. On 100 000 elements `OrderBy(…).ToArray()` made 1 847 176 comparisons, `OrderBy(…).First()` 99 999, `Take(10)` 161 463. The exception is `First(predicate)` after `OrderBy`: everything gets sorted.

```csharp
public static (string, int) OrderThenFirst()
{
    var comparisons = 0;
    var comparer = Comparer<int>.Create((a, b) => { comparisons++; return a.CompareTo(b); });
    var data = new int[1000];
    for (var i = 0; i < data.Length; i++) data[i] = (i * 7919) % 1000;
    var smallest = data.OrderBy(x => x, comparer).First();
    return (smallest.ToString(), comparisons);        // linear, not a full sort
}
```

Whether the selector is called depends on the operator:

```csharp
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
```

### Two flavours of System.Linq

`System.Linq` has a size-saving mode (`System.Linq.Enumerable.IsSizeOptimized`) that removes some fast paths. It is on, among others, in file-based apps (`dotnet run app.cs`), where `PublishAot=true` is the default. Verified by running:

| Expression (100 elements, `F` is a selector) | Normal build | `IsSizeOptimized` |
|---|---|---|
| calls of `F` in `arr.Select(F).Last()` | 1 | 100 |
| calls of `F` in `arr.Select(F).ElementAt(50)` | 1 | 51 |
| calls of `F` in `arr.Select(F).Any()` | 0 | 1 |
| `OrderBy(…).First()` | a linear pass | a full sort |

The takeaway: **do not rely on the number of lambda calls** and measure in the configuration you publish. In a file-based app `#:property PublishAot=false` turns the mode off.

### Checks now, work later

Arguments of the standard operators are checked at the call, lambdas run on enumeration:

```csharp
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
```

## Cost

10 000 `int` elements; the best of five runs, look at the order of magnitude.

| Operation | Time | Allocated |
|---|---|---|
| `Sum()` of an array | 1 µs | 0 |
| `MinBy` / `OrderBy(…).First()` | 4.8 / 14 µs | 0 / 88 B |
| `Select(…).ToArray()` | 7.4 µs | 40 KB |
| `Where(…).Select(…).ToList()` / a loop with `List` | 41 / 47 µs | 20 / 66 KB |
| `Where(p).Count()` / `Count(p)` | 27 / 47 µs | 48 B / 0 |
| `OrderBy(…).ToArray()` / `Order()` / `Array.Sort` of a copy | 1.7 / 0.60 / 0.59 ms | 160 / 40 / 40 KB |
| `OrderBy(…).Take(10)` | 0.19 ms | 120 KB |
| `GroupBy(…).Count()` / `CountBy(…).Count()` | 0.33 / 0.08 ms | 305 / 73 KB |
| 100 searches: `List.Contains` / `HashSet.Contains` | 11 / 0.27 µs | 0 |

`Order()` is almost equal to `Array.Sort`, while `OrderBy` by a key is noticeably more expensive. LINQ can be no slower than a naive loop: it knows the size and uses convenient buffers.

## Reference: all Enumerable operators

"Deferred" means nothing happens until enumeration; "buffers" means the whole sequence is read before the first result.

| Operators | Execution |
|---|---|
| `Where`, `Select`, `SelectMany`, `OfType`, `Cast`, `Index`, `Zip`, `Chunk` | deferred, streaming (`Chunk` collects one chunk) |
| `Skip`, `SkipWhile`, `SkipLast`, `Take`, `TakeWhile` | deferred, streaming (`SkipLast` holds a window) |
| `TakeLast` | deferred, buffers the last `n` |
| `Distinct`, `DistinctBy`, `Union`, `UnionBy` | deferred, streaming, remembers what it saw |
| `Except`, `ExceptBy`, `Intersect`, `IntersectBy` | deferred, reads the second sequence first |
| `Concat`, `Append`, `Prepend`, `DefaultIfEmpty`, `AsEnumerable` | deferred, streaming |
| `Join`, `LeftJoin` | deferred, reads the whole right side, streams the left |
| `GroupJoin`, `RightJoin`, `FullJoin` | deferred, builds a lookup over one of the sides |
| `GroupBy`, `CountBy`, `AggregateBy`, `OrderBy`, `OrderByDescending`, `Order`, `OrderDescending`, `ThenBy`, `ThenByDescending`, `Reverse`, `Shuffle` | deferred, buffers |
| `Range`, `Repeat`, `Empty`, `Sequence`, `InfiniteSequence` | generators, deferred |
| `First`, `FirstOrDefault`, `ElementAt`, `ElementAtOrDefault`, `Any`, `All`, `Contains`, `Single`, `SingleOrDefault`, `SequenceEqual` | immediate, may stop early |
| `Last`, `LastOrDefault`, `Count`, `LongCount`, `TryGetNonEnumeratedCount` | immediate; may skip enumeration if the size is known |
| `Sum`, `Average`, `Min`, `Max`, `MinBy`, `MaxBy`, `Aggregate` | immediate, the whole source |
| `ToArray`, `ToList`, `ToHashSet`, `ToDictionary`, `ToLookup` | immediate, the whole source |

Many operators have several overloads; the comparing ones have an overload with `IEqualityComparer<T>` or `IComparer<T>`.

## Gotchas

### Contains on a HashSet

A `HashSet` with its own comparer: `Contains` uses it even when the variable is typed `IEnumerable<string>`. But after `Where` the comparer is lost, and `Contains("a")` returns `False` for `"A"`.

### Reverse is deferred

`list.AsEnumerable().Reverse()` reads the list on enumeration: elements added after the call end up in the result too. And `list.Reverse()` without `AsEnumerable` is the `List<T>` method that changes the list in place.

### Changing the source during a query

`foreach (var x in list.Where(…)) list.Add(…)` throws `InvalidOperationException` (`Collection was modified`).

### Single reads past the first match

It looks for a second one: with one match it reads the whole source.

### Join and an empty left side

If the left sequence is empty, the right one is not read; otherwise it is read in full before the first result.

### Average does not overflow where Sum does

`Average` of two `int.MaxValue` is `2147483647`, while `Sum` throws `OverflowException`.

## Code review checklist

1. A query is not enumerated twice (especially over a database or a file).
2. No `OrderBy(…).First()` where `MinBy` is needed, and no repeated `OrderBy`.
3. No linear search inside `Where`/`Select` over a large collection.
4. No side effects in lambdas.
5. The empty sequence is handled (`First`, `Max`, `Average`).
6. `IQueryable` is not materialized before the filters.
7. The key in `ToDictionary` is really unique.

### Review example

Task: the three largest customers by order total.

```csharp
var top = orders
    .Select(o => o.Customer)
    .Distinct()
    .Select(c => new { Name = c, Total = orders.Where(o => o.Customer == c).Sum(o => o.Total) })
    .OrderBy(x => x.Total)
    .Reverse()
    .Take(3);
```

Reviewer comments:

1. **Quadratic time:** all orders are read again for every customer.
2. **`OrderBy` + `Reverse`** instead of `OrderByDescending`; equal totals end up in reverse order.
3. **A deferred result** is returned: every read repeats the calculation.

The fix:

```csharp
var top = orders
    .AggregateBy(o => o.Customer, 0m, (sum, o) => sum + o.Total)
    .OrderByDescending(pair => pair.Value)
    .Take(3)
    .Select(pair => new { Name = pair.Key, Total = pair.Value })
    .ToList();
```

On the data `Ann 30, Cid 5, Ann 12, Zed 9` both versions give `Ann:42, Zed:9, Cid:5`.

## Trade-offs and alternatives

| Choice | For | Against |
|---|---|---|
| LINQ vs a loop | readability, fast paths | delegates and iterators, hot code needs measuring |
| `ToLookup` vs `GroupBy` | built once, lookup by key | runs immediately |
| `OrderBy.Take(n)` vs `PriorityQueue` | simple | `PriorityQueue` lets you keep only `n` elements |
| `TensorPrimitives` vs `Sum`/`Max` | SIMD for `float` | a separate package |

## Interview questions

<details>
<summary>1. What is deferred execution?</summary>

A query describes a computation and runs on enumeration; every enumeration repeats the work.

</details>

<details>
<summary>2. How does `Select` differ from `SelectMany`?</summary>

`Select` gives one result per element, `SelectMany` flattens a sequence from each element.

</details>

<details>
<summary>3. `First` or `Single`?</summary>

`Single` checks that there is one element and therefore reads further; `First` stops at the first one.

</details>

<details>
<summary>4. What does `OrderBy(…).OrderBy(…)` do? (trick question)</summary>

The second call sorts again by its own key; the first order survives only within equal keys thanks to stability.

</details>

<details>
<summary>5. Which operators buffer the source?</summary>

`OrderBy`, `Reverse`, `GroupBy`, `CountBy`, `Shuffle`, `TakeLast` (a window), `To…`.

</details>

<details>
<summary>6. Does `OrderBy().First()` always avoid sorting?</summary>

No: a normal build makes a linear pass, a build with `IsSizeOptimized` does a full sort.

</details>

<details>
<summary>7. `IEnumerable` or `IQueryable`?</summary>

The first runs delegates in memory, the second hands an expression tree to a provider.

</details>

<details>
<summary>8. Why does an iterator with `yield` not check arguments immediately?</summary>

The body runs only on the first `MoveNext`; the check is moved into a wrapper method.

</details>

<details>
<summary>9. What does `Max` return for an empty `int[]` and an empty `int?[]`?</summary>

The first throws `InvalidOperationException`, the second returns `null`.

</details>

<details>
<summary>10. How do you do a left join?</summary>

Since .NET 10, `LeftJoin`; before that, `GroupJoin` + `SelectMany` + `DefaultIfEmpty`.

</details>

<details>
<summary>11. What is cheaper for counting by key: `GroupBy` or `CountBy`?</summary>

`CountBy`: it does not keep the group elements (73 KB vs 305 KB in the measurement).

</details>

<details>
<summary>12. Can you count on the selector being called?</summary>

Better not: the number of calls is an implementation detail that depends on the source, the operator and the build.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| are there any elements | `Any()` |
| the minimum together with its element | `MinBy` |
| counts by key | `CountBy` |
| sums by key | `AggregateBy` |
| many lookups by key | `ToDictionary` / `ToLookup` |
| batches | `Chunk` |
| number and element | `Index` |
| left and full joins | `LeftJoin`, `FullJoin` |

## Related materials

- Back: [advanced theory](advanced.en.md)
- Self-check: [quiz](quiz.en.md), [exercises](exercises.en.md)
- Nearby: [19 · Performance](../19-performance/expert.en.md), [20 · Reflection and source generators](../20-reflection-and-source-generators/overview.en.md)

## Sources

- [Enumerable class](https://learn.microsoft.com/dotnet/api/system.linq.enumerable)
- [Deferred execution and lazy evaluation](https://learn.microsoft.com/dotnet/standard/linq/deferred-execution-lazy-evaluation)
- [dotnet/runtime: System.Linq](https://github.com/dotnet/runtime/tree/main/src/libraries/System.Linq/src/System/Linq)
- [File-based apps](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps)
