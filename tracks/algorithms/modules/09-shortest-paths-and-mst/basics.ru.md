---
title: "Кратчайшие пути и остовные деревья: базовая теория"
lang: ru
track: algorithms
kind: module
doc: basics
slug: 09-shortest-paths-and-mst
part: 2
tags: [computer-science, graph, dijkstra, shortest-path, minimum-spanning-tree, union-find]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Кратчайшие пути и остовные деревья: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [графы](../08-graphs/basics.ru.md), [кучи](../07-heaps-and-priority-queues/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Путь из двух коротких дорог может быть выгоднее одной длинной. BFS считает рёбра, а не длины, и здесь ошибается.

## Алгоритм Дейкстры

Всегда продолжаем из самой близкой ещё не обработанной вершины. Её расстояние уже окончательно: другой путь шёл бы через более далёкие вершины и не мог бы стать короче.

```python
import heapq

graph = {"A": {"B": 4, "C": 1}, "B": {"D": 1}, "C": {"B": 2, "D": 5}, "D": {}}

def dijkstra(start):
    dist, heap = {start: 0}, [(0, start)]
    while heap:
        d, node = heapq.heappop(heap)
        if d > dist[node]:                     # stale entry
            continue
        for next_node, weight in graph[node].items():
            new = d + weight
            if new < dist.get(next_node, float("inf")):
                dist[next_node] = new
                heapq.heappush(heap, (new, next_node))
    return dist

print(dijkstra("A"))
```

```text
{'A': 0, 'B': 3, 'C': 1, 'D': 4}
```

## Сам путь

Кроме расстояния нужно помнить маршрут — или предка каждой вершины.

```python
import heapq

def path(graph, start, goal):
    heap, seen = [(0, start, [start])], set()
    while heap:
        cost, node, route = heapq.heappop(heap)
        if node == goal:
            return cost, route
        if node in seen:
            continue
        seen.add(node)
        for t, w in graph[node].items():
            if t not in seen:
                heapq.heappush(heap, (cost + w, t, route + [t]))

graph = {"A": {"B": 4, "C": 1}, "B": {"D": 1}, "C": {"B": 2, "D": 5}, "D": {}}
print(path(graph, "A", "D"))
```

```text
(4, ['A', 'C', 'B', 'D'])
```

Копировать маршрут в каждой записи удобно для маленьких графов; для больших храните предков.

## Ошибки новичка

- ❌ Не пропускать устаревшие записи кучи → ✅ проверять `d > dist[node]`.
- ❌ Дейкстра с отрицательными весами → ✅ Беллман — Форд.
- ❌ Считать путь по остовному дереву кратчайшим → ✅ это разные задачи.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Очереди с приоритетом](../07-heaps-and-priority-queues/overview.ru.md)

## Источники

- [cp-algorithms: Dijkstra](https://cp-algorithms.com/graph/dijkstra.html)
- [Python: heapq](https://docs.python.org/3/library/heapq.html)
