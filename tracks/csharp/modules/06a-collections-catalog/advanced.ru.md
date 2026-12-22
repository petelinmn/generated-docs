---
title: "Справочник коллекций .NET: продвинутая теория"
lang: ru
track: csharp
kind: module
doc: advanced
slug: 06a-collections-catalog
part: 1
tags: [collections, dictionary, priority-queue, sorted-collections, immutable-collections, frozen-collections, concurrent-collections, collections-marshal, alternate-lookup]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Справочник коллекций .NET: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Здесь — сценарии: какую коллекцию брать под задачу, как не платить лишнего и где коллекции ломаются. Ёмкость `List<T>`, изменение при обходе и вариантность разобраны в [модуле 06](../06-collections-and-generics/advanced.ru.md) и здесь не повторяются.

## Сложность основных операций

| Коллекция | Доступ по индексу | Поиск | Добавление | Удаление | Память на элемент |
|---|---|---|---|---|---|
| `T[]` | O(1) | O(n) | — | — | только элемент |
| `List<T>` | O(1) | O(n) | O(1) в конец (аморт.), O(n) в середину | O(n) | элемент + запас ёмкости |
| `LinkedList<T>` | — | O(n) | O(1) рядом с узлом | O(1) по узлу | узел: элемент + 3 ссылки + заголовок объекта |
| `Queue<T>`, `Stack<T>` | — | O(n) | O(1) аморт. | O(1) | как у `List<T>` |
| `PriorityQueue<E, P>` | — | O(n) | O(log n) | O(log n) минимум | пара (E, P) |
| `Dictionary`, `HashSet` | — | O(1) | O(1) аморт. | O(1) | запись: хеш, ссылка на следующую, ключ, значение + корзина |
| `OrderedDictionary` | O(1) | O(1) | O(1) в конец | O(n) | как у `Dictionary` |
| `SortedDictionary`, `SortedSet` | — | O(log n) | O(log n) | O(log n) | узел дерева |
| `SortedList` | O(1) | O(log n) | O(n) | O(n) | два массива, без запаса на узлы |
| `ImmutableArray<T>` | O(1) | O(n) | O(n) — копия | O(n) — копия | как у массива |
| `ImmutableList<T>` | O(log n) | O(n) | O(log n) | O(log n) | узел дерева |
| `ImmutableDictionary` | — | O(log n) | O(log n) | O(log n) | узел дерева + корзина |
| `FrozenDictionary`, `FrozenSet` | — | O(1), быстрее `Dictionary` | — | — | подбирается при создании |
| `ConcurrentDictionary` | — | O(1) без блокировок | O(1) с блокировкой части | O(1) | узел списка в корзине |

«Аморт.» — амортизированная оценка: отдельная операция может стоить O(n) при росте массива, но в среднем — O(1). Как это устроено — в [экспертной теории](expert.ru.md#под-капотом).

## Словари: один поиск вместо двух

Каждое обращение к словарю — вычисление хеша и поиск в корзине. Частая ошибка — делать это дважды:

```csharp
if (counts.ContainsKey(word)) counts[word]++;   // two lookups, then a third on write
else counts[word] = 1;
```

| Задача | Один поиск |
|---|---|
| прочитать, если есть | `TryGetValue(key, out var v)` |
| прочитать или значение по умолчанию | `GetValueOrDefault(key, fallback)` |
| добавить, если нет | `TryAdd(key, value)` |
| удалить и получить значение | `Remove(key, out var v)` |
| изменить значение на месте | `CollectionsMarshal.GetValueRefOrAddDefault` |

`CollectionsMarshal.GetValueRefOrAddDefault` возвращает `ref` на ячейку значения: прибавление или изменение структуры идёт прямо в словаре.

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

Ссылку нельзя держать после следующего изменения словаря: при росте массив записей заменяется, и `ref` указывает в старый.

### Компараторы

Ключ сравнивается через `IEqualityComparer<TKey>`. Для строк почти всегда нужен явный `StringComparer`:

| Компаратор | Что сравнивает |
|---|---|
| по умолчанию (`EqualityComparer<string>.Default`) | побайтово, с учётом регистра |
| `StringComparer.Ordinal` | то же, явно |
| `StringComparer.OrdinalIgnoreCase` | без учёта регистра, без культуры — идентификаторы, заголовки, расширения файлов |
| `StringComparer.InvariantCultureIgnoreCase`, `CurrentCultureIgnoreCase` | по правилам культуры — текст для людей |

Для своих типов-ключей нужны согласованные `Equals` и `GetHashCode` ([модуль 05](../05-interfaces-structs-records/advanced.ru.md)); `record` даёт их автоматически. Ключ нельзя менять, пока он лежит в словаре: хеш изменится, и элемент «потеряется» ([подвох](expert.ru.md#изменённый-ключ-теряется)).

### Поиск по `ReadOnlySpan<char>` без строки

С .NET 9 словарь и множество умеют искать по «альтернативному» ключу. Для `string` это `ReadOnlySpan<char>`: можно искать кусок строки без `Substring` и без выделения памяти.

```csharp
// Look up string keys by ReadOnlySpan<char> without allocating a substring (.NET 9+).
public static int CountKnown(Dictionary<string, int> known, string csvLine)
{
    var lookup = known.GetAlternateLookup<ReadOnlySpan<char>>();
    var total = 0;
    foreach (var range in csvLine.AsSpan().Split(','))
        if (lookup.TryGetValue(csvLine.AsSpan(range).Trim(), out var value)) total += value;
    return total;
}
```

`CountKnown(new() { ["apple"] = 2, ["pear"] = 3 }, "apple, kiwi ,pear")` возвращает `5`. Работает, только если компаратор реализует `IAlternateEqualityComparer<ReadOnlySpan<char>, string>`: это компаратор по умолчанию и встроенные `StringComparer`. Со своим компаратором `GetAlternateLookup` бросает `InvalidOperationException`, а `TryGetAlternateLookup` возвращает `false`.

## Очередь с приоритетом: алгоритмы

У `PriorityQueue` нет операции «уменьшить приоритет» (decrease key). В алгоритме Дейкстры элемент просто кладут ещё раз с новым приоритетом, а устаревшие записи пропускают при извлечении:

```csharp
// Dijkstra with PriorityQueue: no "decrease key", so stale entries are skipped.
public static Dictionary<string, int> ShortestDistances(
    Dictionary<string, (string To, int Weight)[]> graph, string start)
{
    var dist = new Dictionary<string, int> { [start] = 0 };
    var queue = new PriorityQueue<string, int>();
    queue.Enqueue(start, 0);
    while (queue.TryDequeue(out var node, out var d))
    {
        if (d > dist[node]) continue; // a stale entry: a shorter path was found later
        foreach (var (to, w) in graph.GetValueOrDefault(node, []))
        {
            var nd = d + w;
            if (nd < dist.GetValueOrDefault(to, int.MaxValue))
            {
                dist[to] = nd;
                queue.Enqueue(to, nd);
            }
        }
    }
    return dist;
}
```

Ещё два типовых приёма:

- **top-K** — куча размера K, в корне которой «слабейший» из лучших: каждый новый элемент кладут, и если куча стала больше K, извлекают корень. O(n log K) вместо сортировки за O(n log n) ([упражнение 2](exercises.ru.md)).
- **слияние K отсортированных последовательностей** — в куче по одному текущему элементу от каждого источника ([упражнение 6](exercises.ru.md)).

Порядок элементов с **равным** приоритетом не гарантирован: очередь не стабильна. Если он важен, добавьте к приоритету порядковый номер: `(priority, sequence)`.

С .NET 9 есть `Remove(element, out e, out p)`, но он ищет элемент перебором — O(n).

## Отсортированные коллекции: диапазоны

`SortedSet<T>` умеет больше, чем сортировать: `Min`, `Max`, `Reverse()` и `GetViewBetween(low, high)` — **живое** представление диапазона, которое видит последующие изменения.

```csharp
// SortedSet<T>.GetViewBetween is a live view over the tree, not a copy.
public static (string Before, string After) Range(int[] values, int low, int high, int added)
{
    var set = new SortedSet<int>(values);
    var view = set.GetViewBetween(low, high);
    var before = string.Join(",", view);
    set.Add(added); // visible through the view if it falls in [low, high]
    return (before, string.Join(",", view));
}

// The nearest value at or above x: Min of a view, O(log n).
public static int? Ceiling(SortedSet<int> set, int x) =>
    set.Count == 0 || x > set.Max ? null : set.GetViewBetween(x, set.Max).Min;
```

`Range([1, 5, 10, 15], 4, 12, 7)` возвращает `("5,10", "5,7,10")`. Добавить в представление значение вне диапазона нельзя: `ArgumentOutOfRangeException`. На этом строится поиск ближайшего соседа и проверка пересечений интервалов ([упражнение 4](exercises.ru.md)).

| | `SortedDictionary` | `SortedList` |
|---|---|---|
| Устройство | красно-чёрное дерево | два отсортированных массива |
| Вставка, удаление | O(log n) | O(n): сдвиг массивов |
| Доступ по позиции | нет | `GetKeyAtIndex`, `GetValueAtIndex`, `IndexOfKey` |
| Память | узел на элемент | два массива |
| Когда | данные часто меняются | загрузили один раз, дальше читаем |

## ObjectModel: события и ключи

`ObservableCollection<T>` сообщает о каждом изменении: добавлении, удалении, перемещении, замене, сбросе.

```csharp
// ObservableCollection raises CollectionChanged for every change (UI binding, change tracking).
public static List<string> Events()
{
    var log = new List<string>();
    var items = new ObservableCollection<string>();
    items.CollectionChanged += (_, e) => log.Add(e.Action switch
    {
        NotifyCollectionChangedAction.Add => $"add {e.NewItems![0]} at {e.NewStartingIndex}",
        NotifyCollectionChangedAction.Remove => $"remove {e.OldItems![0]}",
        NotifyCollectionChangedAction.Move => $"move {e.OldStartingIndex}->{e.NewStartingIndex}",
        _ => e.Action.ToString().ToLowerInvariant(),
    });
    items.Add("a");
    items.Add("b");
    items.Move(1, 0);
    items.Remove("a");
    items.Clear();
    return log;
}
```

Результат: `add a at 0`, `add b at 1`, `move 1->0`, `remove a`, `reset`. Два ограничения:

- `AddRange` нет: каждый `Add` — отдельное событие и перерисовка интерфейса. Для массовой загрузки создайте новую коллекцию из готового списка: `new ObservableCollection<T>(items)`.
- Менять коллекцию внутри обработчика `CollectionChanged` можно, только если подписчик один; при двух и больше — `InvalidOperationException` ([подвох](expert.ru.md#изменение-observablecollection-в-обработчике)).

`KeyedCollection<TKey, TItem>` — когда у элемента есть естественный ключ и нужны и порядок, и поиск по ключу:

```csharp
// KeyedCollection: a list with an index by a key taken from the item itself.
public sealed record Product(string Sku, string Name);

public sealed class Catalog : KeyedCollection<string, Product>
{
    protected override string GetKeyForItem(Product item) => item.Sku;
}
```

Индексатор по `string` ищет по ключу, по `int` — по позиции. Если ключ элемента изменился, вызовите защищённый `ChangeItemKey`, иначе словарь внутри разойдётся с данными.

## Неизменяемые коллекции: как работать быстро

Каждое изменение неизменяемой коллекции выделяет память. При большом числе изменений подряд используйте **builder** — изменяемую версию, которая в конце «запечатывается»:

```csharp
// Many changes: a builder mutates in place, ToImmutable seals the result.
public static ImmutableDictionary<string, int> Index(IEnumerable<string> words)
{
    var builder = ImmutableDictionary.CreateBuilder<string, int>();
    foreach (var w in words) builder[w] = builder.GetValueOrDefault(w) + 1;
    return builder.ToImmutable();
}

// MoveToImmutable hands the builder's array over without copying; Count must equal Capacity.
public static ImmutableArray<int> Squares(int n)
{
    var builder = ImmutableArray.CreateBuilder<int>(n);
    for (var i = 1; i <= n; i++) builder.Add(i * i);
    return builder.MoveToImmutable();
}
```

`MoveToImmutable` отдаёт массив builder'а без копирования, но только когда `Count == Capacity`; иначе — `InvalidOperationException`. Если размер заранее неизвестен, используйте `ToImmutable()` (копирует).

Главное применение — общие данные, которые читают без блокировок: поток-писатель строит новую версию и атомарно подменяет ссылку.

```csharp
// A shared configuration that readers use without locks: swap the whole reference.
public sealed class FeatureFlags
{
    private ImmutableHashSet<string> _enabled = [];

    public bool IsOn(string flag) => _enabled.Contains(flag); // reads see one consistent version

    public void Enable(string flag) =>
        ImmutableInterlocked.Update(ref _enabled, (set, f) => set.Add(f), flag); // CAS retry loop
}
```

`ImmutableInterlocked.Update` повторяет преобразование, если ссылку успел подменить другой поток (цикл compare-and-swap). Преобразование поэтому должно быть чистой функцией.

**`ImmutableArray<T>` или `ImmutableList<T>`?** `ImmutableArray` — массив: индекс за O(1), минимум памяти, но каждое `Add` копирует всё. `ImmutableList` — дерево: индекс за O(log n), зато `Add` и `SetItem` — O(log n). Читаете чаще, чем меняете, — `ImmutableArray`; много точечных изменений большой коллекции — `ImmutableList`.

## Замороженные коллекции: когда окупаются

`ToFrozenDictionary` и `ToFrozenSet` анализируют ключи и выбирают реализацию: для коротких строк — корзины по длине, для строк с общим префиксом — хеш от подстроки, для плотных целых чисел — массив по индексу ([экспертная теория](expert.ru.md#замороженные-коллекции)). Это стоит времени при создании, поэтому:

- ✅ справочники, маршруты, разрешённые значения, MIME-типы — всё, что собирается при старте и живёт до конца процесса;
- ❌ данные, которые пересоздаются на каждый запрос: дешевле обычный `Dictionary`.

Компаратор передаётся при создании (`ToFrozenDictionary(StringComparer.OrdinalIgnoreCase)`), поменять его потом нельзя. Порядок перечисления не гарантирован.

## Потокобезопасные коллекции: атомарно, но не всё

`ConcurrentDictionary.GetOrAdd(key, factory)` атомарно **добавляет** значение, но фабрика вызывается вне блокировки. Если несколько потоков одновременно не нашли ключ, каждый вызовет фабрику, а в словаре останется результат одного из них:

```csharp
// GetOrAdd is atomic for the dictionary, not for the factory: under a race the factory runs several times.
public static int FactoryCalls(int threads)
{
    var cache = new ConcurrentDictionary<int, int>();
    var calls = 0;
    RunTogether(threads, () =>
        cache.GetOrAdd(1, k => { Interlocked.Increment(ref calls); Thread.Sleep(50); return k; }));
    return calls;
}

// Lazy<T> inside the value: many Lazy objects may be created, but only the stored one runs.
public static int FactoryCallsWithLazy(int threads)
{
    var cache = new ConcurrentDictionary<int, Lazy<int>>();
    var calls = 0;
    RunTogether(threads, () =>
        _ = cache.GetOrAdd(1, k => new Lazy<int>(() => { Interlocked.Increment(ref calls); Thread.Sleep(50); return k; })).Value);
    return calls;
}

// Dedicated threads released by one barrier: they hit GetOrAdd at the same moment.
private static void RunTogether(int count, Action action)
{
    using var start = new Barrier(count);
    var threads = Enumerable.Range(0, count)
        .Select(_ => new Thread(() => { start.SignalAndWait(); action(); }))
        .ToList();
    threads.ForEach(t => t.Start());
    threads.ForEach(t => t.Join());
}
```

В опыте с 8 потоками `FactoryCalls(8)` вернул `8`, а `FactoryCallsWithLazy(8)` — `1`. Объектов `Lazy` тоже создаётся несколько, но вычисление запускает только тот, что попал в словарь. Если фабрика дорогая или с побочными эффектами — храните `Lazy<T>`.

`AddOrUpdate` по той же причине может вызвать делегат обновления повторно:

```csharp
// AddOrUpdate retries the update delegate on contention, so it must have no side effects.
public static long CountParallel(IEnumerable<string> words)
{
    var counts = new ConcurrentDictionary<string, long>();
    Parallel.ForEach(words, w => counts.AddOrUpdate(w, 1, (_, old) => old + 1));
    return counts.Values.Sum();
}
```

Другие правила:

- `Count`, `IsEmpty`, `Keys`, `Values`, `ToArray()` берут **все** блокировки — не вызывайте их в горячем цикле.
- Перечисление (`foreach`) не берёт блокировок и не бросает исключение при изменениях, но и не даёт снимка: вы можете увидеть часть изменений.
- `ConcurrentBag<T>` не FIFO: у каждого потока свой локальный список, и поток сначала забирает своё. Хорош, когда одни и те же потоки и кладут, и берут (пул объектов); для очереди задач берите `ConcurrentQueue<T>` или `Channel<T>`.

`BlockingCollection<T>` — производитель–потребитель с ограниченным буфером:

```csharp
// BlockingCollection: a bounded producer/consumer buffer over ConcurrentQueue (FIFO by default).
public static List<int> Pipeline(int items, int capacity)
{
    using var buffer = new BlockingCollection<int>(boundedCapacity: capacity);
    var consumed = new List<int>();
    var consumer = Task.Run(() =>
    {
        foreach (var item in buffer.GetConsumingEnumerable()) consumed.Add(item);
    });
    for (var i = 0; i < items; i++) buffer.Add(i); // blocks while the buffer is full
    buffer.CompleteAdding();                         // ends GetConsumingEnumerable
    consumer.Wait();
    return consumed;
}
```

В асинхронном коде вместо `BlockingCollection` используйте `System.Threading.Channels`: каналы не блокируют потоки ([модуль 18](../18-concurrency/advanced.ru.md)).

## Прямой доступ к памяти: `CollectionsMarshal`

`CollectionsMarshal` открывает внутренности коллекций ради скорости:

| Метод | Что даёт |
|---|---|
| `AsSpan(List<T>)` | `Span<T>` над внутренним массивом списка |
| `SetCount(List<T>, n)` | меняет `Count` без заполнения (элементы — мусор или `default`) |
| `GetValueRefOrNullRef(dict, key)` | `ref` на значение или null-ref |
| `GetValueRefOrAddDefault(dict, key, out exists)` | `ref` на значение, добавляя `default` при отсутствии |

```csharp
// CollectionsMarshal.AsSpan gives direct access to the list's array (no copy).
// The span becomes stale after the list grows: never Add while holding it.
public static int SumViaSpan(List<int> list)
{
    var sum = 0;
    foreach (var x in CollectionsMarshal.AsSpan(list)) sum += x;
    return sum;
}
```

Правило одно: пока держите span или `ref`, коллекцию не меняют. После роста массив заменяется, и span читает старую копию.

## Что возвращать из API

| Возвращаемый тип | Что обещает вызывающему |
|---|---|
| `IEnumerable<T>` | только перебор, возможно ленивый и одноразовый |
| `IReadOnlyCollection<T>` | перебор и `Count` |
| `IReadOnlyList<T>` | индекс и `Count` |
| `IReadOnlyDictionary<TKey, TValue>`, `IReadOnlySet<T>` | поиск без права изменения |
| `ImmutableArray<T>`, `FrozenDictionary` | данные не изменятся никогда — можно кешировать и делить между потоками |
| `List<T>`, `T[]` | вызывающий получает свою копию и может её менять |

`IReadOnlyList<T>` — это только интерфейс: если за ним `List<T>`, вызывающий может привести тип обратно и изменить ваши данные ([модуль 06](../06-collections-and-generics/expert.ru.md)). Для настоящей защиты отдавайте `AsReadOnly()` или неизменяемую копию.

## Лучшие практики

- Начинайте с `List<T>`, `Dictionary`, `HashSet`; специализированную коллекцию берите под конкретную операцию, которая иначе медленная.
- Передавайте ожидаемый размер в конструктор: `new Dictionary<K, V>(count)`, `new HashSet<T>(count)`, `EnsureCapacity`.
- Для строковых ключей всегда указывайте `StringComparer`.
- Один поиск вместо двух: `TryGetValue`, `TryAdd`, `GetValueRefOrAddDefault`.
- Данные «собрать при старте и только читать» — `Frozen*`; «поделиться снимком» — `Immutable*`.
- Многопоточная запись — `Concurrent*` или `Channel<T>`; фабрики `GetOrAdd` — без побочных эффектов или через `Lazy<T>`.

## Частые ошибки

- ❌ `ContainsKey` + индексатор → ✅ `TryGetValue`.
- ❌ `PriorityQueue` в расчёте на стабильный порядок равных приоритетов → ✅ `(priority, sequence)`.
- ❌ `SortedList` для часто меняющихся данных → ✅ `SortedDictionary`.
- ❌ `ObservableCollection.Add` в цикле на тысячу элементов → ✅ новая коллекция из готового списка.
- ❌ Дорогая фабрика в `ConcurrentDictionary.GetOrAdd` → ✅ `Lazy<T>`.
- ❌ `ConcurrentDictionary.Count` в горячем пути → ✅ свой счётчик через `Interlocked`.
- ❌ `ToFrozenDictionary` на каждый запрос → ✅ обычный `Dictionary`.
- ❌ Изменение `List<T>`, пока держите `CollectionsMarshal.AsSpan` → ✅ сначала закончить работу со span.

## Сравнение с другими треками

| .NET | Python | JavaScript | Go | Rust |
|---|---|---|---|---|
| `List<T>` | `list` | `Array` | slice | `Vec<T>` |
| `Dictionary<K, V>` | `dict` (хранит порядок вставки) | `Map` (хранит порядок) | `map` (порядок случаен) | `HashMap` |
| `OrderedDictionary<K, V>` | `dict` | `Map` | — | — (крейт `indexmap`) |
| `SortedDictionary<K, V>` | — | — | — | `BTreeMap` |
| `HashSet<T>` | `set` | `Set` | `map[T]struct{}` | `HashSet` |
| `Queue<T>` | `collections.deque` | — | — | `VecDeque` |
| `PriorityQueue<E, P>` | `heapq` | — | `container/heap` | `BinaryHeap` (max-heap) |
| `ImmutableList<T>` | `tuple` (копия) | — | — | — |

Подробнее: [Python: типы и структуры данных](../../../python/modules/02-types-and-data-structures/overview.ru.md), [JavaScript: массивы и коллекции](../../../javascript/modules/07-arrays-and-collections/overview.ru.md), [Go: слайсы, мапы, строки](../../../golang/modules/02-slices-maps-strings/overview.ru.md), [Rust: коллекции и строки](../../../rust/modules/04-collections-and-strings/overview.ru.md).

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md) — устройство каждой коллекции, подвохи, вопросы с собеседований
- Ёмкость, изменение при обходе, вариантность: [06 · Коллекции и обобщения](../06-collections-and-generics/advanced.ru.md)
- `Span<T>` и работа без аллокаций: [12a · Span и Memory](../12a-span-and-memory/overview.ru.md)
- Каналы и потокобезопасные коллекции: [18 · Многопоточность](../18-concurrency/advanced.ru.md)
- Измерение и аллокации: [19 · Производительность](../19-performance/overview.ru.md)

## Источники

- [`CollectionsMarshal` class](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.collectionsmarshal)
- [`Dictionary<TKey,TValue>.GetAlternateLookup`](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2.getalternatelookup)
- [`PriorityQueue<TElement,TPriority>` class](https://learn.microsoft.com/dotnet/api/system.collections.generic.priorityqueue-2)
- [`SortedSet<T>.GetViewBetween`](https://learn.microsoft.com/dotnet/api/system.collections.generic.sortedset-1.getviewbetween)
- [`OrderedDictionary<TKey,TValue>` class](https://learn.microsoft.com/dotnet/api/system.collections.generic.ordereddictionary-2)
- [`ConcurrentDictionary<TKey,TValue>` class](https://learn.microsoft.com/dotnet/api/system.collections.concurrent.concurrentdictionary-2)
- [When to use a thread-safe collection](https://learn.microsoft.com/dotnet/standard/collections/thread-safe/when-to-use-a-thread-safe-collection)
- [`ImmutableInterlocked` class](https://learn.microsoft.com/dotnet/api/system.collections.immutable.immutableinterlocked)
