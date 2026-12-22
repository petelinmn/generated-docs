---
title: "Квиз: справочник коллекций .NET"
lang: ru
track: csharp
kind: module
doc: quiz
slug: 06a-collections-catalog
part: 1
tags: [collections, dictionary, priority-queue, immutable-collections, frozen-collections, concurrent-collections]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Квиз: справочник коллекций .NET

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Нужно быстро проверять, встречался ли уже идентификатор. Какая коллекция?

- A. `List<string>` и `Contains`
- B. `HashSet<string>`
- C. `SortedList<string, bool>`
- D. `Queue<string>`

<details><summary>Ответ</summary>

**B.** `HashSet<T>.Add` возвращает `false`, если элемент уже есть, — проверка и добавление за один O(1) поиск. `List.Contains` — O(n), в цикле получается O(n²). `SortedList` — O(log n) поиск и O(n) вставка. `Queue` не умеет искать быстро. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какие коллекции гарантируют порядок перечисления? (несколько ответов)

- A. `Dictionary<TKey, TValue>`
- B. `OrderedDictionary<TKey, TValue>`
- C. `SortedDictionary<TKey, TValue>`
- D. `HashSet<T>`
- E. `List<T>`

<details><summary>Ответ</summary>

**B, C, E.** `OrderedDictionary` — порядок вставки, `SortedDictionary` — порядок ключей, `List` — порядок индексов. У `Dictionary` и `HashSet` порядок не гарантирован: после удаления новый элемент занимает освободившееся место. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что вернёт `Dequeue` у `PriorityQueue<string, int>` после `Enqueue("x", 5)`, `Enqueue("y", 1)`, `Enqueue("z", 3)`?

<details><summary>Ответ</summary>

`"y"`. Это мин-куча: первым выходит элемент с **наименьшим** приоритетом. Для обратного порядка передайте компаратор, например `Comparer<int>.Create((a, b) => b.CompareTo(a))`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Чем `FrozenDictionary` отличается от `ImmutableDictionary`?

<details><summary>Ответ</summary>

Обе нельзя изменить. `ImmutableDictionary` умеет создавать **новые версии** (`Add`, `SetItem`) за O(log n), но читает медленнее обычного словаря. `FrozenDictionary` не создаёт версий совсем, зато оптимизирован под чтение: дорогое создание, быстрее `Dictionary` при поиске. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что выведет код?

```csharp
var stack = new Stack<int>();
stack.Push(1);
stack.Push(2);
stack.Push(3);
Console.WriteLine(string.Join(",", stack));
```

<details><summary>Ответ</summary>

`3,2,1`. Стек перечисляется от вершины — в том порядке, в каком элементы выходили бы через `Pop`. → [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Найди ошибку

```csharp
if (counts.ContainsKey(word))
    counts[word] = counts[word] + 1;
else
    counts.Add(word, 1);
```

<details><summary>Ответ</summary>

Код работает, но ищет ключ три раза. Один поиск: `CollectionsMarshal.GetValueRefOrAddDefault(counts, word, out _)++` или хотя бы `counts[word] = counts.GetValueOrDefault(word) + 1` (два поиска). Ещё одно возможное замечание — нет `StringComparer`, если слова надо сравнивать без учёта регистра. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Восемь потоков одновременно вызывают `cache.GetOrAdd("k", Load)` на пустом `ConcurrentDictionary`. Сколько раз может выполниться `Load`?

- A. Ровно 1
- B. От 1 до 8
- C. Ровно 8
- D. 0 — фабрика ленивая

<details><summary>Ответ</summary>

**B.** Фабрика вызывается вне блокировки: каждый поток, не нашедший ключ, может вызвать её, но в словарь попадёт одно значение. В опыте вышло 8. Ровно один вызов даёт `ConcurrentDictionary<K, Lazy<V>>`. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Когда `SortedList<TKey, TValue>` лучше `SortedDictionary<TKey, TValue>`?

<details><summary>Ответ</summary>

Когда данные загружаются один раз (лучше — уже отсортированными) и дальше в основном читаются: два массива занимают меньше памяти, обходятся быстрее и дают доступ по позиции (`GetKeyAtIndex`). При частых вставках в случайное место `SortedList` проигрывает: вставка — O(n). → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Как в `PriorityQueue` реализовать алгоритм Дейкстры без операции «уменьшить приоритет»?

<details><summary>Ответ</summary>

При улучшении расстояния класть вершину ещё раз с новым приоритетом, а при извлечении пропускать запись, если её приоритет больше уже известного расстояния (устаревшая запись). Куча растёт до O(E), сложность остаётся O(E log V). → [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Чем опасен этот код?

```csharp
var span = CollectionsMarshal.AsSpan(list);
list.Add(42);
span[0] = 100;
```

<details><summary>Ответ</summary>

Если `Add` вызвал рост, список перешёл на новый массив, а `span` указывает на старый: запись `span[0] = 100` в список не попадёт. Пока держите span от `CollectionsMarshal.AsSpan`, список менять нельзя. → [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Что выведет код?

```csharp
var dict = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2, ["c"] = 3 };
dict.Remove("a");
dict["d"] = 4;
Console.WriteLine(string.Join(",", dict.Keys));
```

- A. `b,c,d`
- B. `d,b,c`
- C. `b,d,c`
- D. порядок случаен при каждом запуске

<details><summary>Ответ</summary>

**B.** Удалённая запись попадает в список свободных мест, и `d` занимает ячейку 0 массива записей, где была `a`. Перечисление идёт по массиву записей. Порядок не случаен, но и не гарантирован документацией — полагаться на него нельзя. → [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему `ImmutableList<T>.Add` работает за O(log n), а `ImmutableArray<T>.Add` — за O(n)?

<details><summary>Ответ</summary>

`ImmutableList` — AVL-дерево с разделением структуры: новая версия пересоздаёт только путь от корня к месту вставки. `ImmutableArray` — обёртка над массивом, и новая версия — новый массив целиком. Зато у `ImmutableArray` индекс O(1) и меньше памяти. → [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Что выведет код?

```csharp
ImmutableArray<int> items = default;
Console.WriteLine(items.IsDefault);
Console.WriteLine(items.Length);
```

<details><summary>Ответ</summary>

`True`, затем `NullReferenceException`. `ImmutableArray<T>` — структура над массивом, и в значении по умолчанию массива нет. Проверка — `IsDefault` или `IsDefaultOrEmpty`, инициализация — `[]`. → [Экспертная теория](expert.ru.md)

</details>
