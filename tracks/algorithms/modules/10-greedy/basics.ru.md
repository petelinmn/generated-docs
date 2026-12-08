---
title: "Жадные алгоритмы: базовая теория"
lang: ru
track: algorithms
kind: module
doc: basics
slug: 10-greedy
part: 2
tags: [computer-science, greedy, huffman, scheduling]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Жадные алгоритмы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [сортировки](../05-sorting/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Перебор всех вариантов растёт экспоненциально. Иногда структура задачи позволяет решить её одним проходом.

## Выбор отрезков

Нужно выбрать как можно больше непересекающихся встреч. Берём ту, что раньше заканчивается: она оставляет больше всего места остальным.

```python
def max_meetings(intervals):
    chosen, last_end = [], float("-inf")
    for start, end in sorted(intervals, key=lambda x: x[1]):   # earliest finish first
        if start >= last_end:
            chosen.append((start, end))
            last_end = end
    return chosen

print(max_meetings([(1, 4), (3, 5), (0, 6), (5, 7), (8, 9), (5, 9)]))
```

```text
[(1, 4), (5, 7), (8, 9)]
```

## Критерий важен

```python
intervals = [(0, 10), (1, 2), (3, 4), (5, 6)]

def pick(key):
    chosen = []
    for s, e in sorted(intervals, key=key):
        if all(e <= a or s >= b for a, b in chosen):
            chosen.append((s, e))
    return len(chosen)

print("by start:", pick(lambda x: x[0]))
print("by end:  ", pick(lambda x: x[1]))
```

```text
by start: 1
by end:   3
```

## Размен монет

Брать самую крупную монету работает для привычных номиналов, но не для любых.

```python
def greedy_change(amount, coins):
    used = []
    for coin in sorted(coins, reverse=True):
        while amount >= coin:
            amount -= coin
            used.append(coin)
    return used

print(greedy_change(63, [1, 5, 10, 25]))
print(greedy_change(6, [1, 3, 4]), "but [3, 3] is better")
```

```text
[25, 25, 10, 1, 1, 1]
[4, 1, 1] but [3, 3] is better
```

## Ошибки новичка

- ❌ Считать, что «очевидно лучший» критерий верен → ✅ искать контрпример.
- ❌ Проверить на одном примере → ✅ сравнить с перебором на случайных малых входах.
- ❌ Не определить, пересекаются ли соприкасающиеся отрезки → ✅ зафиксировать это явно.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Анализ сложности](../01-complexity-analysis/overview.ru.md)

## Источники

- [Python: sorted and key functions](https://docs.python.org/3/howto/sorting.html)
- [cp-algorithms: Scheduling jobs on one machine](https://cp-algorithms.com/schedules/schedule_one_machine.html)
