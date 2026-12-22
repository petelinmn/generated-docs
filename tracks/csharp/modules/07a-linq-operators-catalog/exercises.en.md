---
title: "Exercises: LINQ operator catalog"
lang: en
track: csharp
kind: module
doc: exercises
slug: 07a-linq-operators-catalog
part: 1
tags: [linq, iterators, yield, aggregation, async-streams]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Exercises: LINQ operator catalog

🌐 [Русский](exercises.ru.md) · **English**

> Solutions and tests: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~Solutions"`. The solutions use `record Sale(string Region, string Product, decimal Amount)`.

## 1. 🟢 Best sales by region

**Task:** `Reports.TopPerRegion(sales, n)` — the `n` largest sales of every region.

<details><summary>Hint</summary>

`GroupBy`, then `OrderByDescending` and `Take` inside the group.

</details>

<details><summary>Solution</summary>

```csharp
public static class Reports
{
    // The n largest sales of every region, regions in order of first appearance.
    public static IEnumerable<(string Region, Sale[] Top)> TopPerRegion(IEnumerable<Sale> sales, int n) =>
        sales.GroupBy(s => s.Region)
             .Select(g => (g.Key, g.OrderByDescending(s => s.Amount).Take(n).ToArray()));
}
```

</details>

## 2. 🟢 Frequent words

**Task:** `Words.MostCommon(text, n)` — case-insensitive, ties broken alphabetically.

<details><summary>Hint</summary>

`CountBy`, then `OrderByDescending` and `ThenBy`.

</details>

<details><summary>Solution</summary>

```csharp
public static class Words
{
    public static (string Word, int Count)[] MostCommon(string text, int n) =>
        text.Split([' ', ',', '.', '!', '?', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries)
            .CountBy(word => word.ToLowerInvariant())
            .OrderByDescending(pair => pair.Value)
            .ThenBy(pair => pair.Key, StringComparer.Ordinal)
            .Take(n)
            .Select(pair => (pair.Key, pair.Value))
            .ToArray();
}
```

</details>

## 3. 🟡 Scan

**Task:** a `Scan` operator: like `Aggregate`, but yields all intermediate values lazily; arguments are checked immediately.

<details><summary>Hint</summary>

An iterator local function inside a method with the checks.

</details>

<details><summary>Solution</summary>

```csharp
// Like Aggregate, but yields every intermediate value, lazily.
public static IEnumerable<TState> Scan<T, TState>(this IEnumerable<T> source, TState seed, Func<TState, T, TState> step)
{
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(step);
    return Iterate();

    IEnumerable<TState> Iterate()
    {
        var state = seed;
        foreach (var item in source) yield return state = step(state, item);
    }
}
```

</details>

## 4. 🟡 ChunkWhile

**Task:** split into runs: a new chunk starts when the condition for two neighbours is false.

<details><summary>Hint</summary>

Collect a list and compare the new element with the last one.

</details>

<details><summary>Solution</summary>

```csharp
// Splits into runs: a new chunk starts when the predicate is false for two neighbours.
public static IEnumerable<IReadOnlyList<T>> ChunkWhile<T>(this IEnumerable<T> source, Func<T, T, bool> sameChunk)
{
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(sameChunk);
    return Iterate();

    IEnumerable<IReadOnlyList<T>> Iterate()
    {
        List<T>? chunk = null;
        foreach (var item in source)
        {
            if (chunk is not null && !sameChunk(chunk[^1], item))
            {
                yield return chunk;
                chunk = null;
            }
            (chunk ??= []).Add(item);
        }
        if (chunk is not null) yield return chunk;
    }
}
```

</details>

## 5. 🔴 Merging sorted sequences

**Task:** `MergeSorted` lazily merges two sorted sequences, including infinite ones.

<details><summary>Hint</summary>

Two enumerators and a comparison of `Current`.

</details>

<details><summary>Solution</summary>

```csharp
// Merges two sorted sequences lazily; works with infinite inputs.
public static IEnumerable<T> MergeSorted<T>(this IEnumerable<T> first, IEnumerable<T> second, IComparer<T>? comparer = null)
{
    ArgumentNullException.ThrowIfNull(first);
    ArgumentNullException.ThrowIfNull(second);
    comparer ??= Comparer<T>.Default;
    return Iterate();

    IEnumerable<T> Iterate()
    {
        using var a = first.GetEnumerator();
        using var b = second.GetEnumerator();
        var hasA = a.MoveNext();
        var hasB = b.MoveNext();
        while (hasA && hasB)
        {
            if (comparer.Compare(a.Current, b.Current) <= 0) { yield return a.Current; hasA = a.MoveNext(); }
            else { yield return b.Current; hasB = b.MoveNext(); }
        }
        while (hasA) { yield return a.Current; hasA = a.MoveNext(); }
        while (hasB) { yield return b.Current; hasB = b.MoveNext(); }
    }
}
```

</details>

## 6. 🔴 Batches from an async stream

**Task:** `Batch(size)` for `IAsyncEnumerable<T>` with cancellation support.

<details><summary>Hint</summary>

`[EnumeratorCancellation]` and `WithCancellation`.

</details>

<details><summary>Solution</summary>

```csharp
// Groups an async stream into arrays of at most `size` elements.
public static async IAsyncEnumerable<T[]> Batch<T>(
    this IAsyncEnumerable<T> source, int size,
    [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
{
    ArgumentOutOfRangeException.ThrowIfLessThan(size, 1);
    var batch = new List<T>(size);
    await foreach (var item in source.WithCancellation(cancellationToken))
    {
        batch.Add(item);
        if (batch.Count < size) continue;
        yield return batch.ToArray();
        batch.Clear();
    }
    if (batch.Count > 0) yield return batch.ToArray();
}
```

</details>
