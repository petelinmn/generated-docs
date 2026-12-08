---
title: "Упражнения: кучи и очереди с приоритетом"
lang: ru
track: algorithms
kind: module
doc: exercises
slug: 07-heaps-and-priority-queues
part: 2
tags: [computer-science, data-structures, heap, priority-queue]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: кучи и очереди с приоритетом

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Соединить верёвки

**Задача:** соединить верёвки в одну; цена соединения равна сумме длин. Найди минимальную цену.

**Ожидаемый результат:**

```text
29
```

<details><summary>Подсказка</summary>

Всегда соединяй две самые короткие.

</details>

<details><summary>Решение</summary>

```python
import heapq

def ropes(lengths):
    heap = list(lengths)
    heapq.heapify(heap)
    cost = 0
    while len(heap) > 1:
        joined = heapq.heappop(heap) + heapq.heappop(heap)
        cost += joined
        heapq.heappush(heap, joined)
    return cost

print(ropes([4, 3, 2, 6]))
```

```text
29
```

Тот же жадный выбор лежит в основе [кодов Хаффмана](../10-greedy/overview.ru.md).

</details>

## 2. 🟡 Ближайшие точки

**Задача:** верни `k` ближайших к началу координат точек.

**Ожидаемый результат:**

```text
[(1, 1), (3, 3)]
```

<details><summary>Подсказка</summary>

Куча по максимуму размера `k`.

</details>

<details><summary>Решение</summary>

```python
import heapq

def closest(points, k):
    heap = []                                      # max-heap by distance, size k
    for x, y in points:
        item = (x * x + y * y, (x, y))
        if len(heap) < k:
            heapq.heappush_max(heap, item)
        elif item < heap[0]:
            heapq.heapreplace_max(heap, item)
    return [point for _, point in sorted(heap)]

print(closest([(3, 3), (5, -1), (-2, 4), (1, 1)], 2))
```

```text
[(1, 1), (3, 3)]
```

Квадрат расстояния достаточен для сравнения: корень не нужен.

</details>

## 3. 🔴 Сколько нужно переговорок

**Задача:** найди минимальное число комнат для встреч `(начало, конец)`.

**Ожидаемый результат:**

```text
2 1
```

<details><summary>Подсказка</summary>

Сортируй по началу, в куче держи времена окончания.

</details>

<details><summary>Решение</summary>

```python
import heapq

def rooms(meetings):
    busy = []                                      # end times of occupied rooms
    for start, end in sorted(meetings):
        if busy and busy[0] <= start:
            heapq.heapreplace(busy, end)
        else:
            heapq.heappush(busy, end)
    return len(busy)

print(rooms([(0, 30), (5, 10), (15, 20)]), rooms([(7, 10), (2, 4)]))
```

```text
2 1
```

Комната переиспользуется, если самая ранняя освободившаяся уже свободна. Сложность `O(n log n)`.

</details>
