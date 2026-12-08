---
title: "Кратчайшие пути и остовные деревья"
lang: ru
track: algorithms
kind: module
doc: overview
slug: 09-shortest-paths-and-mst
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, graph, dijkstra, shortest-path, minimum-spanning-tree, union-find]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Кратчайшие пути и остовные деревья

🌐 **Русский** · [English](overview.en.md)

## Коротко

Когда у рёбер есть веса — расстояние, время, цена, — обхода в ширину недостаточно. Кратчайшие пути ищут алгоритмами Дейкстры, Беллмана — Форда, Флойда — Уоршелла и A*. Другая задача — соединить все вершины как можно дешевле — это минимальное остовное дерево.

## Ключевые идеи

- Релаксация ребра: нашли путь короче — обновили расстояние.
- Дейкстра быстр, но требует неотрицательных весов.
- Беллман — Форд терпит отрицательные веса и находит отрицательные циклы.
- A* направляет поиск к цели эвристикой.
- Остовное дерево — не то же, что кратчайшие пути.
- Система непересекающихся множеств быстро отвечает «связаны ли».

## Минимальный пример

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

## Когда применять, а когда нет

- ✅ Маршруты, задержки в сети, стоимость переходов.
- ✅ Прокладка сети минимальной стоимости, кластеризация.
- ❌ Все веса равны: достаточно [BFS](../08-graphs/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | Дейкстра и восстановление пути |
| [2. Продвинутая теория](advanced.ru.md) | Беллман — Форд, Флойд — Уоршелл, A*, остовные деревья |
| [3. Экспертная теория](expert.ru.md) | почему алгоритмы верны, подвохи, собеседования |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn algorithms 09-shortest-paths-and-mst level 5` |
| 6. Тесты | ещё не создан — `/learn algorithms 09-shortest-paths-and-mst level 6` |

## Связанные материалы

- Пререквизиты: [07 · Кучи](../07-heaps-and-priority-queues/overview.ru.md), [08 · Графы](../08-graphs/overview.ru.md)
- Дальше: [10 · Жадные алгоритмы](../10-greedy/overview.ru.md)
- Маршрутизация в сетях: [компьютерные сети](../../../networks/overview.ru.md)
