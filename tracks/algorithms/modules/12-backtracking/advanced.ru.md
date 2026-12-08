---
title: "Перебор с возвратом: продвинутая теория"
lang: ru
track: algorithms
kind: module
doc: advanced
slug: 12-backtracking
part: 2
tags: [computer-science, backtracking, branch-and-bound, combinatorics]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Перебор с возвратом: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Отсечения: восемь ферзей

Ставим по ферзю в ряд и сразу отбрасываем занятые столбцы и диагонали. Просмотрено около двух тысяч узлов вместо миллионов расстановок.

```python
def queens(n):
    columns, down, up = set(), set(), set()
    count = nodes = 0
    def place(row):
        nonlocal count, nodes
        if row == n:
            count += 1
            return
        for c in range(n):
            if c in columns or row - c in down or row + c in up:
                continue                       # prune the whole branch at once
            nodes += 1
            columns.add(c); down.add(row - c); up.add(row + c)
            place(row + 1)
            columns.remove(c); down.remove(row - c); up.remove(row + c)
    place(0)
    return count, nodes

print(queens(8), 8**8)
```

```text
(92, 2056) 16777216
```

## Повторы и ранний выход

Сортировка позволяет и пропускать одинаковые значения на одном уровне, и прерывать цикл.

```python
def combination_sum(numbers, target):
    numbers = sorted(numbers)
    result, current = [], []
    def go(start, left):
        if left == 0:
            result.append(current.copy())
            return
        for i in range(start, len(numbers)):
            if numbers[i] > left:              # sorted: the rest are too big as well
                break
            if i > start and numbers[i] == numbers[i - 1]:
                continue                       # same value at the same depth: duplicate
            current.append(numbers[i])
            go(i + 1, left - numbers[i])
            current.pop()
    go(0, target)
    return result

print(combination_sum([10, 1, 2, 7, 6, 1, 5], 8))
```

```text
[[1, 1, 6], [1, 2, 5], [1, 7], [2, 6]]
```

## Ветви и границы

Для оптимизации считают оптимистичную оценку ветви; если она не лучше найденного, ветвь не нужна.

```python
def best_knapsack(capacity, items):
    items = sorted(items, key=lambda i: i[0] / i[1], reverse=True)
    best = 0
    def bound(i, room, value):                 # optimistic estimate: fractions allowed
        for v, w in items[i:]:
            if w > room:
                return value + v * room / w
            room, value = room - w, value + v
        return value
    def go(i, room, value):
        nonlocal best
        best = max(best, value)
        if i == len(items) or bound(i, room, value) <= best:
            return
        v, w = items[i]
        if w <= room:
            go(i + 1, room - w, value + v)
        go(i + 1, room, value)
    go(0, capacity, 0)
    return best

print(best_knapsack(50, [(60, 10), (100, 20), (120, 30)]))
```

```text
220
```

## Ленивое перечисление

Генератор выдаёт решения по одному: из `2⁴⁰` подмножеств можно взять первое подходящее.

```python
def subsets_lazy(items):
    if not items:
        yield []
        return
    for rest in subsets_lazy(items[1:]):
        yield rest
        yield [items[0]] + rest

for s in subsets_lazy(list(range(40))):
    if len(s) == 2:
        print(s)
        break
```

```text
[0, 1]
```

## Лучшие практики

- Поддерживать множества занятых ресурсов вместо повторных проверок всей доски.
- Начинать с самых стеснённых переменных.
- Использовать симметрии, чтобы не искать одно и то же дважды.

## Частые ошибки

- ❌ Копировать всё состояние на каждом шаге → ✅ изменять и откатывать.
- ❌ Собирать все решения, когда нужно одно → ✅ вернуть `True` и остановиться.

## Сравнение с другими треками

SAT-решатели и решатели ограничений — промышленное развитие этого метода с обучением на тупиках.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Что делать с трудными задачами](../../../theory-of-computation/overview.ru.md)

## Источники

- [Python: itertools.permutations](https://docs.python.org/3/library/itertools.html#itertools.permutations)
- [Python: Generators](https://docs.python.org/3/howto/functional.html#generators)
