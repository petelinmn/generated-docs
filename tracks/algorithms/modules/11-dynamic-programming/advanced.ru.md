---
title: "Динамическое программирование: продвинутая теория"
lang: ru
track: algorithms
kind: module
doc: advanced
slug: 11-dynamic-programming
part: 2
tags: [computer-science, dynamic-programming, memoization, knapsack, edit-distance]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Динамическое программирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Рюкзак 0/1

`dp[c]` — лучшая ценность при вместимости `c`. Одной строки достаточно, если идти по вместимости сверху вниз.

```python
def knapsack(capacity, items):
    dp = [0] * (capacity + 1)
    for value, weight in items:
        for c in range(capacity, weight - 1, -1):    # downwards: each item at most once
            dp[c] = max(dp[c], dp[c - weight] + value)
    return dp[capacity]

print(knapsack(50, [(60, 10), (100, 20), (120, 30)]))
```

```text
220
```

## Наибольшая общая подпоследовательность

`dp[i][j]` — длина ответа для префиксов длины `i` и `j`.

```python
def lcs(a, b):
    dp = [[0] * (len(b) + 1) for _ in range(len(a) + 1)]
    for i, x in enumerate(a, 1):
        for j, y in enumerate(b, 1):
            dp[i][j] = dp[i - 1][j - 1] + 1 if x == y else max(dp[i - 1][j], dp[i][j - 1])
    out, i, j = [], len(a), len(b)
    while i and j:
        if a[i - 1] == b[j - 1]:
            out.append(a[i - 1])
            i, j = i - 1, j - 1
        elif dp[i - 1][j] >= dp[i][j - 1]:
            i -= 1
        else:
            j -= 1
    return "".join(reversed(out))

print(lcs("programming", "gaming"))
```

```text
gaming
```

## Редакционное расстояние

Минимум вставок, удалений и замен (расстояние Левенштейна). Хватает двух строк таблицы.

```python
def distance(a, b):
    previous = list(range(len(b) + 1))
    for i, x in enumerate(a, 1):
        current = [i]
        for j, y in enumerate(b, 1):
            current.append(min(previous[j] + 1,              # delete x
                               current[j - 1] + 1,           # insert y
                               previous[j - 1] + (x != y)))  # replace or keep
        previous = current
    return previous[-1]

print(distance("kitten", "sitting"), distance("flaw", "lawn"))
```

```text
3 2
```

## Возрастающая подпоследовательность за O(n log n)

```python
from bisect import bisect_left

def lis_length(a):
    tails = []                          # tails[k]: smallest tail of an increasing run of length k+1
    for x in a:
        i = bisect_left(tails, x)
        tails[i:i + 1] = [x]
    return len(tails)

print(lis_length([10, 9, 2, 5, 3, 7, 101, 18]))
```

```text
4
```

## Лучшие практики

- Сначала написать мемоизацию — она ближе к определению, затем при необходимости табуляцию.
- Оценить число состояний до написания кода.
- Проверять на малых входах против перебора.

## Частые ошибки

- ❌ Изменяемые аргументы у кешируемой функции → ✅ кортежи и числа.
- ❌ Сжать таблицу до строки и потом восстанавливать ответ → ✅ для восстановления нужны выборы.

## Сравнение с другими треками

Тот же приём — кеш результатов чистой функции — используется для [декораторов в Python](../../../python/modules/10-decorators-and-closures/overview.ru.md).

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Бинарный поиск](../04-recursion-and-binary-search/overview.ru.md)

## Источники

- [cp-algorithms: Knapsack](https://cp-algorithms.com/dynamic_programming/knapsack.html)
- [Python: bisect](https://docs.python.org/3/library/bisect.html)
- [cp-algorithms: Longest increasing subsequence](https://cp-algorithms.com/dynamic_programming/longest_increasing_subsequence.html)
