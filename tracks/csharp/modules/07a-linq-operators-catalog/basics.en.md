---
title: "LINQ operator catalog: basics"
lang: en
track: csharp
kind: module
doc: basics
slug: 07a-linq-operators-catalog
part: 1
tags: [linq, deferred-execution, iterators, aggregation]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# LINQ operator catalog: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [07 · LINQ](../07-linq/basics.en.md) — lambdas, deferred execution · **Time:** ~2 h

[Module 07](../07-linq/overview.en.md) explains how queries work. This one covers the **operators** of `System.Linq.Enumerable` with examples: filtering, projection, element selection, checks, aggregation and materialization. Sorting, grouping, joins and sets are in the [advanced theory](advanced.en.md), the table of all operators and internals in the [expert theory](expert.en.md). Examples are in [code/Examples](code/Examples/Ex01_Filtering.cs), tests run with `dotnet test` in `code/`.

## Shared example data

```csharp
public record Person(string Name, string City, int Age);
public record Order(int Id, string Customer, decimal Total);

public static class Data
{
    public static readonly Person[] People =
    [
        new("Ann", "Oslo", 31), new("Bob", "Rome", 25), new("Cid", "Oslo", 42),
        new("Dee", "Kyiv", 25), new("Eve", "Rome", 37),
    ];

    public static readonly Order[] Orders =
    [
        new(1, "Ann", 30m), new(2, "Cid", 5m), new(3, "Ann", 12m), new(4, "Zed", 9m),
    ];

    public static string Join<T>(IEnumerable<T> items) => string.Join(" ", items);
}
```

## Operator map

| Task | Operators |
|---|---|
| Filter | `Where`, `OfType`, `Distinct`, `DistinctBy`, `Skip*`, `Take*` |
| Transform | `Select`, `SelectMany`, `Cast`, `Index`, `Zip`, `Chunk` |
| Take one element | `First*`, `Last*`, `Single*`, `ElementAt*`, `DefaultIfEmpty` |
| Check | `Any`, `All`, `Contains`, `SequenceEqual` |
| Compute | `Count`, `Sum`, `Average`, `Min*`, `Max*`, `Aggregate*`, `CountBy` |
| Store | `ToArray`, `ToList`, `ToHashSet`, `ToDictionary`, `ToLookup` |

## Filtering

```csharp
public static (string, string) Where()
{
    var adults = People.Where(p => p.Age >= 30).Select(p => p.Name);
    var evenPositions = People.Where((p, index) => index % 2 == 0).Select(p => p.Name);
    return (Join(adults), Join(evenPositions));      // "Ann Cid Eve", "Ann Cid Eve"
}
```

`Where` has an overload with the element index. `OfType<T>` drops everything that is not a `T`, while `Cast<T>` throws `InvalidCastException`:

```csharp
public static (string, string) OfTypeAndCast()
{
    object?[] mixed = [1, "two", 3, null, 4.0];
    var ints = mixed.OfType<int>();                  // skips everything that is not an int
    string error;
    try { _ = mixed.Cast<int>().ToList(); error = "none"; }
    catch (InvalidCastException e) { error = e.GetType().Name; }
    return (Join(ints), error);                      // "1 3", "InvalidCastException"
}
```

`Distinct` and `DistinctBy` keep the first occurrence:

```csharp
public static (string, string, string) Distinct()
{
    string[] words = ["a", "B", "A", "b", "c"];
    var exact = words.Distinct();
    var ignoreCase = words.Distinct(StringComparer.OrdinalIgnoreCase);
    var firstPerCity = People.DistinctBy(p => p.City).Select(p => p.Name);
    return (Join(exact), Join(ignoreCase), Join(firstPerCity));
}
```

`Skip` and `Take` understand ranges and counting from the end; a negative count is not an error (`Take(-1)` is empty, `Skip(-5)` skips nothing):

```csharp
public static (string, string, string, string) SkipTake()
{
    var numbers = Enumerable.Range(1, 10);
    return (
        Join(numbers.Skip(2).Take(3)),       // "3 4 5"
        Join(numbers.Take(2..5)),            // "3 4 5"
        Join(numbers.Take(^3..)),            // "8 9 10"
        Join(numbers.SkipLast(8)));          // "1 2"
}
```

`TakeWhile` and `SkipWhile` look only at the start, unlike `Where`:

```csharp
public static (string, string, string) While()
{
    int[] data = [1, 2, 9, 1, 2];
    return (
        Join(data.TakeWhile(x => x < 5)),    // stops at the first failure: "1 2"
        Join(data.SkipWhile(x => x < 5)),    // "9 1 2"
        Join(data.Where(x => x < 5)));       // "1 2 1 2"
}
```

## Projection

```csharp
public static (string, string) Select()
{
    var names = People.Select(p => p.Name.ToUpperInvariant());
    var numbered = People.Take(3).Select((p, i) => $"{i + 1}.{p.Name}");
    return (Join(names), Join(numbered));
}
```

`SelectMany` flattens nested sequences:

```csharp
public static (string, string) SelectMany()
{
    string[] lines = ["a b", "", "c"];
    var words = lines.SelectMany(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries));
    var pairs = new[] { 1, 2 }.SelectMany(n => new[] { "x", "y" }, (n, s) => n + s);
    return (Join(words), Join(pairs));               // "a b c", "1x 1y 2x 2y"
}
```

`Index` (.NET 9) gives "number, element" pairs:

```csharp
public static string Index() =>
    Join(new[] { "a", "b" }.Index().Select(x => $"{x.Index}:{x.Item}"));   // "0:a 1:b"
```

`Zip` combines sequences by position and stops at the shortest one:

```csharp
public static (string, string) Zip()
{
    int[] ids = [1, 2, 3];
    string[] names = ["a", "b"];
    var pairs = ids.Zip(names);                       // stops at the shorter input
    var triples = ids.Zip(names, new[] { true, false, true });
    return (Join(pairs), Join(triples));
}
```

`Chunk` cuts into arrays of a given size; `Chunk(0)` is an `ArgumentOutOfRangeException`:

```csharp
public static string Chunk() =>
    string.Join(" | ", Enumerable.Range(1, 7).Chunk(3).Select(chunk => Join(chunk)));
```

## One element

| Operator | Nothing found | More than one found |
|---|---|---|
| `First` | exception | takes the first |
| `FirstOrDefault` | default value | takes the first |
| `Single` | exception | exception |
| `SingleOrDefault` | default value | exception |

```csharp
public static (string, string?, string, string) FirstAndSingle()
{
    var first = People.First(p => p.City == "Rome").Name;          // "Bob"
    var missing = People.FirstOrDefault(p => p.City == "Paris")?.Name;  // null
    var one = People.Single(p => p.Name == "Cid").City;            // "Oslo"
    string error;
    try { _ = People.SingleOrDefault(p => p.City == "Rome"); error = "none"; }
    catch (InvalidOperationException e) { error = e.Message; }     // two elements match
    return (first, missing, one, error);
}
```

`default` for `int` is `0`, and it cannot be told from a found zero; pass a fallback value or use `DefaultIfEmpty`:

```csharp
public static (int, int, int, string) Defaults()
{
    int[] empty = [];
    var zero = empty.FirstOrDefault();                 // default(int): is it a real 0?
    var fallback = empty.FirstOrDefault(-1);           // explicit fallback value
    var last = new[] { 1, 2, 3 }.LastOrDefault(x => x > 5, -1);
    var padded = Join(empty.DefaultIfEmpty(42));
    return (zero, fallback, last, padded);
}
```

`ElementAt` also accepts counting from the end (`^1`):

```csharp
public static (int, int, int, string) ElementAt()
{
    var numbers = Enumerable.Range(10, 5);             // 10..14
    string error;
    try { _ = numbers.ElementAt(5); error = "none"; }
    catch (ArgumentOutOfRangeException e) { error = e.GetType().Name; }
    return (numbers.ElementAt(1), numbers.ElementAt(^1), numbers.ElementAtOrDefault(99), error);
}
```

## Checks

```csharp
public static (bool, bool, bool, bool, bool) Quantifiers()
{
    int[] empty = [];
    return (
        People.Any(p => p.Age > 40),
        People.All(p => p.Age > 18),
        empty.All(x => x > 0),                         // true: nothing contradicts it
        new[] { "A" }.Contains("a", StringComparer.OrdinalIgnoreCase),
        new[] { 1, 2 }.SequenceEqual(new[] { 2, 1 })); // order matters
}
```

`All` for an empty sequence is `true`. `SequenceEqual` takes order into account.

## Aggregation

```csharp
public static (int, int, double, int, int) Basic()
{
    var ages = People.Select(p => p.Age);
    return (ages.Count(), ages.Sum(), ages.Average(), ages.Min(), ages.Max());
}
```

An empty sequence behaves differently: `Sum` gives `0`, while `Max` and `Min` for `int` throw:

```csharp
public static (int, string, int?, int?) Empty()
{
    int[] empty = [];
    int?[] nulls = [null, null];
    string error;
    try { _ = empty.Max(); error = "none"; }
    catch (InvalidOperationException e) { error = e.Message; }
    return (empty.Sum(), error, empty.Max(x => (int?)x), nulls.Sum());   // 0, error, null, 0
}
```

`MinBy` and `MaxBy` return the element, `Min` and `Max` the value:

```csharp
public static (string, string, int) MinMaxBy()
{
    var youngest = People.MinBy(p => p.Age)!.Name;     // first of the equal ones: "Bob"
    var oldest = People.MaxBy(p => p.Age)!.Name;
    var oldestAge = People.Max(p => p.Age);            // Max returns the value, MaxBy the element
    return (youngest, oldest, oldestAge);
}
```

`Aggregate` is an arbitrary fold:

```csharp
public static (int, string, string) Aggregate()
{
    int[] digits = [1, 2, 3, 4];
    var number = digits.Aggregate((acc, d) => acc * 10 + d);                 // 1234
    var trace = digits.Aggregate("0", (acc, d) => $"({acc}+{d})");           // left fold
    var shout = digits.Aggregate(0, (acc, d) => acc + d, sum => $"sum={sum}");
    return (number, trace, shout);
}
```

## Materialization

A query does nothing until it is enumerated; `ToArray` and `ToList` take a snapshot:

```csharp
public static (int, int) Snapshot()
{
    var source = new List<int> { 1, 2, 3 };
    var query = source.Where(x => x > 1);       // nothing runs yet
    var snapshot = query.ToArray();             // runs now
    source.Add(4);
    return (query.Count(), snapshot.Length);    // 3, 2
}
```

`ToDictionary` throws `ArgumentException` on a repeated key:

```csharp
public static (string, string, int) Dictionaries()
{
    var byName = People.ToDictionary(p => p.Name, p => p.Age, StringComparer.OrdinalIgnoreCase);
    string error;
    try { _ = People.ToDictionary(p => p.City); error = "none"; }
    catch (ArgumentException e) { error = e.Message; }   // duplicate key
    var fromPairs = People.CountBy(p => p.City).ToDictionary();
    return (byName["ANN"].ToString(), error, fromPairs["Rome"]);
}
```

```csharp
public static (int, bool) HashSet()
{
    var cities = People.Select(p => p.City).ToHashSet();
    return (cities.Count, cities.Contains("Oslo"));
}
```

## Beginner mistakes

- `Count() > 0` instead of `Any()`.
- `First` where the element may be missing.
- `Single` "just in case" when `First` is enough: it reads further.
- Enumerating a query again instead of `ToList()`.
- `Max` of an empty `int` sequence.

## Related materials

- Prerequisites: [07 · LINQ](../07-linq/basics.en.md)
- Next: [advanced theory](advanced.en.md)
- Nearby: [06a · .NET collections reference](../06a-collections-catalog/overview.en.md), [09 · Delegates and lambdas](../09-delegates-events-lambdas/overview.en.md)

## Sources

- [Enumerable class](https://learn.microsoft.com/dotnet/api/system.linq.enumerable)
- [Standard query operators overview](https://learn.microsoft.com/dotnet/csharp/linq/standard-query-operators/)
