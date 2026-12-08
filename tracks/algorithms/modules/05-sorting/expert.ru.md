---
title: "Сортировки: экспертная теория"
lang: ru
track: algorithms
kind: module
doc: expert
slug: 05-sorting
part: 1
tags: [computer-science, algorithms, sorting, merge-sort, quicksort, stability]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Сортировки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

CPython сортирует адаптивным слиянием (Timsort): находит уже упорядоченные серии, короткие дополняет бинарными вставками и сливает; порядок слияний с версии 3.11 выбирает стратегия Powersort. На упорядоченных данных нужно `n − 1` сравнений:

```python
class Counted:
    comparisons = 0

    def __init__(self, v):
        self.v = v

    def __lt__(self, other):
        Counted.comparisons += 1
        return self.v < other.v

for data in (range(1000), range(999, -1, -1)):
    Counted.comparisons = 0
    sorted(Counted(v) for v in data)
    print(Counted.comparisons)
```

```text
999
999
```

Строго убывающая серия разворачивается, поэтому она тоже обходится в `n − 1` сравнений. Для сортировки достаточно метода `__lt__`.

## Справочник

| Средство | Назначение |
|---|---|
| `sorted(it, key=None, reverse=False)` | новый список из любого итерируемого |
| `list.sort(key=None, reverse=False)` | на месте, только список |
| `functools.cmp_to_key(cmp)` | функция сравнения как ключ |
| `functools.total_ordering` | достроить операции сравнения класса |
| `operator.itemgetter`, `attrgetter` | ключи по индексу и атрибуту |
| `heapq.nsmallest`, `nlargest` | `k` крайних |
| `heapq.merge(*iterables)` | ленивое слияние отсортированных |
| `bisect.insort` | поддерживать список отсортированным |

```python
import heapq
from functools import cmp_to_key
from operator import itemgetter

print(list(heapq.merge([1, 4], [2, 3])))
print(sorted([("a", 2), ("b", 1)], key=itemgetter(1)))
print(sorted(["10", "9"], key=cmp_to_key(lambda a, b: int(a + b < b + a) - int(a + b > b + a))))
```

```text
[1, 2, 3, 4]
[('b', 1), ('a', 2)]
['9', '10']
```

Ключ вычисляется один раз на элемент:

```python
calls = []
sorted([3, 1, 2], key=lambda x: calls.append(x) or x)
print(len(calls))
```

```text
3
```

## Подвохи

### `reverse=True` не равно развороту результата

```python
rows = [("a", 1), ("b", 1)]
print(sorted(rows, key=lambda r: r[1], reverse=True))
print(sorted(rows, key=lambda r: r[1])[::-1])
```

```text
[('a', 1), ('b', 1)]
[('b', 1), ('a', 1)]
```

`reverse=True` сохраняет исходный порядок равных.

### NaN ломает порядок

```python
nan = float("nan")
print(sorted([3.0, nan, 1.0]))
```

```text
[3.0, nan, 1.0]
```

Любое сравнение с NaN ложно. Отфильтруйте их или задайте ключ `(math.isnan(x), x)`.

### Список во время сортировки

```python
a = [3, 1, 2]
try:
    a.sort(key=lambda x: a.append(x) or x)
except ValueError as error:
    print(error)
```

```text
list modified during sort
```

### Смешанные типы

```python
try:
    sorted([1, "2", 3])
except TypeError as error:
    print(error)
print(sorted([1, "2", 3], key=int))
```

```text
'<' not supported between instances of 'str' and 'int'
[1, '2', 3]
```

## Компромиссы и альтернативы

- **Устойчивость против памяти:** слияние устойчиво, но требует буфера.
- **Полная сортировка против частичной:** для медианы есть quickselect — `O(n)` в среднем.
- **Внешняя сортировка:** данные не помещаются в память — сортируют куски и сливают (`heapq.merge`).
- **Поддерживаемый порядок:** при частых вставках выгоднее дерево, а не повторная сортировка.

## Вопросы с собеседований

**1. Почему нельзя сортировать сравнениями быстрее `n log n`?**

<details><summary>Ответ</summary>

Нужно различить `n!` перестановок; дерево решений имеет высоту не меньше `log₂ n!`.

</details>

**2. Что такое устойчивость и зачем она?**

<details><summary>Ответ</summary>

Равные по ключу сохраняют порядок; это позволяет сортировать по нескольким ключам проходами.

</details>

**3. Когда быстрая сортировка квадратична?**

<details><summary>Ответ</summary>

Когда разбиение постоянно вырожденное: например, крайний опорный на отсортированном массиве.

</details>

**4. Чем быстрая лучше слияния на практике?**

<details><summary>Ответ</summary>

Работает на месте и дружит с кешем. Но неустойчива и имеет квадратичный худший случай.

</details>

**5. Что такое интроспективная сортировка?**

<details><summary>Ответ</summary>

Быстрая, переключающаяся на пирамидальную при слишком глубокой рекурсии и на вставки для маленьких частей.

</details>

**6. Как найти k-й по величине элемент?**

<details><summary>Ответ</summary>

Quickselect за `O(n)` в среднем или куча размера `k` за `O(n log k)`.

</details>

**7. Как отсортировать массив из 0, 1 и 2 за один проход?**

<details><summary>Ответ</summary>

Разбиение на три части (задача о голландском флаге) тремя указателями.

</details>

**8. Сколько раз вызывается `key`?**

<details><summary>Ответ</summary>

Один раз на элемент.

</details>

**9. Как отсортировать файл больше памяти?**

<details><summary>Ответ</summary>

Внешнее слияние: отсортированные куски на диске, затем k-путевое слияние.

</details>

**10. Устойчив ли `List<T>.Sort` в .NET?**

<details><summary>Ответ</summary>

Нет. Для устойчивости используют `OrderBy`.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| отсортировать | `sorted(x, key=...)` |
| несколько ключей | кортеж в `key` |
| k лучших | `heapq.nlargest` |
| слить отсортированные | `heapq.merge` |

## Связанные материалы

- [Деревья поиска: когда порядок нужно поддерживать](../06-trees/overview.ru.md)
- [Планы запросов PostgreSQL: сортировка в базе](../../../postgresql/modules/09-performance-explain/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Python: Sorting Techniques](https://docs.python.org/3/howto/sorting.html)
- [CPython: listsort.txt](https://github.com/python/cpython/blob/main/Objects/listsort.txt)
- [Python: heapq](https://docs.python.org/3/library/heapq.html)
