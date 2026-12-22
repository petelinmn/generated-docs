---
title: "LINQ operator catalog: advanced"
lang: en
track: csharp
kind: module
doc: advanced
slug: 07a-linq-operators-catalog
part: 1
tags: [linq, group-join, sorting, iqueryable, iterators, async-streams]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# LINQ operator catalog: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~3 h

Sorting, grouping and joins, sets, generation, your own operators, async streams and `IQueryable`.

## When the newer operators appeared

| Version | Operators |
|---|---|
| .NET 7 | `Order`, `OrderDescending` |
| .NET 9 | `CountBy`, `AggregateBy`, `Index` |
| .NET 10 | `LeftJoin`, `RightJoin`, `Shuffle`, `Sequence`, `InfiniteSequence`; async operators in the standard library |
| .NET 11 | `FullJoin`; joins without a result selector (tuples) |

## Sorting

```csharp
public static string OrderBy() =>
    Join(People.OrderBy(p => p.City).ThenByDescending(p => p.Age).Select(p => p.Name));   // "Dee Cid Ann Eve Bob"
```

`Order` and `OrderDescending` sort the elements themselves:

```csharp
public static (string, string, string) Order()
{
    int[] data = [3, 1, 2];
    string[] words = ["b", "A", "a", "B"];
    return (Join(data.Order()), Join(data.OrderDescending()), Join(words.Order(StringComparer.Ordinal)));
}
```

Sorting is **stable**: equal keys keep their original order.

```csharp
public static string Stable() =>
    // equal keys keep their original relative order
    Join(People.OrderBy(p => p.Age).Select(p => p.Name));              // "Bob Dee Ann Eve Cid"
```

A second `OrderBy` starts sorting over; a second key needs `ThenBy`. In the example the results coincide only because of the chosen data and stability:

```csharp
public static (string, string) SecondOrderBy()
{
    var wrong = People.OrderBy(p => p.City).OrderBy(p => p.Age);        // replaces the city order
    var right = People.OrderBy(p => p.Age).ThenBy(p => p.City);
    return (Join(wrong.Select(p => p.Name)), Join(right.Select(p => p.Name)));
}
```

`Reverse` reverses, `Shuffle` shuffles (not for secrets):

```csharp
public static (string, bool) ReverseAndShuffle()
{
    var numbers = Enumerable.Range(1, 5).ToList();
    var shuffled = numbers.Shuffle().ToList();          // random order, not cryptographically secure
    return (Join(numbers.AsEnumerable().Reverse()), shuffled.Order().SequenceEqual(numbers));
}
```

`null` comes first in ascending order.

## Grouping

```csharp
public static (string, string) GroupBy()
{
    var groups = People.GroupBy(p => p.City)
        .Select(g => $"{g.Key}:{Join(g.Select(p => p.Name))}");
    var summary = People.GroupBy(p => p.City, p => p.Age, (city, ages) => $"{city}:{ages.Sum()}");
    return (string.Join("; ", groups), Join(summary));
}
```

`GroupBy` is deferred, but on the first read it reads the whole source. `ToLookup` builds the same immediately; a missing key gives an empty group, not an exception:

```csharp
public static (int, int, bool) Lookup()
{
    var lookup = Orders.ToLookup(o => o.Customer);       // built immediately
    return (lookup["Ann"].Count(), lookup["Nobody"].Count(), lookup.Contains("Zed"));   // 2, 0, true
}
```

If you only need counts or sums per key, take `CountBy` and `AggregateBy`: they do not keep the group elements.

```csharp
public static (string, string) CountByAndAggregateBy()
{
    var perCity = People.CountBy(p => p.City).Select(x => $"{x.Key}:{x.Value}");
    var totals = Orders
        .AggregateBy(o => o.Customer, seed: 0m, (sum, o) => sum + o.Total)
        .Select(x => $"{x.Key}:{x.Value}");
    return (Join(perCity), Join(totals));   // "Oslo:2 Rome:2 Kyiv:1", "Ann:42 Cid:5 Zed:9"
}
```

## Joins

| Operator | What stays | Missing side |
|---|---|---|
| `Join` | matched pairs only | — |
| `GroupJoin` | every left element and its group | empty group |
| `LeftJoin` | all on the left | `null` on the right |
| `RightJoin` | all on the right | `null` on the left |
| `FullJoin` | everything from both sides | `null` on either |

```csharp
public static string Join_() =>
    Join(People.Join(Orders, p => p.Name, o => o.Customer, (p, o) => $"{p.Name}-{o.Id}"));
```

```csharp
public static string GroupJoin() =>
    Join(People.GroupJoin(Orders, p => p.Name, o => o.Customer, (p, orders) => $"{p.Name}:{orders.Count()}"));
```

```csharp
public static (string, string, string) OuterJoins()
{
    var people = People.Take(3).ToArray();               // Ann, Bob, Cid
    var left = people.LeftJoin(Orders, p => p.Name, o => o.Customer,
        (p, o) => $"{p.Name}-{o?.Id.ToString() ?? "none"}");
    var right = people.RightJoin(Orders, p => p.Name, o => o.Customer,
        (p, o) => $"{p?.Name ?? "none"}-{o.Id}");
    var full = people.FullJoin(Orders, p => p.Name, o => o.Customer,
        (p, o) => $"{p?.Name ?? "none"}-{o?.Id.ToString() ?? "none"}");
    return (Join(left), Join(right), Join(full));
}
```

Result order: `RightJoin` follows the right sequence, `FullJoin` gives the left one first, then the unmatched right. In .NET 11 the result selector can be omitted:

```csharp
public static string TupleJoin() =>
    // without a result selector the operator returns (Outer, Inner) tuples
    Join(People.Take(1).Join(Orders, p => p.Name, o => o.Customer)
        .Select(pair => $"{pair.Outer.Name}-{pair.Inner.Id}"));
```

## Sets

```csharp
public static (string, string, string, string) SetOperations()
{
    int[] a = [1, 2, 2, 3];
    int[] b = [3, 4, 4];
    return (
        Join(a.Union(b)),        // "1 2 3 4"
        Join(a.Intersect(b)),    // "3"
        Join(a.Except(b)),       // "1 2": duplicates are removed too
        Join(a.Concat(b)));      // "1 2 2 3 3 4 4": keeps everything
}
```

`Union`, `Intersect` and `Except` remove duplicates, `Concat` does not. The `…By` versions compare by key; the second argument of `ExceptBy` and `IntersectBy` is a **sequence of keys**:

```csharp
public static (string, string, string) ByKey()
{
    string[] banned = ["Rome"];
    var newcomers = new[] { new Person("Fay", "Oslo", 20), new Person("Ann", "Lima", 50) };
    return (
        Join(People.ExceptBy(banned, p => p.City).Select(p => p.Name)),        // one per key
        Join(People.IntersectBy(banned, p => p.City).Select(p => p.Name)),
        Join(People.Take(2).UnionBy(newcomers, p => p.Name).Select(p => p.Name)));
}
```

```csharp
public static (string, string) AppendPrepend()
{
    int[] source = [2, 3];
    var extended = source.Prepend(1).Append(4);
    return (Join(extended), Join(source));               // the source is unchanged
}
```

## Generation

```csharp
public static (string, string, int) RangeRepeatEmpty() =>
    (Join(Enumerable.Range(5, 3)), Join(Enumerable.Repeat("ha", 3)), Enumerable.Empty<int>().Count());
```

`Sequence` builds an arithmetic progression with an inclusive end, `InfiniteSequence` an infinite one:

```csharp
public static (string, string, string) Sequences() =>
    (
        Join(Enumerable.Sequence(0, 10, 3)),                  // end is inclusive: "0 3 6 9"
        Join(Enumerable.Sequence(5, 1, -2)),                  // "5 3 1"
        Join(Enumerable.InfiniteSequence(1L, 10L).Take(3)));  // "1 11 21"
```

A zero step or a step in the "wrong direction" for `Sequence` is an `ArgumentOutOfRangeException`.

## Getting the size without enumerating

```csharp
public static (bool, int, bool) TryGetCount()
{
    var known = new List<int> { 1, 2, 3 }.Select(x => x * 2);
    var unknown = Enumerable.Range(1, 3).Where(x => x > 0);
    var a = known.TryGetNonEnumeratedCount(out var count);
    var b = unknown.TryGetNonEnumeratedCount(out _);
    return (a, count, b);                                  // true, 3, false
}
```

## Your own operators

Your own operator is an extension method. Argument checks must run immediately, so the iterator is moved into a local function:

```csharp
public static class EnumerableExtensions
{
    extension<T>(IEnumerable<T> source)
    {
        // Eager argument check, deferred iteration.
        public IEnumerable<T> EveryNth(int step)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentOutOfRangeException.ThrowIfLessThan(step, 1);
            return Iterate(source, step);

            static IEnumerable<T> Iterate(IEnumerable<T> items, int step)
            {
                var i = 0;
                foreach (var item in items)
                    if (i++ % step == 0) yield return item;
            }
        }

        public bool IsEmpty => !source.Any();
    }
}
```

## Async streams

`IAsyncEnumerable<T>` has the same operators; terminal ones get the `Async` suffix, and lambdas can be asynchronous and take a `CancellationToken`:

```csharp
private static async IAsyncEnumerable<int> Numbers()
{
    for (var i = 1; i <= 6; i++) { await Task.Yield(); yield return i; }
}

public static async Task<(string, int, int)> Operators()
{
    var evens = await Numbers().Where(x => x % 2 == 0).Select(x => x * x).ToListAsync();
    var sum = await Numbers().SumAsync();
    var first = await Numbers()
        .Where(async (x, token) => { await Task.Delay(1, token); return x > 3; })
        .FirstAsync();
    return (Join(evens), sum, first);                 // "4 16 36", 21, 4
}
```

```csharp
public static async Task<int> FromSync() =>
    await new[] { 1, 2, 3 }.ToAsyncEnumerable().CountAsync();
```

## IQueryable

`Queryable` repeats the operators but takes **expression trees**: the query is data that a provider translates, for example, into SQL.

```csharp
public static (string, string) Expressions()
{
    IQueryable<Person> query = People.AsQueryable()
        .Where(p => p.Age > 30)
        .OrderBy(p => p.Name);
    var call = (MethodCallExpression)query.Expression;
    return (call.Method.Name, Join(query.Select(p => p.Name)));   // the tree is data until enumerated
}
```

`AsEnumerable` switches to LINQ to Objects: everything after it runs in memory.

```csharp
public static string SwitchToMemory()
{
    var names = People.AsQueryable()
        .Where(p => p.Age > 24)          // would become SQL with a database provider
        .AsEnumerable()                  // from here on LINQ to Objects
        .Where(p => p.Name.Reverse().First() == 'e')   // not translatable
        .Select(p => p.Name);
    return Join(names);                  // "Dee Eve"
}
```

## Best practices

- Filter before sorting and projecting.
- For repeated lookups by key build a `ToDictionary` or `ToLookup` once.
- `MinBy` instead of `OrderBy(…).First()`, `CountBy` instead of `GroupBy(…).Count()`.
- Return a materialized collection from an API if the source cannot be read twice.
- Do not change outside state inside `Where` and `Select`.

## Common mistakes

| Mistake | Consequence | Fix |
|---|---|---|
| `OrderBy(a).OrderBy(b)` | the first order is replaced | `ThenBy` |
| `list.Contains` inside `Where` | quadratic time | `HashSet` |
| `Except` as "remove elements" | duplicates disappear too | `Where` with a `HashSet` |
| `ToDictionary` on a non-unique key | `ArgumentException` | `ToLookup` |
| an early `AsEnumerable` | too much is read from the database | switch after the filters |

## Related materials

- Back: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- Nearby: [10a · Asynchrony in .NET](../10a-async-catalog/overview.en.md), [15 · EF Core](../15-ef-core/overview.en.md), [joins in SQL](../../../postgresql/modules/04-joins-and-subqueries/overview.en.md)

## Sources

- [Join operations](https://learn.microsoft.com/dotnet/csharp/linq/standard-query-operators/join-operations)
- [Grouping data](https://learn.microsoft.com/dotnet/csharp/linq/standard-query-operators/grouping-data)
- [AsyncEnumerable class](https://learn.microsoft.com/dotnet/api/system.linq.asyncenumerable)
- [Queryable class](https://learn.microsoft.com/dotnet/api/system.linq.queryable)
