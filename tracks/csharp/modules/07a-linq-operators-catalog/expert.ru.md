---
title: "Каталог операторов LINQ: экспертная теория"
lang: ru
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

# Каталог операторов LINQ: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md), [07 · экспертная](../07-linq/expert.ru.md) · **Время:** ~3 ч

Как выполняются операторы, какие у них быстрые пути, сколько они стоят; полная таблица; подвохи; code review; вопросы. Замеры — .NET 11, x64, Windows 11, Release.

## Под капотом

### Поток и буфер

Потоковый оператор отдаёт элемент, как только получил. Каждый элемент проходит всю цепочку целиком:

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

Результат: `Streaming` — `yield1 got10 yield2 got20 yield3 got30`; `Buffering` — `yield1 yield2 yield3 got3 got2 got1`.

Сколько элементов источника читает операция (источник из 100 элементов):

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

### Быстрые пути

Операторы проверяют тип источника и объединяют итераторы: у `Where(…).Select(…)` над массивом один общий итератор, у `OrderBy` — отдельный, умеющий `First`, `Take` и `ElementAt` без полной сортировки. На 100 000 элементов `OrderBy(…).ToArray()` сделал 1 847 176 сравнений, `OrderBy(…).First()` — 99 999, `Take(10)` — 161 463. Исключение — `First(предикат)` после `OrderBy`: сортируется всё.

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

Вызовется ли селектор, зависит от оператора:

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

### Два варианта System.Linq

У `System.Linq` есть режим экономии размера (`System.Linq.Enumerable.IsSizeOptimized`), который убирает часть быстрых путей. Он включён, в частности, у file-based приложений (`dotnet run app.cs`), где по умолчанию `PublishAot=true`. Проверено запуском:

| Выражение (100 элементов, `F` — селектор) | Обычная сборка | `IsSizeOptimized` |
|---|---|---|
| вызовов `F` в `arr.Select(F).Last()` | 1 | 100 |
| вызовов `F` в `arr.Select(F).ElementAt(50)` | 1 | 51 |
| вызовов `F` в `arr.Select(F).Any()` | 0 | 1 |
| `OrderBy(…).First()` | линейный проход | полная сортировка |

Вывод: **не закладывайтесь на количество вызовов лямбд** и измеряйте в той конфигурации, которую публикуете. В file-based приложении режим отключает `#:property PublishAot=false`.

### Проверки сразу, работа потом

Аргументы стандартных операторов проверяются при вызове, лямбды выполняются при перечислении:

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

## Стоимость

10 000 элементов `int`; лучший из пяти прогонов, смотрите на порядок.

| Операция | Время | Выделено |
|---|---|---|
| `Sum()` массива | 1 мкс | 0 |
| `MinBy` / `OrderBy(…).First()` | 4,8 / 14 мкс | 0 / 88 Б |
| `Select(…).ToArray()` | 7,4 мкс | 40 КБ |
| `Where(…).Select(…).ToList()` / цикл с `List` | 41 / 47 мкс | 20 / 66 КБ |
| `Where(p).Count()` / `Count(p)` | 27 / 47 мкс | 48 Б / 0 |
| `OrderBy(…).ToArray()` / `Order()` / `Array.Sort` копии | 1,7 / 0,60 / 0,59 мс | 160 / 40 / 40 КБ |
| `OrderBy(…).Take(10)` | 0,19 мс | 120 КБ |
| `GroupBy(…).Count()` / `CountBy(…).Count()` | 0,33 / 0,08 мс | 305 / 73 КБ |
| 100 поисков: `List.Contains` / `HashSet.Contains` | 11 / 0,27 мкс | 0 |

`Order()` почти равен `Array.Sort`, а `OrderBy` по ключу заметно дороже. LINQ может быть не медленнее наивного цикла: он знает размер и использует удобные буферы.

## Справочник: все операторы Enumerable

«Отложен» — ничего не делает до перечисления; «буфер» — до первого результата читает всю последовательность.

| Операторы | Выполнение |
|---|---|
| `Where`, `Select`, `SelectMany`, `OfType`, `Cast`, `Index`, `Zip`, `Chunk` | отложен, поток (`Chunk` копит один кусок) |
| `Skip`, `SkipWhile`, `SkipLast`, `Take`, `TakeWhile` | отложен, поток (`SkipLast` держит окно) |
| `TakeLast` | отложен, буфер последних `n` |
| `Distinct`, `DistinctBy`, `Union`, `UnionBy` | отложен, поток, помнит увиденное |
| `Except`, `ExceptBy`, `Intersect`, `IntersectBy` | отложен, сначала читает вторую последовательность |
| `Concat`, `Append`, `Prepend`, `DefaultIfEmpty`, `AsEnumerable` | отложен, поток |
| `Join`, `LeftJoin` | отложен, читает всю правую, левую — потоком |
| `GroupJoin`, `RightJoin`, `FullJoin` | отложен, строит поиск по одной из сторон |
| `GroupBy`, `CountBy`, `AggregateBy`, `OrderBy`, `OrderByDescending`, `Order`, `OrderDescending`, `ThenBy`, `ThenByDescending`, `Reverse`, `Shuffle` | отложен, буфер |
| `Range`, `Repeat`, `Empty`, `Sequence`, `InfiniteSequence` | генераторы, отложены |
| `First`, `FirstOrDefault`, `ElementAt`, `ElementAtOrDefault`, `Any`, `All`, `Contains`, `Single`, `SingleOrDefault`, `SequenceEqual` | сразу, могут остановиться раньше |
| `Last`, `LastOrDefault`, `Count`, `LongCount`, `TryGetNonEnumeratedCount` | сразу; могут не перечислять, если знают размер |
| `Sum`, `Average`, `Min`, `Max`, `MinBy`, `MaxBy`, `Aggregate` | сразу, весь источник |
| `ToArray`, `ToList`, `ToHashSet`, `ToDictionary`, `ToLookup` | сразу, весь источник |

Многие операторы имеют несколько перегрузок; у операторов со сравнением есть перегрузка с `IEqualityComparer<T>` или `IComparer<T>`.

## Подвохи

### Contains у HashSet

`HashSet` со своим компаратором: `Contains` использует его, даже если переменная имеет тип `IEnumerable<string>`. Но после `Where` компаратор теряется, и `Contains("a")` вернёт `False` для `"A"`.

### Reverse отложен

`list.AsEnumerable().Reverse()` читает список при перечислении: элементы, добавленные после вызова, тоже попадут в результат. А `list.Reverse()` без `AsEnumerable` — это метод `List<T>`, меняющий список на месте.

### Изменение источника во время запроса

`foreach (var x in list.Where(…)) list.Add(…)` бросает `InvalidOperationException` (`Collection was modified`).

### Single читает дальше первого совпадения

Он ищет второе: при одном совпадении читает весь источник.

### Join и пустая левая сторона

Если левая последовательность пуста, правая не читается; иначе читается целиком до первого результата.

### Average не переполняется там, где Sum переполняется

`Average` двух `int.MaxValue` — `2147483647`, а `Sum` бросает `OverflowException`.

## Чек-лист code review

1. Запрос не перечисляется дважды (особенно поверх базы или файла).
2. Нет `OrderBy(…).First()` там, где нужен `MinBy`, и нет повторного `OrderBy`.
3. Нет линейного поиска внутри `Where`/`Select` по большой коллекции.
4. Нет побочных эффектов в лямбдах.
5. Пустая последовательность обработана (`First`, `Max`, `Average`).
6. `IQueryable` не материализуется раньше фильтров.
7. Ключ в `ToDictionary` действительно уникален.

### Пример ревью

Задача: три крупнейших клиента по сумме заказов.

```csharp
var top = orders
    .Select(o => o.Customer)
    .Distinct()
    .Select(c => new { Name = c, Total = orders.Where(o => o.Customer == c).Sum(o => o.Total) })
    .OrderBy(x => x.Total)
    .Reverse()
    .Take(3);
```

Замечания ревьюера:

1. **Квадратичное время:** для каждого клиента снова читаются все заказы.
2. **`OrderBy` + `Reverse`** вместо `OrderByDescending`; равные суммы окажутся в обратном порядке.
3. **Отложенный результат** наружу: каждое чтение повторяет расчёт.

Исправление:

```csharp
var top = orders
    .AggregateBy(o => o.Customer, 0m, (sum, o) => sum + o.Total)
    .OrderByDescending(pair => pair.Value)
    .Take(3)
    .Select(pair => new { Name = pair.Key, Total = pair.Value })
    .ToList();
```

На данных `Ann 30, Cid 5, Ann 12, Zed 9` оба варианта дают `Ann:42, Zed:9, Cid:5`.

## Компромиссы и альтернативы

| Выбор | За | Против |
|---|---|---|
| LINQ против цикла | читаемость, быстрые пути | делегаты и итераторы, в горячем коде нужны замеры |
| `ToLookup` против `GroupBy` | строится один раз, поиск по ключу | выполняется сразу |
| `OrderBy.Take(n)` против `PriorityQueue` | просто | `PriorityQueue` позволяет хранить только `n` элементов |
| `TensorPrimitives` против `Sum`/`Max` | SIMD для `float` | отдельный пакет |

## Вопросы с собеседований

<details>
<summary>1. Что такое отложенное выполнение?</summary>

Запрос описывает вычисление и выполняется при перечислении; каждое перечисление повторяет работу.

</details>

<details>
<summary>2. Чем `Select` отличается от `SelectMany`?</summary>

`Select` даёт один результат на элемент, `SelectMany` разворачивает последовательность из каждого элемента.

</details>

<details>
<summary>3. `First` или `Single`?</summary>

`Single` проверяет, что элемент один, и потому читает дальше; `First` останавливается на первом.

</details>

<details>
<summary>4. Что делает `OrderBy(…).OrderBy(…)`? (с подвохом)</summary>

Второй вызов сортирует заново по своему ключу; первый порядок остаётся лишь внутри равных ключей благодаря устойчивости.

</details>

<details>
<summary>5. Какие операторы буферизуют источник?</summary>

`OrderBy`, `Reverse`, `GroupBy`, `CountBy`, `Shuffle`, `TakeLast` (окно), `To…`.

</details>

<details>
<summary>6. Всегда ли `OrderBy().First()` обходится без сортировки?</summary>

Нет: обычная сборка делает линейный проход, а сборка с `IsSizeOptimized` — полную сортировку.

</details>

<details>
<summary>7. `IEnumerable` или `IQueryable`?</summary>

Первый выполняет делегаты в памяти, второй передаёт дерево выражений провайдеру.

</details>

<details>
<summary>8. Почему итератор с `yield` не проверяет аргументы сразу?</summary>

Тело выполняется только при первом `MoveNext`; проверку выносят в метод-обёртку.

</details>

<details>
<summary>9. Что вернёт `Max` пустой `int[]` и пустой `int?[]`?</summary>

Первый бросит `InvalidOperationException`, второй вернёт `null`.

</details>

<details>
<summary>10. Как сделать левое соединение?</summary>

С .NET 10 — `LeftJoin`; раньше — `GroupJoin` + `SelectMany` + `DefaultIfEmpty`.

</details>

<details>
<summary>11. Что дешевле для подсчёта по ключу: `GroupBy` или `CountBy`?</summary>

`CountBy`: он не хранит элементы групп (73 КБ против 305 КБ в замере).

</details>

<details>
<summary>12. Можно ли рассчитывать на вызов селектора?</summary>

Не стоит: количество вызовов — деталь реализации, зависящая от источника, оператора и сборки.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| есть ли элементы | `Any()` |
| минимум вместе с элементом | `MinBy` |
| счётчики по ключу | `CountBy` |
| суммы по ключу | `AggregateBy` |
| поиск по ключу много раз | `ToDictionary` / `ToLookup` |
| порции | `Chunk` |
| номер и элемент | `Index` |
| левое и полное соединение | `LeftJoin`, `FullJoin` |

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md)
- Самопроверка: [квиз](quiz.ru.md), [упражнения](exercises.ru.md)
- Рядом: [19 · Производительность](../19-performance/expert.ru.md), [20 · Рефлексия и генераторы кода](../20-reflection-and-source-generators/overview.ru.md)

## Источники

- [Enumerable class](https://learn.microsoft.com/dotnet/api/system.linq.enumerable)
- [Deferred execution and lazy evaluation](https://learn.microsoft.com/dotnet/standard/linq/deferred-execution-lazy-evaluation)
- [dotnet/runtime: System.Linq](https://github.com/dotnet/runtime/tree/main/src/libraries/System.Linq/src/System/Linq)
- [File-based apps](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps)
