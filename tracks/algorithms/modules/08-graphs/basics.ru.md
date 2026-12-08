---
title: "Графы и обходы: базовая теория"
lang: ru
track: algorithms
kind: module
doc: basics
slug: 08-graphs
part: 2
tags: [computer-science, graph, bfs, dfs, topological-sort]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Графы и обходы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [стеки и очереди](../03-stacks-queues-hash-tables/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Вопросы «можно ли добраться», «что зависит от чего», «сколько шагов минимум» — это вопросы о графе.

## Представления

| Представление | Память | Есть ли ребро | Соседи |
|---|---|---|---|
| список смежности | `O(V + E)` | `O(степень)` | быстро |
| матрица смежности | `O(V²)` | `O(1)` | `O(V)` |
| список рёбер | `O(E)` | `O(E)` | `O(E)` |

```python
from collections import defaultdict

edges = [(0, 1), (0, 2), (1, 2), (3, 4)]
graph = defaultdict(list)
for a, b in edges:                      # undirected: store both directions
    graph[a].append(b)
    graph[b].append(a)

print(dict(graph))
```

```text
{0: [1, 2], 1: [0, 2], 2: [0, 1], 3: [4], 4: [3]}
```

## Обход в ширину

Вершины обходятся слоями по расстоянию от старта, поэтому первое посещение — по кратчайшему пути. Нужна очередь.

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

## Обход в глубину и компоненты

DFS идёт по пути до конца и возвращается. Запуская обход из каждой непосещённой вершины, находят компоненты связности.

```python
graph = {0: [1, 2], 1: [0, 2], 2: [0, 1], 3: [4], 4: [3], 5: []}

def components(graph):
    seen, result = set(), []
    for start in graph:
        if start in seen:
            continue
        stack, group = [start], []
        seen.add(start)
        while stack:
            node = stack.pop()
            group.append(node)
            for next_node in graph[node]:
                if next_node not in seen:
                    seen.add(next_node)
                    stack.append(next_node)
        result.append(sorted(group))
    return result

print(components(graph))
```

```text
[[0, 1, 2], [3, 4], [5]]
```

## Ошибки новичка

- ❌ Не отмечать посещённые → ✅ в графе с циклом обход не закончится.
- ❌ `list.pop(0)` в BFS → ✅ `deque.popleft()` за `O(1)`.
- ❌ В неориентированном графе добавить ребро в одну сторону → ✅ в обе.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Деревья — частный случай графа](../06-trees/overview.ru.md)

## Источники

- [Python: collections.deque](https://docs.python.org/3/library/collections.html#collections.deque)
- [cp-algorithms: Breadth-first search](https://cp-algorithms.com/graph/breadth-first-search.html)
- [cp-algorithms: Depth-first search](https://cp-algorithms.com/graph/depth-first-search.html)
