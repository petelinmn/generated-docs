---
title: "Справочник коллекций .NET: базовая теория"
lang: ru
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

# Справочник коллекций .NET: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [06 · Коллекции и обобщения](../06-collections-and-generics/basics.ru.md) — `List<T>`, `Dictionary<TKey,TValue>`, интерфейсы коллекций, выражения коллекций · **Время:** ~2 ч

Модуль 06 объясняет основные коллекции и обобщения. Здесь собраны **все** коллекции стандартной библиотеки .NET 11: для каждой — что это, когда брать и минимальный пример. Сценарии разобраны в [продвинутой теории](advanced.ru.md), внутреннее устройство — в [экспертной](expert.ru.md). Все примеры лежат в [code/Examples](code/Examples/Ex01_Sequences.cs) и проверены тестами (`dotnet test` в `code/`).

## Карта коллекций

Коллекции .NET живут в шести пространствах имён:

| Пространство имён | Что там | Когда брать |
|---|---|---|
| `System.Collections.Generic` | `List<T>`, `Dictionary`, `HashSet`, `Queue`, `Stack`, `PriorityQueue`, `LinkedList`, отсортированные и `OrderedDictionary` | по умолчанию, в одном потоке |
| `System.Collections.ObjectModel` | `Collection<T>`, `ObservableCollection<T>`, `KeyedCollection`, `ReadOnly*` | свой тип коллекции, уведомления об изменениях, обёртки только для чтения |
| `System.Collections.Immutable` | `ImmutableArray`, `ImmutableList`, `ImmutableDictionary` и другие | значения, которые никто не меняет: снимки, общие данные между потоками |
| `System.Collections.Frozen` | `FrozenDictionary`, `FrozenSet` | создать один раз, читать очень часто |
| `System.Collections.Concurrent` | `ConcurrentDictionary`, `ConcurrentQueue`, `ConcurrentStack`, `ConcurrentBag`, `BlockingCollection` | одновременный доступ из нескольких потоков |
| `System.Collections`, `System.Collections.Specialized` | `ArrayList`, `Hashtable`, `BitArray`, `NameValueCollection`, `BitVector32` | старый код и несколько узких задач |

Рядом стоят типы, которые формально не коллекции, но решают те же задачи: массивы `T[]`, `Span<T>` и `Memory<T>` ([модуль 12a](../12a-span-and-memory/basics.ru.md)), каналы `Channel<T>` ([модуль 18](../18-concurrency/basics.ru.md)), пул массивов `ArrayPool<T>` ([модуль 19](../19-performance/overview.ru.md)).

## Последовательности: массив, `List<T>`, `LinkedList<T>`

**Массив `T[]`** — непрерывный блок фиксированной длины. Самый быстрый доступ по индексу, никаких накладных расходов. Брать, когда размер известен заранее.

**`List<T>`** — массив, который растёт сам. Коллекция по умолчанию для «упорядоченного набора элементов». Ёмкость удваивается: 4, 8, 16, 32…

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

`CapacityHistory(40)` возвращает `[4, 8, 16, 32, 64]`. Если число элементов известно, передайте его в конструктор: `new List<T>(count)` — и копирований не будет.

Удаление по условию — одним проходом через `RemoveAll`, а не `Remove` в цикле (тот сдвигает хвост при каждом удалении):

```csharp
// RemoveAll compacts in one pass: O(n). Remove inside a loop is O(n^2).
public static List<int> WithoutEven(IEnumerable<int> source)
{
    var list = new List<int>(source);
    list.RemoveAll(x => x % 2 == 0);
    return list;
}
```

**`LinkedList<T>`** — двусвязный список узлов `LinkedListNode<T>`. Вставка и удаление за O(1), **если у вас уже есть узел**. Поиск узла — O(n), индекса нет. Нужен редко: в основном для LRU-кэша ([упражнение 3](exercises.ru.md)) и очередей, из которых удаляют из середины.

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

**`ArraySegment<T>`** — окно в массив без копирования; запись через него меняет исходный массив. В новом коде вместо него обычно берут `Span<T>`.

```csharp
// ArraySegment<T> is a view: writes go to the original array.
public static int[] DoubleMiddle(int[] data)
{
    var middle = new ArraySegment<int>(data, 1, data.Length - 2);
    for (var i = 0; i < middle.Count; i++) middle[i] *= 2;
    return data;
}
```

## Очереди и стеки

| Тип | Порядок | Основные операции |
|---|---|---|
| `Queue<T>` | FIFO: первым пришёл — первым ушёл | `Enqueue`, `Dequeue`, `TryDequeue`, `Peek` |
| `Stack<T>` | LIFO: последним пришёл — первым ушёл | `Push`, `Pop`, `TryPop`, `Peek` |
| `PriorityQueue<TElement, TPriority>` | по приоритету, наименьший первым | `Enqueue(e, p)`, `Dequeue`, `TryDequeue(out e, out p)` |

Очередь даёт обход в ширину — кратчайший путь в шагах:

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

Стек — проверка скобок: последняя открытая должна закрыться первой.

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

`PriorityQueue` — минимальная куча (min-heap): `Dequeue` возвращает элемент с наименьшим приоритетом. Для «наибольший первым» передайте обратный компаратор:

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

`PriorityQueue` не реализует `IEnumerable<T>` в порядке приоритетов: свойство `UnorderedItems` отдаёт элементы в порядке массива кучи.

## Словари

| Тип | Порядок ключей | Поиск | Когда |
|---|---|---|---|
| `Dictionary<TKey, TValue>` | не гарантирован | O(1) | по умолчанию |
| `SortedDictionary<TKey, TValue>` | по возрастанию | O(log n) | нужен порядок ключей, много вставок |
| `SortedList<TKey, TValue>` | по возрастанию, есть индекс | O(log n) | нужен порядок, данные почти не меняются, важна память |
| `OrderedDictionary<TKey, TValue>` | порядок вставки, есть индекс | O(1) | важен порядок добавления (.NET 9+) |
| `ILookup<TKey, TElement>` | порядок появления | O(1) | один ключ → много значений, только чтение |

Подсчёт слов — одним обращением к хеш-таблице на слово:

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

Отсортированные словари:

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

`OrderedDictionary<TKey, TValue>` помнит порядок вставки и даёт доступ по позиции. Обратите внимание: индексатор `steps[...]` — по **ключу**, по позиции — `GetAt`:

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

Результат: `restore,build,test | [2]=test:6 | IndexOf(build)=1`.

`ToLookup` группирует один раз; отсутствующий ключ даёт пустую последовательность, а не исключение:

```csharp
// ILookup: one key -> many values; a missing key gives an empty sequence, not an exception.
public static (int Words, int Missing) ByFirstLetter(string[] words)
{
    var byLetter = words.ToLookup(w => char.ToLowerInvariant(w[0]));
    return (byLetter['a'].Count(), byLetter['z'].Count());
}
```

## Множества

| Тип | Порядок | Когда |
|---|---|---|
| `HashSet<T>` | не гарантирован | уникальность, быстрая проверка `Contains`, операции над множествами |
| `SortedSet<T>` | по возрастанию | уникальные и упорядоченные, диапазоны, `Min`/`Max` |
| `BitArray` | по индексу | множество чисел `0..n` или флаги: один бит на элемент |

Операции над множествами меняют объект, у которого их вызвали:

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

`HashSet<T>.Add` возвращает `false`, если элемент уже есть, — удобно для дедупликации ([упражнение 1](exercises.ru.md)).

`BitArray` — решето Эратосфена: один бит на число.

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

## ObjectModel: свои коллекции и уведомления

- **`Collection<T>`** — базовый класс для своей коллекции: переопределите `InsertItem`, `SetItem`, `RemoveItem`, `ClearItems` — и все пути изменения пройдут через вашу проверку.
- **`ObservableCollection<T>`** — событие `CollectionChanged` при каждом изменении: привязка данных в WPF, MAUI, Avalonia.
- **`KeyedCollection<TKey, TItem>`** — список с индексом по ключу, который берётся из самого элемента.
- **`ReadOnlyCollection<T>`, `ReadOnlyDictionary<TKey, TValue>`, `ReadOnlySet<T>`** (.NET 9+) — обёртки только для чтения поверх изменяемой коллекции.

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

Обёртка только для чтения — **представление**, а не копия: она видит изменения источника.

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

`ViewVersusCopy()` возвращает `(3, 2)`.

## Неизменяемые коллекции

`System.Collections.Immutable` — коллекции, которые нельзя изменить после создания. «Изменение» возвращает новую коллекцию, старая остаётся прежней:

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

Результат: `(3, 4, 3)`. Главные типы:

| Тип | Устройство | Когда |
|---|---|---|
| `ImmutableArray<T>` | структура-обёртка над массивом | читать часто, менять редко; самый быстрый доступ |
| `ImmutableList<T>` | сбалансированное дерево | частые «изменения» больших списков |
| `ImmutableDictionary`, `ImmutableHashSet` | дерево хеш-корзин | словарь или множество-снимок |
| `ImmutableSortedDictionary`, `ImmutableSortedSet` | сбалансированное дерево | то же с порядком ключей |
| `ImmutableQueue`, `ImmutableStack` | связные узлы | неизменяемые FIFO и LIFO |

## Замороженные коллекции

`FrozenDictionary<TKey, TValue>` и `FrozenSet<T>` (.NET 8+) — коллекции только для чтения, оптимизированные под поиск. Создание дороже, чем у `Dictionary`, поиск — быстрее. Брать для данных, которые собираются один раз при старте и читаются всё время работы:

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

## Потокобезопасные коллекции

| Тип | Что это |
|---|---|
| `ConcurrentDictionary<TKey, TValue>` | словарь для нескольких потоков; атомарные `GetOrAdd`, `AddOrUpdate`, `TryRemove` |
| `ConcurrentQueue<T>` | FIFO без блокировок |
| `ConcurrentStack<T>` | LIFO без блокировок |
| `ConcurrentBag<T>` | неупорядоченный «мешок»: быстрее всего, когда поток сам кладёт и сам забирает |
| `BlockingCollection<T>` | обёртка производитель–потребитель: ограниченная ёмкость, блокирующие `Add`/`Take` |

Обычный `Dictionary` или `List` при записи из нескольких потоков может испортить внутреннее состояние. Подробнее о многопоточности — в [модуле 18](../18-concurrency/basics.ru.md).

## Необобщённые коллекции

`ArrayList`, `Hashtable`, `Queue`, `Stack`, `SortedList` из `System.Collections` хранят `object`: значимые типы упаковываются (boxing), проверки типов нет. В новом коде их заменяют обобщённые аналоги. Из этого набора полезны до сих пор:

- `BitArray` — компактный набор битов;
- `NameValueCollection` — несколько значений на ключ без учёта регистра (строки запроса, заголовки);
- `BitVector32` — 32 бита в структуре с именованными секциями.

```csharp
// Hashtable stores object: value types are boxed, a missing key returns null instead of throwing.
public static (object? Missing, bool Boxed) HashtableBehaviour()
{
    var table = new Hashtable { ["port"] = 8080 };
    return (table["host"], table["port"] is int);
}
```

`Hashtable` возвращает `null` для отсутствующего ключа, а `Dictionary` бросает `KeyNotFoundException`.

## Какую коллекцию выбрать

```mermaid
flowchart TD
    A[Нужна коллекция] --> B{Несколько потоков пишут?}
    B -- да --> C[Concurrent* или Channel]
    B -- нет --> D{Данные меняются после создания?}
    D -- нет --> E{Только поиск по ключу?}
    E -- да --> F[FrozenDictionary / FrozenSet]
    E -- нет --> G[ImmutableArray]
    D -- да --> H{Поиск по ключу?}
    H -- да --> I{Нужен порядок?}
    I -- нет --> J[Dictionary / HashSet]
    I -- порядок вставки --> K[OrderedDictionary]
    I -- по ключу --> L[SortedDictionary / SortedSet]
    H -- нет --> M{Порядок обработки?}
    M -- FIFO --> N[Queue]
    M -- LIFO --> O[Stack]
    M -- по приоритету --> P[PriorityQueue]
    M -- по индексу --> Q[List / массив]
```

## Ошибки новичка

- ❌ `List.Contains` в цикле для уникальности → ✅ `HashSet<T>`: O(1) вместо O(n) на проверку.
- ❌ `LinkedList<T>` «потому что вставка O(1)» → ✅ почти всегда быстрее `List<T>`: поиск узла всё равно O(n), а узлы разбросаны по памяти.
- ❌ Ждать, что `Dictionary` и `HashSet` сохранят порядок добавления → ✅ `OrderedDictionary` или отдельный `List`.
- ❌ Индексатор `OrderedDictionary<int, T>` как позиция → ✅ он ищет по ключу; позиция — `GetAt`.
- ❌ `ImmutableList.Add` без присваивания результата → ✅ `list = list.Add(x)`.
- ❌ `List<T>` или `Dictionary` из нескольких потоков → ✅ `Concurrent*` или блокировка.
- ❌ `ArrayList` и `Hashtable` в новом коде → ✅ `List<T>` и `Dictionary<TKey, TValue>`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — сценарии и рецепты для каждой коллекции
- Основы коллекций и обобщений: [06 · Коллекции и обобщения](../06-collections-and-generics/overview.ru.md)
- Запросы к коллекциям: [07 · LINQ](../07-linq/overview.ru.md)
- Потокобезопасные коллекции и каналы: [18 · Многопоточность](../18-concurrency/overview.ru.md)
- Структуры данных без привязки к языку: [стеки, очереди, хеш-таблицы](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.ru.md), [кучи и очереди с приоритетом](../../../algorithms/modules/07-heaps-and-priority-queues/overview.ru.md)

## Источники

- [Collections and data structures (.NET)](https://learn.microsoft.com/dotnet/standard/collections/)
- [Selecting a collection class](https://learn.microsoft.com/dotnet/standard/collections/selecting-a-collection-class)
- [System.Collections.Generic namespace](https://learn.microsoft.com/dotnet/api/system.collections.generic)
- [System.Collections.Immutable namespace](https://learn.microsoft.com/dotnet/api/system.collections.immutable)
- [System.Collections.Frozen namespace](https://learn.microsoft.com/dotnet/api/system.collections.frozen)
- [Thread-safe collections](https://learn.microsoft.com/dotnet/standard/collections/thread-safe/)
