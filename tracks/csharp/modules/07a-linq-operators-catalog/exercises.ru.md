---
title: "Упражнения: каталог операторов LINQ"
lang: ru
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

# Упражнения: каталог операторов LINQ

🌐 **Русский** · [English](exercises.en.md)

> Решения и тесты: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~Solutions"`. В решениях используется `record Sale(string Region, string Product, decimal Amount)`.

## 1. 🟢 Лучшие продажи по регионам

**Задача:** `Reports.TopPerRegion(sales, n)` — `n` крупнейших продаж каждого региона.

<details><summary>Подсказка</summary>

`GroupBy`, затем `OrderByDescending` и `Take` внутри группы.

</details>

<details><summary>Решение</summary>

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

## 2. 🟢 Частые слова

**Задача:** `Words.MostCommon(text, n)` — без учёта регистра, при равенстве — по алфавиту.

<details><summary>Подсказка</summary>

`CountBy`, затем `OrderByDescending` и `ThenBy`.

</details>

<details><summary>Решение</summary>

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

**Задача:** оператор `Scan`: как `Aggregate`, но выдаёт все промежуточные значения лениво; аргументы проверяются сразу.

<details><summary>Подсказка</summary>

Локальная функция-итератор внутри метода с проверками.

</details>

<details><summary>Решение</summary>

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

**Задача:** разбить на серии: новая порция начинается, когда условие для соседей ложно.

<details><summary>Подсказка</summary>

Копите список и сравнивайте новый элемент с последним.

</details>

<details><summary>Решение</summary>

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

## 5. 🔴 Слияние отсортированных

**Задача:** `MergeSorted` лениво сливает две отсортированные последовательности, в том числе бесконечные.

<details><summary>Подсказка</summary>

Два перечислителя и сравнение `Current`.

</details>

<details><summary>Решение</summary>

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

## 6. 🔴 Порции из асинхронного потока

**Задача:** `Batch(size)` для `IAsyncEnumerable<T>` с поддержкой отмены.

<details><summary>Подсказка</summary>

`[EnumeratorCancellation]` и `WithCancellation`.

</details>

<details><summary>Решение</summary>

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
