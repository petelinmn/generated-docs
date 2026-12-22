---
title: "Справочник коллекций .NET: экспертная теория"
lang: ru
track: csharp
kind: module
doc: expert
slug: 06a-collections-catalog
part: 1
tags: [collections, hash-table, red-black-tree, binary-heap, ring-buffer, immutable-collections, frozen-collections, concurrent-collections, collections-marshal]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Справочник коллекций .NET: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [продвинутую теорию](advanced.ru.md). Здесь — как устроена каждая коллекция внутри, полный справочник интерфейсов и возможностей, подвохи с реальным выводом и вопросы с собеседований.

> Закрытые поля (`_buckets`, `_head` и т. п.) — детали реализации .NET 11. Они прочитаны отражением в [Ex10_Internals.cs](code/Examples/Ex10_Internals.cs) и проверены тестами `InternalsTests`; в другой версии runtime они могут отличаться. Опираться на них в рабочем коде нельзя.

## Под капотом

### Массив и `List<T>`

`List<T>` — массив `_items`, счётчик `_size` и номер версии `_version`. При переполнении создаётся массив вдвое больше, элементы копируются: ёмкость растёт 0 → 4 → 8 → 16 → 32 → 64 ([модуль 06](../06-collections-and-generics/advanced.ru.md)). Поэтому `Add` — амортизированно O(1): копирований всего O(n) на n добавлений. `Insert(0, x)` и `RemoveAt(0)` сдвигают весь хвост через `Array.Copy` — O(n).

`_version` увеличивается при каждом изменении. Перечислитель запоминает версию при создании и сверяет её на каждом `MoveNext`: так появляется исключение «Collection was modified».

Перечислитель `List<T>.Enumerator` — структура. `foreach` по переменной типа `List<T>` не выделяет памяти; через `IEnumerable<T>` перечислитель упаковывается в кучу ([подвох](#перечисление-через-интерфейс-выделяет-память)).

### `Dictionary<TKey, TValue>` и `HashSet<T>`

Хеш-таблица с цепочками на массивах — без отдельного объекта на элемент:

```mermaid
flowchart LR
    subgraph buckets["_buckets: int[]"]
        b0["0: 0"]
        b1["1: 3"]
        b2["2: 2"]
    end
    subgraph entries["_entries: Entry[]"]
        e0["0: hash, next=-1, key a, value"]
        e1["1: hash, next=-1, key b, value"]
        e2["2: hash, next=0, key c, value"]
    end
    b1 --> e2
    e2 --> e0
    b2 --> e1
```

- `_buckets[i]` хранит **номер записи плюс 1** (0 — корзина пуста) первой записи цепочки.
- `_entries` — плотный массив записей `Entry { uint hashCode; int next; TKey key; TValue value; }`; `next` — номер следующей записи той же корзины.
- Номер корзины — `hashCode % _buckets.Length`. Деление ускорено: в 64-битном процессе хранится `_fastModMultiplier`, и остаток считается умножением.
- Размер таблицы — простое число: 3, 7, 17, 37, 89, 197, 431, … (тест `Prime_bucket_sizes`). При росте берётся простое не меньше удвоенного размера, все записи перераспределяются по новым корзинам.
- Удалённая запись попадает в список свободных (`_freeList`, `_freeCount`); следующее добавление займёт её. Поэтому порядок перечисления — это порядок в `_entries`, а не порядок вставки: `{a, b, c}`, удалить `a`, добавить `d` → `d,b,c` (тест `Free_slot_is_reused`).
- `Remove` и `Clear` не меняют `_version` (с .NET Core 3.0): удалять во время `foreach` можно, добавлять нельзя ([подвох](#удаление-в-foreach-по-словарю-разрешено)).

`HashSet<T>` устроен так же, только в записи нет значения.

**Защита от атак на хеш.** `string.GetHashCode()` рандомизирован: значение меняется от запуска к запуску (в двух наших запусках хеш `"abc"` был `1552369725` и `-20873691`). Но для словаря со строковыми ключами и стандартным компаратором .NET подставляет внутренний `NonRandomizedStringEqualityComparer` (тест `Misc`): он быстрее, потому что хеш не рандомизирован. Публичное свойство `Comparer` при этом возвращает обычный компаратор.

При длинной цепочке коллизий словарь переключается на рандомизированный компаратор и перестраивает таблицу с новыми хешами. Проверено: через рефлексию подобраны ключи, чьи нерандомизированные хеши попадают в один бакет; при 101 таком ключе внутренний компаратор ещё был `NonRandomizedStringEqualityComparer+OrdinalComparer`, а после 102-го ключа (больше 100 шагов по цепочке) стал `RandomizedStringEqualityComparer+OrdinalComparer`. Публичный `Comparer` не изменился.

### `OrderedDictionary<TKey, TValue>`

Появился в .NET 9. Устройство как у `Dictionary` (`_buckets`, `_entries`, `_fastModMultiplier`), но записи всегда лежат **плотно и по порядку**: удаление сдвигает хвост `_entries` и исправляет номера в цепочках. Отсюда O(1) доступ по позиции (`GetAt`, `SetAt`) и O(n) удаление и вставка в середину.

### `Queue<T>` и `Stack<T>`

`Stack<T>` — массив `_array` и `_size`, вершина — последний элемент. `Queue<T>` — **кольцевой буфер**: `_array`, `_head`, `_tail`, `_size`. Индексы движутся вперёд и переходят через конец массива в начало:

```csharp
// Queue<T> is a ring buffer: _head and _tail move forward and wrap around the array.
public static (int Head, int Tail, int Capacity) QueueRing()
{
    var queue = new Queue<int>(4);
    foreach (var i in new[] { 1, 2, 3, 4 }) queue.Enqueue(i);
    queue.Dequeue();
    queue.Dequeue();
    queue.Enqueue(5); // goes to slot 0: no shifting, no growth
    return ((int)Field(queue, "_head")!, (int)Field(queue, "_tail")!, ((int[])Field(queue, "_array")!).Length);
}
```

После четырёх `Enqueue`, двух `Dequeue` и ещё одного `Enqueue` в очереди ёмкостью 4: `_head = 2`, `_tail = 1`, массив по-прежнему из 4 элементов — ничего не сдвигалось. Рост (вдвое) копирует элементы в новый массив по порядку, начиная с `_head`.

### `LinkedList<T>`

Двусвязный **кольцевой** список: в `LinkedList<T>` хранится только `head`, а `head.prev` — последний узел (тест `Misc`). У узла `LinkedListNode<T>` поля `list`, `next`, `prev`, `item`. Свойства `Next` и `Previous` возвращают `null` на краях, хотя внутри список замкнут. Поле `list` запрещает вставить узел в чужой список.

Цена — отдельный объект на элемент (заголовок объекта, 3 ссылки и сам элемент: около 48 байт на 64-битной платформе для `int`) и промахи кэша при обходе. Поэтому даже для вставок в середину `List<T>` часто быстрее, пока n не очень велико.

### `PriorityQueue<TElement, TPriority>`

**4-арная** мин-куча в массиве `_nodes` из пар `(TElement, TPriority)`: у узла `i` дети `4i+1 … 4i+4`, родитель — `(i−1)/4`. Широкая куча мельче (log₄ n уровней), поэтому `Dequeue` делает меньше обменов, а сравнения детей идут по соседним ячейкам памяти.

```csharp
// PriorityQueue keeps a 4-ary heap in an array. With a binary heap the order below would be a,b,d,e,c,f.
public static string HeapArray()
{
    var queue = new PriorityQueue<string, int>();
    foreach (var (e, p) in new[] { ("e", 5), ("a", 1), ("d", 4), ("b", 2), ("c", 3), ("f", 6) })
        queue.Enqueue(e, p);
    return string.Join(",", queue.UnorderedItems.Select(x => x.Element));
}
```

`UnorderedItems` показывает массив как есть: `a,e,d,b,c,f`. В двоичной куче было бы `a,b,d,e,c,f`: там `b` всплыл бы над `e`, а в 4-арной у `b` (индекс 3) родитель — корень.

Конструктор из последовательности (и `EnqueueRange` в пустую очередь) строит кучу за O(n) (heapify), а не за O(n log n).

### Деревья: `SortedSet<T>`, `SortedDictionary<TKey, TValue>`

`SortedSet<T>` — **красно-чёрное дерево**: узел `Node { Item, Left, Right, Color }`. Высота не больше 2·log₂(n+1), поэтому поиск, вставка и удаление — O(log n). `SortedDictionary` хранит в поле `_set` внутренний `TreeSet<KeyValuePair<TKey, TValue>>` (наследник `SortedSet`), который сравнивает пары только по ключу.

`GetViewBetween` возвращает объект-представление над тем же деревом с границами — за O(log n). `Min`, `Max`, `Contains` у представления — тоже O(log n), а `Count` считается обходом диапазона: 100 вызовов `Count` по представлению из миллиона элементов заняли 861 мс.

### `SortedList<TKey, TValue>`

Два параллельных массива `keys[]` и `values[]`, отсортированных по ключу. Поиск — двоичный (`Array.BinarySearch`), вставка — сдвиг хвоста обоих массивов. Памяти меньше, чем у дерева, и обход быстрее, но вставка в случайное место — O(n).

### Неизменяемые коллекции

Неизменяемые коллекции **разделяют структуру** (structural sharing): новая версия переиспользует почти всё дерево старой и создаёт заново только путь от корня до изменённого узла — O(log n) новых узлов.

| Тип | Внутри |
|---|---|
| `ImmutableArray<T>` | структура размером в одну ссылку — обёртка над `T[]`; любое изменение копирует массив |
| `ImmutableList<T>` | AVL-дерево: узел `_key`, `_left`, `_right`, `_height` (byte), `_count`, `_frozen`; индекс — спуск по `_count` |
| `ImmutableDictionary`, `ImmutableHashSet` | AVL-дерево `SortedInt32KeyNode` по хеш-коду; коллизии — маленький список в узле |
| `ImmutableSortedSet`, `ImmutableSortedDictionary` | AVL-дерево по компаратору |
| `ImmutableStack<T>` | односвязный список `_head`, `_tail`: `Push` — новый узел за O(1) |
| `ImmutableQueue<T>` | два стека `_forwards` и `_backwards`: `Enqueue` кладёт в `_backwards`; когда `_forwards` опустел, `Dequeue` переворачивает `_backwards` в новый `_forwards` (амортизированно O(1)) |

Флаг `_frozen` нужен builder'у: узлы, созданные builder'ом, он может менять на месте, пока не вызван `ToImmutable()`, после чего узлы «замораживаются». Поэтому builder быстрее цепочки вызовов `Add`.

`ImmutableArray<T>` — структура, и `default(ImmutableArray<T>)` содержит `null` вместо массива ([подвох](#defaultimmutablearrayt)).

### Замороженные коллекции

`ToFrozenDictionary` и `ToFrozenSet` анализируют все ключи и выбирают реализацию. Конкретные типы, полученные в .NET 11 ([Ex07_Frozen.cs](code/Examples/Ex07_Frozen.cs), `Strategy`):

| Ключи | Реализация | Идея |
|---|---|---|
| `"a"`, `"bb"`, `"ccc"` | `LengthBucketsFrozenDictionary` | корзина по длине строки, внутри — перебор |
| `"key0"` … `"key99"` | `OrdinalStringFrozenDictionary_RightJustifiedSubstring` | хеш считается только по различающемуся окончанию строки |
| `"k000xyz"`, `"k001xyz"`, … | `OrdinalStringFrozenDictionary_LeftJustifiedSubstring` | хеш по подстроке с начала |
| `0 … 999` | `DenseIntegralFrozenDictionary+WithFullValues` | ключ — сразу индекс массива |
| `1, 2, 3` или `0, 7, 14, …` | `DenseIntegralFrozenDictionary+WithOptionalValues` | массив по индексу с пропусками |
| `i * 1000003` | `Int32FrozenDictionary` | хеш-таблица без вызова компаратора |
| 2 `Guid` | `SmallValueTypeComparableFrozenDictionary` | маленький отсортированный массив |
| 100 `Guid` | `ValueTypeDefaultComparerFrozenDictionary` | хеш-таблица с `EqualityComparer<T>.Default` |

Хеш-таблица замороженной коллекции подбирает размер так, чтобы коллизий было мало, и хранит записи плотно, без списков свободных мест и версий. Отсюда быстрое чтение и медленное создание.

### `ConcurrentDictionary<TKey, TValue>`

Таблица корзин, в каждой — односвязный список неизменяемых узлов `Node { key, value, hashcode, next }`. Всё лежит в объекте `_tables`: `_buckets` (37 при создании), `_locks` — по умолчанию по одной блокировке на процессор (`Environment.ProcessorCount`, тест `Concurrent_dictionary_locks_per_cpu`) — и `_countPerLock`.

- **Чтение** не берёт блокировок: читает `volatile`-ссылки на узлы.
- **Запись** берёт одну блокировку — ту, что отвечает за корзину (`bucket % locks.Length`).
- **Рост** берёт все блокировки и строит новые `_tables`.
- `Count` и `IsEmpty` суммируют `_countPerLock` под всеми блокировками.

Если значение нельзя записать атомарно (большая структура), замена значения существующего ключа создаёт новый узел — так чтение без блокировок никогда не видит «половину» записи. Ссылки и небольшие примитивы записываются в старый узел.

### Другие потокобезопасные коллекции

| Тип | Внутри |
|---|---|
| `ConcurrentQueue<T>` | связанный список сегментов-кольцевых буферов; первый сегмент — 32 ячейки, следующие вдвое больше (после 100 элементов хвостовой сегмент — 128 ячеек); без блокировок, на `Interlocked` |
| `ConcurrentStack<T>` | односвязный список без блокировок (CAS на голове); узел на каждый `Push` |
| `ConcurrentBag<T>` | `ThreadLocal` с очередью work-stealing на каждый поток; поток берёт своё с конца (LIFO), чужое крадёт с начала |
| `BlockingCollection<T>` | обёртка над `IProducerConsumerCollection<T>` (по умолчанию `ConcurrentQueue<T>`) и двумя семафорами — на занятые и свободные места |

### Необобщённые коллекции

`ArrayList` — `object[] _items`, как `List<object>`. `Hashtable` — открытая адресация с двойным хешированием: массив `Bucket[]` (3 корзины при создании), коэффициент заполнения 0,72. Значимые типы упаковываются. `BitArray` в .NET 11 хранит биты в `byte[]` с округлением до 4 байт: 100 бит — 16 байт (тест `Misc`).

## Справочник

### Интерфейсы

| Интерфейс | Что добавляет | Реализуют |
|---|---|---|
| `IEnumerable<T>` | `GetEnumerator()` | все |
| `IReadOnlyCollection<T>` | `Count` | все обобщённые |
| `ICollection<T>` | `Add`, `Remove`, `Clear`, `Contains`, `CopyTo`, `IsReadOnly` | изменяемые, кроме `Queue`, `Stack`, `PriorityQueue` |
| `IReadOnlyList<T>` | индексатор для чтения | `T[]`, `List`, `ImmutableArray`, `ImmutableList`, `ReadOnlyCollection`, `Collection` |
| `IList<T>` | индексатор, `Insert`, `RemoveAt`, `IndexOf` | `T[]` (с `NotSupportedException` на изменение размера), `List`, `Collection` |
| `IReadOnlyDictionary<TKey, TValue>` | `TryGetValue`, `ContainsKey`, `Keys`, `Values` | все словари |
| `IDictionary<TKey, TValue>` | `Add`, `Remove`, индексатор для записи | изменяемые словари |
| `IReadOnlySet<T>` (.NET 5) | `Contains`, `IsSubsetOf` и т. п. | `HashSet`, `SortedSet`, `ImmutableHashSet`, `FrozenSet`, `ReadOnlySet` |
| `ISet<T>` | `Add` → `bool`, `UnionWith`, `IntersectWith`, `ExceptWith`, `SymmetricExceptWith` | `HashSet`, `SortedSet` |
| `IProducerConsumerCollection<T>` | `TryAdd`, `TryTake` | `ConcurrentQueue`, `ConcurrentStack`, `ConcurrentBag` |
| `IImmutableList<T>` и др. | методы, возвращающие новую версию | неизменяемые коллекции |

### Все коллекции

| Коллекция | Пространство имён | Появилась | Порядок перечисления | `null` как ключ или элемент |
|---|---|---|---|---|
| `List<T>` | `System.Collections.Generic` | .NET Framework 2.0 | по индексу | да |
| `LinkedList<T>` | то же | 2.0 | от `First` к `Last` | да |
| `Queue<T>`, `Stack<T>` | то же | 2.0 | FIFO / LIFO | да |
| `PriorityQueue<E, P>` | то же | .NET 6 | не определён (`UnorderedItems`) | элемент — да |
| `Dictionary<K, V>` | то же | 2.0 | не гарантирован | ключ — нет |
| `HashSet<T>` | то же | 3.5 | не гарантирован | да |
| `OrderedDictionary<K, V>` | то же | .NET 9 | порядок вставки | ключ — нет |
| `SortedDictionary<K, V>`, `SortedList<K, V>` | то же | 2.0 | по ключу | ключ — нет |
| `SortedSet<T>` | то же | 4.0 | по компаратору | да, если компаратор умеет |
| `Collection<T>`, `ReadOnlyCollection<T>`, `KeyedCollection<K, T>` | `System.Collections.ObjectModel` | 2.0 | по индексу | да |
| `ObservableCollection<T>` | то же | 3.0 / .NET Core 1.0 | по индексу | да |
| `ReadOnlyDictionary<K, V>` | то же | 4.5 | как у обёрнутого | — |
| `ReadOnlySet<T>` | то же | .NET 9 | как у обёрнутого | — |
| `ImmutableArray<T>`, `ImmutableList<T>`, `ImmutableStack<T>`, `ImmutableQueue<T>` | `System.Collections.Immutable` | 4.5 (NuGet), в составе .NET Core | по порядку | да |
| `ImmutableDictionary<K, V>`, `ImmutableHashSet<T>` | то же | то же | не гарантирован | ключ — нет |
| `ImmutableSortedDictionary<K, V>`, `ImmutableSortedSet<T>` | то же | то же | по компаратору | ключ — нет |
| `FrozenDictionary<K, V>`, `FrozenSet<T>` | `System.Collections.Frozen` | .NET 8 | не гарантирован | ключ — нет |
| `ConcurrentDictionary<K, V>` | `System.Collections.Concurrent` | 4.0 | не гарантирован, без снимка | ключ — нет |
| `ConcurrentQueue<T>`, `ConcurrentStack<T>` | то же | 4.0 | FIFO / LIFO, снимок | да |
| `ConcurrentBag<T>` | то же | 4.0 | не гарантирован, снимок | да |
| `BlockingCollection<T>` | то же | 4.0 | как у обёрнутой | да |
| `ArrayList`, `Hashtable`, `Queue`, `Stack`, `SortedList` | `System.Collections` | 1.0 | как у обобщённых | `Hashtable`: ключ — нет |
| `BitArray` | то же | 1.0 | по индексу | — |
| `NameValueCollection`, `StringCollection`, `StringDictionary`, `HybridDictionary`, `ListDictionary`, `OrderedDictionary`, `BitVector32` | `System.Collections.Specialized` | 1.0 | разный | разный |

### Конструкторы и настройки

| Параметр | Где есть | Значение по умолчанию |
|---|---|---|
| `capacity` | `List`, `Dictionary`, `HashSet`, `Queue`, `Stack`, `PriorityQueue`, `SortedList`, `OrderedDictionary` | 0 — массив выделяется при первом добавлении |
| `IEqualityComparer<T>` | хеш-коллекции, `ConcurrentDictionary`, `ImmutableDictionary`, `ToFrozen*` | `EqualityComparer<T>.Default` |
| `IComparer<T>` | `Sorted*`, `PriorityQueue`, `ImmutableSorted*` | `Comparer<T>.Default` |
| `concurrencyLevel` | `ConcurrentDictionary` | `Environment.ProcessorCount` |
| `boundedCapacity` | `BlockingCollection` | без ограничения |
| `EnsureCapacity(n)` | `List`, `Dictionary`, `HashSet`, `Queue`, `Stack`, `PriorityQueue` | — |
| `TrimExcess()` | те же, плюс `SortedList` | `List`, `Queue`, `Stack`, `PriorityQueue`, `SortedList` уменьшают массив, если он заполнен меньше чем на 90 %; `Dictionary`, `HashSet` перестраивают таблицу под `Count` |

### Выражения коллекций

| Целевой тип | `[1, 2, 3]` создаёт |
|---|---|
| `T[]`, `List<T>`, `Span<T>`, `ReadOnlySpan<T>` | соответствующий тип |
| `IEnumerable<T>`, `IReadOnlyCollection<T>`, `IReadOnlyList<T>` | скрытый тип только для чтения (`<>z__ReadOnlyArray`) |
| `ICollection<T>`, `IList<T>` | `List<T>` |
| `HashSet<T>`, `SortedSet<T>` | через `Add` (у типа есть `Add` и `IEnumerable`) |
| `ImmutableArray<T>`, `ImmutableList<T>`, `ImmutableHashSet<T>`, `FrozenSet<T>` | через `[CollectionBuilder]` |
| `ISet<T>` | ошибка CS9174: интерфейс не поддерживается |
| `Queue<T>`, `Stack<T>`, `LinkedList<T>` | ошибка: у типа нет `Add` |

Словарные выражения `["a": 1]` в C# 15 не поддерживаются (синтаксическая ошибка). Словарь инициализируют через `new() { ["a"] = 1 }`.

## Подвохи

### Изменённый ключ теряется

```csharp
var points = new HashSet<Point>();
var p = new Point { X = 1 };
points.Add(p);
p.X = 2;                                 // the hash code changes, the bucket does not
Console.WriteLine(points.Contains(p));   // False
Console.WriteLine(points.Count);         // 1

class Point { public int X; public override bool Equals(object? o) => o is Point p && p.X == X; public override int GetHashCode() => X; }
```

Вывод: `False`, `1`. Элемент лежит в корзине, вычисленной по старому хешу; поиск идёт в корзину нового хеша. Удалить его через `Remove(p)` тоже нельзя. Ключи хеш-коллекций должны быть неизменяемыми — `record` с `init`-свойствами, `string`, числа.

### Удаление в `foreach` по словарю разрешено

```csharp
var dict = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2, ["c"] = 3 };
foreach (var k in dict.Keys)
    if (k != "b") dict.Remove(k);        // allowed since .NET Core 3.0
Console.WriteLine(string.Join(",", dict.Keys));
foreach (var k in dict.Keys) dict["x"] = 0;
```

Вывод: `b`, затем `InvalidOperationException: Collection was modified; enumeration operation may not execute.` `Remove` не меняет версию словаря, а запись нового ключа — меняет. У `List<T>`, `HashSet<T>` и других коллекций удаление в `foreach` по-прежнему бросает исключение.

### `default(ImmutableArray<T>)`

```csharp
ImmutableArray<int> numbers = default;
Console.WriteLine(numbers.IsDefault);   // True
Console.WriteLine(numbers.Length);      // NullReferenceException
```

Структура не может быть `null`, но поле с массивом внутри — может. Поле класса типа `ImmutableArray<T>` без инициализации — именно такое значение. Проверяйте `IsDefault` или `IsDefaultOrEmpty`, а инициализируйте `[]` или `ImmutableArray<T>.Empty`.

### Результат неизменяемой коллекции выброшен

```csharp
var list = ImmutableList<int>.Empty;
list.Add(1);                             // the result is thrown away
Console.WriteLine(list.Count);           // 0
```

`Add` возвращает новую коллекцию. Анализатор не всегда предупреждает: пишите `list = list.Add(1)`.

### Копия стека переворачивает порядок

```csharp
var source = new Stack<int>([1, 2, 3]);
var copy = new Stack<int>(source);
Console.WriteLine($"{source.Peek()} {copy.Peek()}");   // 3 1
```

Конструктор кладёт элементы в порядке перечисления, а стек перечисляется от вершины (3, 2, 1). Копия с тем же порядком: `new Stack<int>(source.Reverse())`.

### Изменение `ObservableCollection` в обработчике

```csharp
var items = new ObservableCollection<int> { 1 };
items.CollectionChanged += (_, _) => { if (items.Count < 3) items.Add(items.Count + 1); };
items.Add(2);
Console.WriteLine(items.Count);          // 3: one subscriber may change the collection

items.CollectionChanged += (_, _) => { };
items.RemoveAt(0);                       // count 2 < 3: the first handler tries to Add
```

Вывод: `3`, затем `InvalidOperationException: Cannot change ObservableCollection during a CollectionChanged event.` С одним подписчиком реентерабельное изменение разрешено, с двумя — нет: второй подписчик получил бы событие о состоянии, которого уже нет.

### Индексатор `OrderedDictionary<int, TValue>` — по ключу

```csharp
var od = new OrderedDictionary<int, string> { [10] = "ten", [0] = "zero" };
Console.WriteLine(od[0]);                // zero — by key, not by position
Console.WriteLine(od.GetAt(0));          // [10, ten]
Console.WriteLine(od.IndexOf(0));        // 1
```

Индексатор всегда принимает ключ. По позиции — только `GetAt`, `SetAt`, `RemoveAt`.

### Узел принадлежит одному списку

```csharp
var a = new LinkedList<int>([1, 2]);
var b = new LinkedList<int>();
b.AddLast(a.First!);
```

`InvalidOperationException: The LinkedList node already belongs to a LinkedList.` Узел сначала удаляют из старого списка (`a.Remove(node)`), либо добавляют значение: `b.AddLast(a.First!.Value)`.

### Представление `SortedSet` живое и ограниченное

```csharp
var set = new SortedSet<int> { 1, 5, 10 };
var view = set.GetViewBetween(4, 12);
set.Add(7);
Console.WriteLine(string.Join(",", view));   // 5,7,10
view.Add(20);                                // ArgumentOutOfRangeException
```

### Альтернативный поиск и свой компаратор

```csharp
var dict = new Dictionary<string, int>(new MyComparer()) { ["a"] = 1 };
Console.WriteLine(dict.TryGetAlternateLookup<ReadOnlySpan<char>>(out _));   // False
dict.GetAlternateLookup<ReadOnlySpan<char>>();

class MyComparer : IEqualityComparer<string>
{
    public bool Equals(string? x, string? y) => string.Equals(x, y);
    public int GetHashCode(string s) => s.GetHashCode();
}
```

`False`, затем `InvalidOperationException: The collection's comparer does not support the requested operation.` Своему компаратору нужно реализовать ещё и `IAlternateEqualityComparer<ReadOnlySpan<char>, string>`.

### Перечисление через интерфейс выделяет память

```csharp
var list = new List<int>(Enumerable.Range(0, 100));
static long Sum(IEnumerable<int> xs) { long s = 0; foreach (var x in xs) s += x; return s; }
static long SumList(List<int> xs) { long s = 0; foreach (var x in xs) s += x; return s; }
```

Замер `GC.GetAllocatedBytesForCurrentThread()` вокруг вызовов: `List<int>: 0 B, IEnumerable<int>: 40 B`. Структурный перечислитель упаковывается. В горячем пути принимайте конкретный тип или `ReadOnlySpan<T>`.

### Равные приоритеты выходят не по порядку

```csharp
var queue = new PriorityQueue<string, int>();
foreach (var e in new[] { "a", "b", "c", "d", "e" }) queue.Enqueue(e, 0);
// dequeued: a,e,d,c,b
```

Куча не стабильна. Для FIFO среди равных используйте приоритет `(priority, sequence)`.

### Представление только для чтения — не копия

```csharp
var list = new List<int> { 1, 2, 3 };
var view = list.AsReadOnly();
list.Add(4);
Console.WriteLine(view.Count);           // 4
IReadOnlyList<int> ro = list;
((List<int>)ro).Add(5);
Console.WriteLine(list.Count);           // 5
```

`ReadOnlyCollection<T>` видит изменения исходного списка. Интерфейс `IReadOnlyList<T>` над `List<T>` не защищает вовсе: тип можно привести обратно.

## Чек-лист code review

1. **Сложность поиска.** Нет ли `List.Contains`, `IndexOf`, `Any(x => x == …)` внутри цикла? Такие места — O(n²); нужны `HashSet` или `Dictionary`.
2. **Двойной поиск.** `ContainsKey` + индексатор, `Contains` + `Add`, `ContainsKey` + `Remove` → `TryGetValue`, `HashSet.Add` (возвращает `bool`), `Remove(key, out value)`.
3. **Компаратор строк.** У строковых ключей явно задан `StringComparer`, и он совпадает со смыслом данных (идентификаторы — `Ordinal`, заголовки HTTP — `OrdinalIgnoreCase`).
4. **Изменение при обходе.** Нет `Remove`/`Add` внутри `foreach` по той же коллекции → `RemoveAll`, обход в обратном порядке по индексу, сбор в новый список.
5. **Ключи неизменяемы.** Объекты в `HashSet` и ключи словарей не меняются после добавления; `Equals` и `GetHashCode` согласованы.
6. **Тип в API.** Публичные методы возвращают `IReadOnlyList<T>`, `IReadOnlyDictionary` или неизменяемую коллекцию, а не внутренний `List<T>`; принимают самый общий тип, который им нужен.
7. **Потоки.** Общая изменяемая коллекция защищена блокировкой или заменена на `Concurrent*`/`Immutable*`; нет «проверь, потом действуй» (`ContainsKey` + `TryAdd`) на `ConcurrentDictionary`; фабрики `GetOrAdd` без побочных эффектов.

### Пример ревью

Изменение: метод возвращает активных пользователей без повторов, в порядке первого появления.

```csharp
public static List<string> ActiveUnique(List<string> users, List<string> banned)
{
    var unique = new List<string>();
    foreach (var u in users)
        if (!unique.Contains(u)) unique.Add(u);
    foreach (var u in unique)
        if (banned.Contains(u)) unique.Remove(u);
    return unique;
}
```

Замечания ревьюера:

- 🔴 **Строка 6–7:** `unique.Remove(u)` внутри `foreach (var u in unique)` бросает `InvalidOperationException: Collection was modified` при первом же заблокированном пользователе. Метод не работает.
- 🟠 **Строка 4–5:** `unique.Contains` внутри цикла — O(n²). На 20 000 пользователях (15 000 уникальных) и 2 000 заблокированных вариант с `List.Contains` (даже с исправленным удалением через `RemoveAll`) работал 330 мс, вариант с `HashSet` — 8 мс (Release, наша машина).
- 🟠 **Строка 7:** `banned.Contains` — тоже линейный поиск: из списка блокировок нужно сделать `HashSet`.
- 🟡 **Сигнатура:** параметры могут быть `IEnumerable<string>` — метод только перебирает их. Компаратор строк лучше задать явно.

Исправленный код:

```csharp
public static List<string> ActiveUnique(IEnumerable<string> users, IEnumerable<string> banned)
{
    var bannedSet = new HashSet<string>(banned, StringComparer.Ordinal);
    var seen = new HashSet<string>(StringComparer.Ordinal);
    var result = new List<string>();
    foreach (var u in users)
        if (!bannedSet.Contains(u) && seen.Add(u)) result.Add(u);
    return result;
}
```

Результат совпал с медленной версией (13 000 пользователей, тот же порядок). `seen.Add` и проверяет, и добавляет — один поиск вместо двух. Ловушка для ревьюера: `List<string> result` здесь верен — нужен порядок первого появления, а `HashSet` его не гарантирует.

## Компромиссы и альтернативы

| Задача | Выбор по умолчанию | Когда другое |
|---|---|---|
| Последовательность | `List<T>` | `T[]` — размер известен и не меняется; `ImmutableArray<T>` — отдать наружу без копирования; `LinkedList<T>` — только при частых вставках рядом с уже найденными узлами и больших n |
| Поиск по ключу | `Dictionary` | `FrozenDictionary` — только чтение после старта; `SortedDictionary` — нужен порядок или диапазоны; `OrderedDictionary` — порядок вставки и доступ по позиции; `ConcurrentDictionary` — запись из многих потоков |
| Множество | `HashSet` | `SortedSet` — порядок, `Min`/`Max`, диапазоны; `BitArray` — плотный диапазон небольших целых; `FrozenSet` — только чтение |
| Очередь задач между потоками | `Channel<T>` | `BlockingCollection<T>` — синхронный код; `ConcurrentQueue<T>` — без ожидания |
| Общие данные для чтения многими потоками | `Immutable*` или `Frozen*` + замена ссылки | `ReaderWriterLockSlim` над обычной коллекцией — если данные огромные и меняются часто |
| Небольшая коллекция (до ~10) | `List<T>` или массив | для 5 элементов линейный поиск часто быстрее хеширования — проверяйте замером ([19 · Производительность](../19-performance/overview.ru.md)) |

## Вопросы с собеседований

<details>
<summary>1. Почему <code>List&lt;T&gt;.Add</code> — O(1), если массив иногда копируется целиком?</summary>

Ёмкость растёт вдвое, поэтому на n добавлений приходится копирований 1 + 2 + 4 + … + n < 2n элементов. В среднем на одну операцию — O(1): это амортизированная оценка. Отдельный `Add` при росте стоит O(n).
</details>

<details>
<summary>2. Как устроен <code>Dictionary&lt;TKey, TValue&gt;</code> и почему его размер — простое число?</summary>

Массив корзин `int[]` и плотный массив записей с полем `next`; коллизии образуют цепочку через `next` внутри массива записей. Номер корзины — остаток от деления хеша на размер. Простой размер распределяет по корзинам даже «плохие» хеши, кратные какому-то числу. Остаток считается быстрым умножением (`_fastModMultiplier`).
</details>

<details>
<summary>3. Сохраняет ли <code>Dictionary</code> порядок вставки?</summary>

Нет. Пока не было удалений, перечисление идёт по массиву записей, и порядок совпадает с порядком вставки — но это деталь реализации. После удаления свободное место переиспользуется: `{a, b, c}`, удалить `a`, добавить `d` → `d, b, c`. Для гарантированного порядка — `OrderedDictionary<TKey, TValue>` (.NET 9).
</details>

<details>
<summary>4. Что будет, если изменить объект, который лежит в <code>HashSet</code>, так, что изменится его хеш?</summary>

Элемент останется в корзине старого хеша. `Contains` и `Remove` ищут в корзине нового хеша и не находят его, но `Count` его учитывает. Это «потерянный» элемент; спасает только пересоздание множества. Поэтому ключи должны быть неизменяемыми.
</details>

<details>
<summary>5. Можно ли удалять элементы словаря внутри <code>foreach</code> по нему?</summary>

С .NET Core 3.0 — да: `Remove` и `Clear` не меняют версию словаря. Добавление нового ключа или запись по новому ключу — `InvalidOperationException`. У `List<T>` и `HashSet<T>` удаление в `foreach` бросает исключение.
</details>

<details>
<summary>6. Какая куча внутри <code>PriorityQueue</code> и стабильна ли она?</summary>

4-арная мин-куча в массиве. Не стабильна: элементы с одинаковым приоритетом выходят в произвольном порядке (в опыте — `a, e, d, c, b` при вставке `a…e`). Для стабильности — составной приоритет `(priority, sequence)`. Операции «уменьшить приоритет» нет: элемент добавляют повторно и пропускают устаревшие записи.
</details>

<details>
<summary>7. Чем <code>SortedDictionary</code> отличается от <code>SortedList</code>?</summary>

`SortedDictionary` — красно-чёрное дерево: вставка и удаление O(log n), узел на элемент. `SortedList` — два отсортированных массива: поиск O(log n), вставка O(n) из-за сдвига, но меньше памяти, быстрый обход и доступ по позиции (`GetKeyAtIndex`). Для «загрузить отсортированные данные и читать» — `SortedList`; для частых изменений — `SortedDictionary`.
</details>

<details>
<summary>8. Почему <code>Queue&lt;T&gt;.Dequeue</code> не сдвигает массив?</summary>

Очередь — кольцевой буфер: `_head` просто сдвигается вперёд, освобождённая ячейка обнуляется (для ссылочных типов), а `_tail` при достижении конца массива переходит в начало. Массив копируется только при росте.
</details>

<details>
<summary>9. Как <code>ImmutableList&lt;T&gt;.Add</code> работает за O(log n), а не копирует всё?</summary>

Это AVL-дерево с разделением структуры: новая версия создаёт заново только узлы на пути от корня к месту вставки (O(log n)), остальные поддеревья общие со старой версией. Обе версии остаются корректными.
</details>

<details>
<summary>10. Когда <code>ImmutableArray&lt;T&gt;</code> лучше <code>ImmutableList&lt;T&gt;</code> и в чём его подвох?</summary>

`ImmutableArray` — обёртка над массивом: индекс O(1), минимум памяти, быстрый перебор; но каждое изменение копирует весь массив. Лучше, когда читают часто, а меняют редко. Подвох: это структура, и `default(ImmutableArray<T>)` содержит `null`-массив — `Length` бросает `NullReferenceException`; нужна проверка `IsDefault`.
</details>

<details>
<summary>11. Почему <code>FrozenDictionary</code> читает быстрее <code>Dictionary</code> и когда его не брать?</summary>

При создании он анализирует ключи и выбирает стратегию: корзины по длине строк, хеш только по различающейся подстроке, прямой индекс для плотных целых, таблица с минимумом коллизий. Изменений не бывает, поэтому нет версий и списков свободных мест. Создание заметно дороже — для данных, которые строятся часто (на каждый запрос), он невыгоден.
</details>

<details>
<summary>12. Вызовет ли <code>ConcurrentDictionary.GetOrAdd</code> фабрику один раз?</summary>

Не обязательно. Фабрика вызывается вне блокировки: если несколько потоков одновременно не нашли ключ, каждый вызовет её, а в словаре останется одно значение. В опыте с 8 потоками фабрика вызвалась 8 раз. Решение — хранить `Lazy<T>`: значение `Lazy` вычисляется один раз (в опыте — 1 вызов).
</details>

<details>
<summary>13. Как <code>ConcurrentDictionary</code> читает без блокировок?</summary>

Корзины — односвязные списки неизменяемых узлов; ссылки читаются как `volatile`. Запись берёт одну из блокировок (по умолчанию их столько, сколько процессоров) и публикует новый узел атомарной записью ссылки. Читатель видит либо старый узел, либо новый, но никогда — частично записанный.
</details>

<details>
<summary>14. Подвох: что выведет <code>new Stack&lt;int&gt;(new Stack&lt;int&gt;([1, 2, 3])).Peek()</code>?</summary>

`1`. Исходный стек перечисляется от вершины: 3, 2, 1. Конструктор кладёт элементы в этом порядке, и последним на вершину ложится 1. Порядок копии перевёрнут.
</details>

<details>
<summary>15. Подвох: почему <code>foreach</code> по параметру типа <code>IEnumerable&lt;int&gt;</code> выделяет память, а по <code>List&lt;int&gt;</code> — нет?</summary>

`List<T>.GetEnumerator()` возвращает структуру, и `foreach` по `List<T>` работает с ней напрямую. Через интерфейс вызывается `IEnumerable<T>.GetEnumerator()`, который возвращает `IEnumerator<T>` — структура упаковывается (в опыте — 40 байт на перебор).
</details>

<details>
<summary>16. <code>ConcurrentBag&lt;T&gt;</code> — это потокобезопасная очередь?</summary>

Нет. У каждого потока свой локальный список; поток кладёт и берёт со своего конца (LIFO), а при пустом локальном списке крадёт у других. Порядок не гарантирован (`new ConcurrentBag<int>([1, 2, 3])` перечисляется как 3, 2, 1). Хорош, когда одни и те же потоки и кладут, и берут; для FIFO — `ConcurrentQueue<T>` или `Channel<T>`.
</details>

<details>
<summary>17. Что значит «перечисление <code>ConcurrentDictionary</code> безопасно, но не снимок»?</summary>

`foreach` не берёт блокировок и не бросает исключение, если словарь меняется в это время. Но изменения, сделанные во время обхода, могут попасть или не попасть в него. Для согласованного снимка — `ToArray()`, который берёт все блокировки (дорого).
</details>

<details>
<summary>18. Зачем <code>CollectionsMarshal.AsSpan</code> и чем он опасен?</summary>

Он отдаёт `Span<T>` над внутренним массивом `List<T>`: перебор и изменение без проверок версии и границ списка, удобно для векторизации. Опасность: если список вырос, массив заменён, и span продолжает показывать старый — изменения пропадают. Пока держите span, список не меняют.
</details>

## Шпаргалка

| Нужно | Бери |
|---|---|
| список с индексом | `List<T>` |
| уникальность, «уже видели?» | `HashSet<T>` |
| поиск по ключу | `Dictionary<K, V>` |
| порядок вставки + поиск | `OrderedDictionary<K, V>` |
| всегда отсортировано | `SortedDictionary<K, V>`, `SortedSet<T>` |
| ближайший больший, диапазон | `SortedSet<T>.GetViewBetween` |
| FIFO, LIFO | `Queue<T>`, `Stack<T>` |
| минимум из многих, Дейкстра, top-K | `PriorityQueue<E, P>` |
| LRU-кеш | `Dictionary<K, LinkedListNode<T>>` + `LinkedList<T>` |
| справочник, собранный при старте | `FrozenDictionary`, `FrozenSet` |
| снимок для чтения многими потоками | `ImmutableArray`, `ImmutableDictionary` + `ImmutableInterlocked` |
| запись из многих потоков | `ConcurrentDictionary`, `ConcurrentQueue` |
| производитель–потребитель | `Channel<T>`, `BlockingCollection<T>` |
| UI-привязка | `ObservableCollection<T>` |
| свой тип коллекции с проверками | наследник `Collection<T>` или `KeyedCollection<K, T>` |
| несколько значений по ключу | `ILookup<K, V>` (`ToLookup`), `Dictionary<K, List<V>>` |
| много флагов | `BitArray`, `BitVector32`, `[Flags] enum` |

## Связанные материалы

- Пререквизиты: [продвинутая теория](advanced.ru.md), [06 · Коллекции и обобщения](../06-collections-and-generics/expert.ru.md)
- Равенство и хеш-коды: [05 · Интерфейсы, структуры, записи](../05-interfaces-structs-records/advanced.ru.md)
- `Span<T>`: [12a · Span и Memory](../12a-span-and-memory/overview.ru.md)
- Потоки и каналы: [18 · Многопоточность](../18-concurrency/advanced.ru.md)
- Структуры данных без привязки к языку: [стеки, очереди, хеш-таблицы](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.ru.md), [кучи и очереди с приоритетом](../../../algorithms/modules/07-heaps-and-priority-queues/overview.ru.md)
- Устройство `dict` и `list` в CPython: [Python: модель данных изнутри](../../../python/modules/17-data-model-internals/overview.ru.md)
- Механизмы синхронизации потоков: [18b · Справочник механизмов синхронизации .NET](../18b-synchronization-catalog/overview.ru.md)

## Источники

- [`Dictionary<TKey,TValue>` — исходный код (dotnet/runtime)](https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/Collections/Generic/Dictionary.cs)
- [`PriorityQueue<TElement,TPriority>` — исходный код](https://github.com/dotnet/runtime/blob/main/src/libraries/System.Collections/src/System/Collections/Generic/PriorityQueue.cs)
- [`ConcurrentDictionary<TKey,TValue>` — исходный код](https://github.com/dotnet/runtime/blob/main/src/libraries/System.Collections.Concurrent/src/System/Collections/Concurrent/ConcurrentDictionary.cs)
- [`FrozenDictionary<TKey,TValue>`](https://learn.microsoft.com/dotnet/api/system.collections.frozen.frozendictionary-2)
- [Collections and data structures](https://learn.microsoft.com/dotnet/standard/collections/)
- [Immutable collections](https://learn.microsoft.com/dotnet/api/system.collections.immutable)
- [Collection expressions](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/collection-expressions)
- [Thread-safe collections](https://learn.microsoft.com/dotnet/standard/collections/thread-safe/)
