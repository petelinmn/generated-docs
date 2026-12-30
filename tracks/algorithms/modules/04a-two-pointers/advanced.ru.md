---
title: "Два указателя и скользящее окно: продвинутая теория"
lang: ru
track: algorithms
kind: module
doc: advanced
slug: 04a-two-pointers
part: 1
tags: [algorithms, two-pointers, sliding-window, prefix-sums]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Два указателя и скользящее окно: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Переменное окно

Правая граница расширяет окно, левая сужает, пока условие не восстановится.

```python
def longest_unique(text: str) -> int:
    last: dict[str, int] = {}
    left = best = 0
    for right, ch in enumerate(text):
        if ch in last and last[ch] >= left:
            left = last[ch] + 1
        last[ch] = right
        best = max(best, right - left + 1)
    return best


print(longest_unique("abcabcbb"), longest_unique("abba"), longest_unique(""))
```

```text
3 2 0
```

Проверка `last[ch] >= left` не даёт левой границе уехать назад — это видно на `"abba"`.

```python
def min_len_at_least(values: list[int], target: int) -> int:
    """values must be non-negative."""
    left = total = 0
    best = len(values) + 1
    for right, value in enumerate(values):
        total += value
        while total >= target and left <= right:
            best = min(best, right - left + 1)
            total -= values[left]
            left += 1
    return best if best <= len(values) else 0


print(min_len_at_least([2, 3, 1, 2, 4, 3], 7), min_len_at_least([1, 1], 5))
```

```text
2 0
```

Вложенный `while` не делает алгоритм квадратичным: `left` за всё время увеличивается не более n раз.

## Отрицательные числа ломают окно

`min_len_at_least([3, -2, 5], 5)` возвращает 3, хотя отрезок `[5]` длины 1 подходит: при отрицательных элементах сужение может увеличивать сумму, монотонности нет.

## Префиксные суммы

Сумма отрезка равна разности префиксов:

```python
def count_subarrays(values: list[int], target: int) -> int:
    seen = {0: 1}
    prefix = count = 0
    for value in values:
        prefix += value
        count += seen.get(prefix - target, 0)
        seen[prefix] = seen.get(prefix, 0) + 1
    return count


print(count_subarrays([5, -4, 6], 7), count_subarrays([1, 1, 1], 2))
```

```text
1 2
```

Работает с любыми знаками; цена — O(n) памяти.

## Максимум в окне

```python
from collections import deque


def window_max(values: list[int], k: int) -> list[int]:
    q: deque[int] = deque()
    out = []
    for i, value in enumerate(values):
        while q and values[q[-1]] <= value:
            q.pop()
        q.append(i)
        if q[0] <= i - k:
            q.popleft()
        if i >= k - 1:
            out.append(values[q[0]])
    return out


print(window_max([1, 3, -1, -3, 5, 3, 6, 7], 3))
```

```text
[3, 3, 5, 5, 6, 7]
```

Очередь хранит индексы по убыванию значений: меньший и более старый элемент уже никогда не станет максимумом.

## Лучшие практики

- Записать инвариант окна словами до кода.
- Проверить пустой ввод, k = 1, k = n.
- Сверяться с наивным решением на случайных входах.

## Частые ошибки

- ❌ Переменное окно с отрицательными числами.
- ❌ `list.pop(0)` вместо `deque`.
- ❌ Обновлять ответ не в том месте цикла.

## Сравнение с другими треками

Скользящее окно — та же идея, что в [ограничении частоты запросов](../../../system-design/modules/09-reliability-patterns/overview.ru.md) и окнах потоковой обработки [Kafka](../../../kafka/modules/12-stream-processing/overview.ru.md).

## Связанные материалы

- [Очереди](../03-stacks-queues-hash-tables/advanced.ru.md)

## Источники

- [collections.deque](https://docs.python.org/3/library/collections.html#collections.deque)
