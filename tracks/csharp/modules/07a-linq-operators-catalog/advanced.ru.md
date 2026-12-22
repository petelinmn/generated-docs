---
title: "Каталог операторов LINQ: продвинутая теория"
lang: ru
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

# Каталог операторов LINQ: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~3 ч

Сортировка, группировка и соединения, множества, генерация, свои операторы, асинхронные потоки и `IQueryable`.

## Когда появились новые операторы

| Версия | Операторы |
|---|---|
| .NET 7 | `Order`, `OrderDescending` |
| .NET 9 | `CountBy`, `AggregateBy`, `Index` |
| .NET 10 | `LeftJoin`, `RightJoin`, `Shuffle`, `Sequence`, `InfiniteSequence`; асинхронные операторы в стандартной библиотеке |
| .NET 11 | `FullJoin`; соединения без селектора результата (кортежи) |

## Сортировка

```csharp
public static string OrderBy() =>
    Join(People.OrderBy(p => p.City).ThenByDescending(p => p.Age).Select(p => p.Name));   // "Dee Cid Ann Eve Bob"
```

`Order` и `OrderDescending` сортируют сами элементы:

```csharp
public static (string, string, string) Order()
{
    int[] data = [3, 1, 2];
    string[] words = ["b", "A", "a", "B"];
    return (Join(data.Order()), Join(data.OrderDescending()), Join(words.Order(StringComparer.Ordinal)));
}
```

Сортировка **устойчивая**: равные ключи сохраняют исходный порядок.

```csharp
public static string Stable() =>
    // equal keys keep their original relative order
    Join(People.OrderBy(p => p.Age).Select(p => p.Name));              // "Bob Dee Ann Eve Cid"
```

Второй `OrderBy` начинает сортировку заново; для второго ключа нужен `ThenBy`. В примере результаты совпали только из-за подобранных данных и устойчивости:

```csharp
public static (string, string) SecondOrderBy()
{
    var wrong = People.OrderBy(p => p.City).OrderBy(p => p.Age);        // replaces the city order
    var right = People.OrderBy(p => p.Age).ThenBy(p => p.City);
    return (Join(wrong.Select(p => p.Name)), Join(right.Select(p => p.Name)));
}
```

`Reverse` разворачивает, `Shuffle` перемешивает (не для секретов):

```csharp
public static (string, bool) ReverseAndShuffle()
{
    var numbers = Enumerable.Range(1, 5).ToList();
    var shuffled = numbers.Shuffle().ToList();          // random order, not cryptographically secure
    return (Join(numbers.AsEnumerable().Reverse()), shuffled.Order().SequenceEqual(numbers));
}
```

`null` при сортировке по возрастанию идёт первым.

## Группировка

```csharp
public static (string, string) GroupBy()
{
    var groups = People.GroupBy(p => p.City)
        .Select(g => $"{g.Key}:{Join(g.Select(p => p.Name))}");
    var summary = People.GroupBy(p => p.City, p => p.Age, (city, ages) => $"{city}:{ages.Sum()}");
    return (string.Join("; ", groups), Join(summary));
}
```

`GroupBy` отложен, но при первом чтении читает весь источник. `ToLookup` строит то же самое сразу; отсутствующий ключ даёт пустую группу, а не исключение:

```csharp
public static (int, int, bool) Lookup()
{
    var lookup = Orders.ToLookup(o => o.Customer);       // built immediately
    return (lookup["Ann"].Count(), lookup["Nobody"].Count(), lookup.Contains("Zed"));   // 2, 0, true
}
```

Если нужны только счётчики или суммы по ключу, берите `CountBy` и `AggregateBy`: они не хранят элементы групп.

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

## Соединения

| Оператор | Что остаётся | Отсутствующая сторона |
|---|---|---|
| `Join` | только совпавшие пары | — |
| `GroupJoin` | каждый элемент слева и его группа | пустая группа |
| `LeftJoin` | все слева | `null` справа |
| `RightJoin` | все справа | `null` слева |
| `FullJoin` | все с обеих сторон | `null` с любой |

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

Порядок результата: у `RightJoin` — порядок правой последовательности, у `FullJoin` — сначала левая, затем несовпавшие справа. В .NET 11 селектор результата можно не писать:

```csharp
public static string TupleJoin() =>
    // without a result selector the operator returns (Outer, Inner) tuples
    Join(People.Take(1).Join(Orders, p => p.Name, o => o.Customer)
        .Select(pair => $"{pair.Outer.Name}-{pair.Inner.Id}"));
```

## Множества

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

`Union`, `Intersect` и `Except` убирают дубликаты, `Concat` — нет. Версии `…By` сравнивают по ключу; у `ExceptBy` и `IntersectBy` второй аргумент — **последовательность ключей**:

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

## Генерация

```csharp
public static (string, string, int) RangeRepeatEmpty() =>
    (Join(Enumerable.Range(5, 3)), Join(Enumerable.Repeat("ha", 3)), Enumerable.Empty<int>().Count());
```

`Sequence` строит арифметическую прогрессию с включённым концом, `InfiniteSequence` — бесконечную:

```csharp
public static (string, string, string) Sequences() =>
    (
        Join(Enumerable.Sequence(0, 10, 3)),                  // end is inclusive: "0 3 6 9"
        Join(Enumerable.Sequence(5, 1, -2)),                  // "5 3 1"
        Join(Enumerable.InfiniteSequence(1L, 10L).Take(3)));  // "1 11 21"
```

Нулевой шаг или шаг «не в ту сторону» у `Sequence` — `ArgumentOutOfRangeException`.

## Узнать размер без перечисления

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

## Свои операторы

Свой оператор — это метод расширения. Проверки аргументов должны выполняться сразу, поэтому итератор выносят в локальную функцию:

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

## Асинхронные потоки

Для `IAsyncEnumerable<T>` есть те же операторы; терминальные получают суффикс `Async`, а лямбды могут быть асинхронными и принимать `CancellationToken`:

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

`Queryable` повторяет операторы, но принимает **деревья выражений**: запрос — это данные, которые провайдер переводит, например, в SQL.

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

`AsEnumerable` переключает на LINQ to Objects: всё после него выполняется в памяти.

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

## Лучшие практики

- Фильтруйте до сортировки и проекции.
- Для поиска по ключу один раз постройте `ToDictionary` или `ToLookup`.
- `MinBy` вместо `OrderBy(…).First()`, `CountBy` вместо `GroupBy(…).Count()`.
- Возвращайте из API материализованную коллекцию, если источник нельзя читать повторно.
- Не меняйте внешнее состояние внутри `Where` и `Select`.

## Частые ошибки

| Ошибка | Последствие | Исправление |
|---|---|---|
| `OrderBy(a).OrderBy(b)` | первый порядок заменён | `ThenBy` |
| `list.Contains` внутри `Where` | квадратичное время | `HashSet` |
| `Except` как «удалить элементы» | пропадают и дубликаты | `Where` с `HashSet` |
| `ToDictionary` на неуникальном ключе | `ArgumentException` | `ToLookup` |
| ранний `AsEnumerable` | из базы читается лишнее | переключаться после фильтров |

## Связанные материалы

- Назад: [базовая теория](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- Рядом: [10a · Асинхронность в .NET](../10a-async-catalog/overview.ru.md), [15 · EF Core](../15-ef-core/overview.ru.md), [соединения в SQL](../../../postgresql/modules/04-joins-and-subqueries/overview.ru.md)

## Источники

- [Join operations](https://learn.microsoft.com/dotnet/csharp/linq/standard-query-operators/join-operations)
- [Grouping data](https://learn.microsoft.com/dotnet/csharp/linq/standard-query-operators/grouping-data)
- [AsyncEnumerable class](https://learn.microsoft.com/dotnet/api/system.linq.asyncenumerable)
- [Queryable class](https://learn.microsoft.com/dotnet/api/system.linq.queryable)
