---
title: "Упражнения: справочник коллекций .NET"
lang: ru
track: csharp
kind: module
doc: exercises
slug: 06a-collections-catalog
part: 1
tags: [collections, hashset, priority-queue, linked-list, sorted-collections, concurrent-collections]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Упражнения: справочник коллекций .NET

🌐 **Русский** · [English](exercises.en.md)

> Решения и тесты: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~Solution"`.

## 1. 🟢 Первый повтор

**Задача:** верните первый элемент последовательности, который встретился второй раз. Для `[3, 1, 4, 1, 5, 3]` ответ — `1`: он повторился раньше, чем `3`. Если повторов нет, верните `false`. Сигнатура: `bool TryFirstRepeated<T>(IEnumerable<T> items, out T? repeated)`.

<details><summary>Подсказка</summary>

`HashSet<T>.Add` возвращает `false`, если элемент уже есть.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 1: the first element that appears a second time. HashSet.Add returns false for a duplicate.
public static class Repeats
{
    public static bool TryFirstRepeated<T>(IEnumerable<T> items, out T? repeated)
    {
        var seen = new HashSet<T>();
        foreach (var item in items)
        {
            if (!seen.Add(item))
            {
                repeated = item;
                return true;
            }
        }
        repeated = default;
        return false;
    }
}
```

Один проход, O(n) времени и памяти.

</details>

## 2. 🟢 Самые частые слова

**Задача:** верните `k` самых частых слов, от частого к редкому; при равной частоте — по алфавиту. Для `"a b c b a b d c e"` и `k = 3` ответ — `b, a, c`. Не сортируйте все слова: держите только `k` лучших.

<details><summary>Подсказка</summary>

Посчитайте частоты в `Dictionary`. Затем — `PriorityQueue` размера `k`, в корне которой «худший» из лучших: меньшая частота, а при равной — слово, которое позже по алфавиту. Если очередь выросла больше `k`, извлеките корень.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 2: the k most frequent words. A min-heap of size k keeps the current top: O(n log k).
public static class TopWords
{
    public static List<string> Top(IEnumerable<string> words, int k)
    {
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var w in words) counts[w] = counts.GetValueOrDefault(w) + 1;

        // The heap root is the "weakest" entry: fewer occurrences, then alphabetically later.
        var weakestFirst = Comparer<(int Count, string Word)>.Create((a, b) =>
            a.Count != b.Count ? a.Count.CompareTo(b.Count) : string.CompareOrdinal(b.Word, a.Word));
        var heap = new PriorityQueue<string, (int, string)>(weakestFirst);
        foreach (var (word, count) in counts)
        {
            heap.Enqueue(word, (count, word));
            if (heap.Count > k) heap.Dequeue();
        }

        var result = new List<string>(heap.Count);
        while (heap.Count > 0) result.Add(heap.Dequeue());
        result.Reverse(); // strongest first
        return result;
    }
}
```

O(n log k): куча никогда не больше `k`. Элементы выходят от худшего к лучшему, поэтому в конце список разворачивается.

</details>

## 3. 🟡 LRU-кеш

**Задача:** кеш на `capacity` элементов. `TryGet` и `Put` работают за O(1); `Put` при переполнении вытесняет элемент, к которому дольше всего не обращались. `KeysByRecency()` возвращает ключи от последнего использованного к самому старому.

<details><summary>Подсказка</summary>

`LinkedList<T>` хранит порядок использования: свежий — в начале. `Dictionary<TKey, LinkedListNode<T>>` находит узел по ключу, а `LinkedList.Remove(node)` и `AddFirst(node)` — O(1).

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 3: an LRU cache with O(1) Get and Put: Dictionary for lookup, LinkedList for recency.
public sealed class LruCache<TKey, TValue>(int capacity) where TKey : notnull
{
    private readonly Dictionary<TKey, LinkedListNode<(TKey Key, TValue Value)>> _map = new(capacity);
    private readonly LinkedList<(TKey Key, TValue Value)> _order = new(); // First = most recent

    public int Count => _map.Count;

    public bool TryGet(TKey key, out TValue value)
    {
        if (_map.TryGetValue(key, out var node))
        {
            _order.Remove(node);
            _order.AddFirst(node);
            value = node.Value.Value;
            return true;
        }
        value = default!;
        return false;
    }

    public void Put(TKey key, TValue value)
    {
        if (_map.TryGetValue(key, out var existing))
        {
            existing.Value = (key, value);
            _order.Remove(existing);
            _order.AddFirst(existing);
            return;
        }
        if (_map.Count == capacity)
        {
            var oldest = _order.Last!;
            _order.RemoveLast();
            _map.Remove(oldest.Value.Key);
        }
        _map[key] = _order.AddFirst((key, value));
    }

    public IEnumerable<TKey> KeysByRecency() => _order.Select(x => x.Key);
}
```

Узел переставляется, а не создаётся заново: без лишних аллокаций. Кеш не потокобезопасен.

</details>

## 4. 🟡 Бронирование без пересечений

**Задача:** класс `Bookings` с методом `bool TryBook(int start, int end)`, который бронирует полуинтервал `[start, end)`, если он не пересекается с уже забронированными. Касание разрешено: `[10, 20)` и `[20, 30)` не пересекаются. Свойство `All` возвращает брони по возрастанию начала. Время — O(log n) на бронь.

<details><summary>Подсказка</summary>

Брони не пересекаются, поэтому, отсортированные по началу, они отсортированы и по концу. Новому интервалу может мешать только последняя бронь, которая **начинается раньше `end`**: найдите её через `SortedSet.GetViewBetween(...).Max`.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 4: book [start, end) intervals without overlaps. Only the neighbours by start can overlap.
public sealed class Bookings
{
    private readonly SortedSet<(int Start, int End)> _booked = new();

    public bool TryBook(int start, int end)
    {
        if (end <= start) throw new ArgumentException("empty interval");
        // The last booking that starts before `end`.
        var before = _booked.GetViewBetween((int.MinValue, int.MinValue), (end - 1, int.MaxValue));
        // Max is O(log n), Count would walk the whole view. Max of an empty view is default: check membership.
        var last = before.Max;
        if (before.Contains(last) && last.End > start) return false;
        _booked.Add((start, end));
        return true;
    }

    public IEnumerable<(int Start, int End)> All => _booked;
}
```

Сравнение кортежей идёт сначала по `Start`, потом по `End`, поэтому верхняя граница `(end - 1, int.MaxValue)` захватывает все брони, начинающиеся до `end`. Создание представления и `Max` — O(log n), а `Count` обходит весь диапазон: на множестве из миллиона элементов 100 вызовов `Count` по полному представлению заняли 861 мс, `Max` — меньше 1 мс. У пустого представления `Max` возвращает `default`, поэтому принадлежность проверяется через `Contains`.

</details>

## 5. 🔴 Потокобезопасная мемоизация

**Задача:** `Memo<TKey, TValue>` с методом `Get(key)`: при одновременных вызовах для одного ключа функция выполняется ровно один раз; если функция бросила исключение, оно не кешируется — следующий `Get` пробует снова.

<details><summary>Подсказка</summary>

`ConcurrentDictionary<TKey, Lazy<TValue>>`. `Lazy` с `ExecutionAndPublication` кеширует и исключение — значит, неудачную запись нужно удалить. Удаляйте ровно тот `Lazy`, который упал: другой поток мог уже положить новый.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 5: a thread-safe memo that computes each key once and does not cache failures.
public sealed class Memo<TKey, TValue>(Func<TKey, TValue> compute) where TKey : notnull
{
    private readonly ConcurrentDictionary<TKey, Lazy<TValue>> _cache = new();

    public TValue Get(TKey key)
    {
        var lazy = _cache.GetOrAdd(key, k => new Lazy<TValue>(() => compute(k), LazyThreadSafetyMode.ExecutionAndPublication));
        try
        {
            return lazy.Value;
        }
        catch
        {
            // Remove only this exact entry: another thread may already have replaced it.
            _cache.TryRemove(new KeyValuePair<TKey, Lazy<TValue>>(key, lazy));
            throw;
        }
    }
}
```

`TryRemove(KeyValuePair)` удаляет запись, только если значение совпадает, — атомарная операция «сравни и удали».

</details>

## 6. 🔴 Слияние отсортированных последовательностей

**Задача:** лениво слейте `k` отсортированных последовательностей в одну отсортированную. `Merge.Sorted([[1, 4, 9], [2, 3, 10], [], [5]])` → `1, 2, 3, 4, 5, 9, 10`. Если потребитель остановился раньше (`Take(2)`), остальные элементы не читаются, а перечислители закрываются.

<details><summary>Подсказка</summary>

В `PriorityQueue<IEnumerator<T>, T>` лежит по одному перечислителю от каждого источника с приоритетом — его текущим элементом. Извлекли минимальный — выдали `Current`, сдвинули `MoveNext` и, если элементы есть, положили обратно.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 6: merge k sorted sequences lazily. The heap holds one current element per source: O(n log k).
public static class Merge
{
    public static IEnumerable<T> Sorted<T>(IEnumerable<IEnumerable<T>> sources, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        var heap = new PriorityQueue<IEnumerator<T>, T>(comparer);
        var all = new List<IEnumerator<T>>();
        try
        {
            foreach (var source in sources)
            {
                var e = source.GetEnumerator();
                all.Add(e);
                if (e.MoveNext()) heap.Enqueue(e, e.Current);
            }
            while (heap.TryDequeue(out var e, out var value))
            {
                yield return value;
                if (e.MoveNext()) heap.Enqueue(e, e.Current);
            }
        }
        finally
        {
            foreach (var e in all) e.Dispose();
        }
    }
}
```

O(n log k) для n элементов всего. `try`/`finally` в итераторе выполняется и при досрочном `Dispose` перечислителя — так закрываются все источники.

</details>
