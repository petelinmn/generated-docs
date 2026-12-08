---
title: "Рекурсия и бинарный поиск: продвинутая теория"
lang: ru
track: algorithms
kind: module
doc: advanced
slug: 04-recursion-and-binary-search
part: 1
tags: [computer-science, algorithms, recursion, binary-search, memoization]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Рекурсия и бинарный поиск: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Разделяй и властвуй

Разделить, решить части, объединить. Максимум массива так найти можно, но выгода появляется, когда объединение дешевле решения в лоб. Пример — быстрое возведение в степень: одна подзадача вдвое меньше.

```python
calls = 0

def power(x, n):
    global calls
    calls += 1
    if n == 0:
        return 1
    half = power(x, n // 2)
    return half * half * (x if n % 2 else 1)

print(power(3, 13), calls)
```

```text
1594323 5
```

Если написать `power(x, n // 2) * power(x, n // 2)`, вызовов станет `O(n)`.

## Мемоизация

Когда подзадачи повторяются, результат запоминают.

```python
from functools import cache

@cache
def ways(n):                 # climb n stairs by 1 or 2 steps
    if n <= 1:
        return 1
    return ways(n - 1) + ways(n - 2)

print(ways(40), ways.cache_info().currsize)
```

```text
165580141 41
```

Вместо экспоненты — `O(n)` вычислений.

## Модуль bisect

```python
from bisect import bisect_left, bisect_right, insort

a = [1, 3, 3, 3, 7]
print(bisect_left(a, 3), bisect_right(a, 3))
print(bisect_right(a, 3) - bisect_left(a, 3))   # count of 3
insort(a, 5)
print(a)
```

```text
1 4
3
[1, 3, 3, 3, 5, 7]
```

`bisect_left` — первая позиция с элементом `>= x`, `bisect_right` — с элементом `> x`. `insort` ищет за `O(log n)`, но вставляет за `O(n)`.

## Поиск по ответу

Если вопрос «хватит ли `k`?» монотонен (хватает `k` — хватит и `k + 1`), минимальное `k` ищется бинарным поиском. Пример: минимальная вместимость машины, чтобы перевезти грузы по порядку за `days` дней.

```python
def min_capacity(weights, days):
    def fits(capacity):
        used, load = 1, 0
        for w in weights:
            if load + w > capacity:
                used, load = used + 1, 0
            load += w
        return used <= days

    lo, hi = max(weights), sum(weights)
    while lo < hi:
        mid = (lo + hi) // 2
        if fits(mid):
            hi = mid
        else:
            lo = mid + 1
    return lo

print(min_capacity([1, 2, 3, 4, 5, 6, 7, 8, 9, 10], 5))
```

```text
15
```

Сложность `O(n log S)`, где `S` — сумма весов.

## Лучшие практики

- Определи инвариант: что гарантированно верно левее `lo` и правее `hi`.
- Для линейной рекурсии используй цикл, для обхода глубоких структур — свой стек.
- Бери `bisect`, а не пиши поиск заново.

## Частые ошибки

- ❌ Мемоизация функции с изменяемыми аргументами → ✅ ключи кеша должны быть хешируемыми.
- ❌ Неверные границы поиска по ответу → ✅ `lo` должен быть не больше ответа, `hi` — заведомо подходить.
- ❌ Срезы в рекурсии → ✅ передавай индексы.

## Сравнение с другими треками

В C# это `Array.BinarySearch` и `List<T>.BinarySearch`: при отсутствии элемента они возвращают отрицательное число — побитовое дополнение позиции вставки.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Декораторы в Python](../../../python/modules/10-decorators-and-closures/overview.ru.md)

## Источники

- [Python: bisect](https://docs.python.org/3/library/bisect.html)
- [Python: functools.cache](https://docs.python.org/3/library/functools.html#functools.cache)
- [.NET: Array.BinarySearch](https://learn.microsoft.com/en-us/dotnet/api/system.array.binarysearch)
