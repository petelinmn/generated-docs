---
title: "Графы и обходы"
lang: ru
track: algorithms
kind: module
doc: overview
slug: 08-graphs
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, graph, bfs, dfs, topological-sort]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Графы и обходы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Граф — вершины и связи между ними. Сети, зависимости пакетов, маршруты, социальные связи, состояния игры — всё это графы. Два базовых обхода, в ширину (BFS) и в глубину (DFS), решают большинство задач за время, пропорциональное размеру графа.

## Ключевые идеи

- Список смежности — представление по умолчанию.
- BFS находит кратчайший путь в невзвешенном графе.
- DFS раскрывает структуру: компоненты, циклы, порядок.
- Топологическая сортировка существует только без циклов.
- Множество посещённых вершин защищает от зацикливания.
- Обход стоит `O(V + E)`.

## Минимальный пример

```python
from collections import deque

graph = {"A": ["B", "C"], "B": ["A", "D"], "C": ["A", "D"], "D": ["B", "C", "E"], "E": ["D"]}

def distances(start):
    dist = {start: 0}
    queue = deque([start])
    while queue:
        node = queue.popleft()
        for next_node in graph[node]:
            if next_node not in dist:           # mark when enqueued, not when dequeued
                dist[next_node] = dist[node] + 1
                queue.append(next_node)
    return dist

print(distances("A"))
```

```text
{'A': 0, 'B': 1, 'C': 1, 'D': 2, 'E': 3}
```

## Когда применять, а когда нет

- ✅ Объекты и связи между ними, достижимость, порядок зависимостей.
- ✅ Поиск минимального числа шагов.
- ❌ У связей есть стоимость: нужны [взвешенные алгоритмы](../09-shortest-paths-and-mst/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | представления, BFS, DFS, компоненты |
| [2. Продвинутая теория](advanced.ru.md) | топологический порядок, циклы, двудольность, поиск на сетке |
| [3. Экспертная теория](expert.ru.md) | сильные компоненты, мосты, подвохи, собеседования |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn algorithms 08-graphs level 5` |
| 6. Тесты | ещё не создан — `/learn algorithms 08-graphs level 6` |

## Связанные материалы

- Пререквизиты: [03 · Стеки, очереди и хеш-таблицы](../03-stacks-queues-hash-tables/overview.ru.md), [04 · Рекурсия](../04-recursion-and-binary-search/overview.ru.md)
- Дальше: [09 · Кратчайшие пути и остовные деревья](../09-shortest-paths-and-mst/overview.ru.md)
- Математика графов: [теория графов](../../../theory-of-computation/modules/04-graph-theory/overview.ru.md)
