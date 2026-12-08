---
title: "Кучи и очереди с приоритетом: базовая теория"
lang: ru
track: algorithms
kind: module
doc: basics
slug: 07-heaps-and-priority-queues
part: 2
tags: [computer-science, data-structures, heap, priority-queue]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Кучи и очереди с приоритетом: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [массивы](../02-arrays-and-linked-lists/basics.ru.md), [деревья](../06-trees/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Сортированный список даёт минимум сразу, но вставка стоит `O(n)`. Куча держит только частичный порядок и поэтому быстрее.

## Куча в массиве

Дети элемента `i` лежат в позициях `2i + 1` и `2i + 2`, родитель — в `(i - 1) // 2`. Указатели не нужны.

```python
import heapq

data = [9, 4, 7, 1, 8, 2]
heapq.heapify(data)
print(data)
print(all(data[(i - 1) // 2] <= data[i] for i in range(1, len(data))))
```

```text
[1, 4, 2, 9, 8, 7]
True
```

## Очередь с приоритетом

`heapq` работает с обычным списком и по умолчанию это куча по минимуму. Кортеж `(приоритет, значение)` задаёт порядок.

```python
import heapq

tasks = []
for priority, name in [(3, "docs"), (1, "outage"), (2, "review")]:
    heapq.heappush(tasks, (priority, name))

print(tasks[0])
print([heapq.heappop(tasks)[1] for _ in range(len(tasks))])
```

```text
(1, 'outage')
['outage', 'review', 'docs']
```

## Куча по максимуму

С Python 3.14 в `heapq` есть функции с суффиксом `_max`. В более старых версиях кладут отрицательные числа.

```python
import heapq

data = [5, 1, 9, 3]
heapq.heapify_max(data)                 # Python 3.14+
heapq.heappush_max(data, 7)
print([heapq.heappop_max(data) for _ in range(len(data))])
```

```text
[9, 7, 5, 3, 1]
```

## Ошибки новичка

- ❌ Ожидать, что список-куча отсортирован → ✅ гарантирован только минимум в `heap[0]`.
- ❌ `heap.append(x)` напрямую → ✅ `heappush`.
- ❌ Смешивать функции для min- и max-кучи на одном списке → ✅ один вид на список.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Стеки и очереди](../03-stacks-queues-hash-tables/overview.ru.md)

## Источники

- [Python: heapq](https://docs.python.org/3/library/heapq.html)
