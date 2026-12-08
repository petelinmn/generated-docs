---
title: "Кучи и очереди с приоритетом: продвинутая теория"
lang: ru
track: algorithms
kind: module
doc: advanced
slug: 07-heaps-and-priority-queues
part: 2
tags: [computer-science, data-structures, heap, priority-queue]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Кучи и очереди с приоритетом: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Top-k за O(n log k)

Держим кучу из `k` лучших; на вершине — худший из них, его и вытесняем. Памяти нужно `O(k)`.

```python
import heapq

def largest(stream, k):
    heap = []                            # min-heap of the k best seen so far
    for x in stream:
        if len(heap) < k:
            heapq.heappush(heap, x)
        elif x > heap[0]:
            heapq.heapreplace(heap, x)
    return sorted(heap, reverse=True)

print(largest(iter([12, 5, 40, 7, 33, 2, 19]), 3))
print(heapq.nlargest(3, [12, 5, 40, 7, 33, 2, 19]))
```

```text
[40, 33, 19]
[40, 33, 19]
```

## Слияние отсортированных потоков

`heapq.merge` ленив: в куче по одному элементу от каждого источника, сложность `O(n log k)`.

```python
import heapq

logs = [[1, 4, 9], [2, 3, 10], [5, 6]]
print(list(heapq.merge(*logs)))
```

```text
[1, 2, 3, 4, 5, 6, 9, 10]
```

## Медиана потока

Нижняя половина — в куче по максимуму, верхняя — по минимуму; размеры отличаются не больше чем на один.

```python
import heapq

class Median:
    def __init__(self):
        self.low, self.high = [], []     # max-heap of the lower half, min-heap of the upper

    def add(self, x):
        heapq.heappush_max(self.low, x)
        heapq.heappush(self.high, heapq.heappop_max(self.low))
        if len(self.high) > len(self.low):
            heapq.heappush_max(self.low, heapq.heappop(self.high))

    def value(self):
        if len(self.low) > len(self.high):
            return self.low[0]
        return (self.low[0] + self.high[0]) / 2

m = Median()
out = []
for x in [5, 2, 8, 1, 9]:
    m.add(x)
    out.append(m.value())
print(out)
```

```text
[5, 3.5, 5, 3.5, 5]
```

## Изменение приоритета

`heapq` не умеет искать элемент. Обычный приём — отложенное удаление.

```python
import heapq

heap, current = [], {}

def schedule(job, time):
    current[job] = time
    heapq.heappush(heap, (time, job))     # the old entry stays in the heap

def pop():
    while heap:
        time, job = heapq.heappop(heap)
        if current.get(job) == time:      # skip stale entries
            del current[job]
            return job, time

schedule("a", 10)
schedule("b", 20)
schedule("a", 30)
print(pop(), pop(), pop())
```

```text
('b', 20) ('a', 30) None
```

## Лучшие практики

- Для `k`, близкого к `n`, проще `sorted`; для `k = 1` — `min` и `max`.
- Готовый набор данных превращать в кучу через `heapify`, а не поштучными вставками.
- Между потоками использовать `queue.PriorityQueue`, внутри asyncio — `asyncio.PriorityQueue`.

## Частые ошибки

- ❌ При отложенном удалении куча растёт без предела → ✅ перестраивать, когда мусора больше половины.
- ❌ Куча всех элементов ради top-10 → ✅ куча размера 10.

## Сравнение с другими треками

В .NET есть `PriorityQueue<TElement, TPriority>`: это куча по минимуму, и порядок равных приоритетов в ней не гарантирован.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Кратчайшие пути](../09-shortest-paths-and-mst/overview.ru.md)

## Источники

- [Python: heapq](https://docs.python.org/3/library/heapq.html)
- [Python: queue.PriorityQueue](https://docs.python.org/3/library/queue.html#queue.PriorityQueue)
- [.NET: `PriorityQueue<TElement,TPriority>`](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.priorityqueue-2)
