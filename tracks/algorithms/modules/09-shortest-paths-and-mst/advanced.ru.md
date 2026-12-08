---
title: "Кратчайшие пути и остовные деревья: продвинутая теория"
lang: ru
track: algorithms
kind: module
doc: advanced
slug: 09-shortest-paths-and-mst
part: 2
tags: [computer-science, graph, dijkstra, shortest-path, minimum-spanning-tree, union-find]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Кратчайшие пути и остовные деревья: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Беллман — Форд

`V − 1` раз релаксируем все рёбра: кратчайший путь без циклов не длиннее `V − 1` рёбер. Если после этого что-то ещё улучшается, есть отрицательный цикл.

```python
def bellman_ford(n, edges, start):
    dist = [float("inf")] * n
    dist[start] = 0
    for _ in range(n - 1):
        for a, b, w in edges:
            if dist[a] + w < dist[b]:
                dist[b] = dist[a] + w
    if any(dist[a] + w < dist[b] for a, b, w in edges):
        return None                            # a negative cycle is reachable
    return dist

print(bellman_ford(3, [(0, 1, 4), (0, 2, 5), (2, 1, -3)], 0))
print(bellman_ford(3, [(0, 1, 1), (1, 2, -2), (2, 1, 1)], 0))
```

```text
[0, 2, 5]
None
```

## Флойд — Уоршелл

Все пары за `O(V³)`: после шага `k` известны кратчайшие пути через вершины `0..k`.

```python
INF = float("inf")
d = [[0, 3, INF, 7],
     [8, 0, 2, INF],
     [5, INF, 0, 1],
     [2, INF, INF, 0]]
n = len(d)
for k in range(n):                             # the intermediate vertex is the outer loop
    for i in range(n):
        for j in range(n):
            d[i][j] = min(d[i][j], d[i][k] + d[k][j])
for row in d:
    print(row)
```

```text
[0, 3, 5, 6]
[5, 0, 2, 3]
[3, 6, 0, 1]
[2, 5, 7, 0]
```

## A*

К пройденному расстоянию добавляется оценка остатка. Если оценка не завышает (допустимая) и согласованная, ответ точный, а вершин просматривается меньше.

```python
import heapq

grid = ["..........",
        ".########.",
        ".#......#.",
        ".#.####.#.",
        "...#....#."]
cells = {(r, c) for r, row in enumerate(grid) for c, ch in enumerate(row) if ch == "."}

def search(start, goal, heuristic):
    heap, best, expanded = [(heuristic(start), 0, start)], {start: 0}, 0
    while heap:
        _, d, (r, c) = heapq.heappop(heap)
        if (r, c) == goal:
            return d, expanded
        if d > best[r, c]:
            continue
        expanded += 1
        for p in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if p in cells and d + 1 < best.get(p, 10**9):
                best[p] = d + 1
                heapq.heappush(heap, (d + 1 + heuristic(p), d + 1, p))

goal = (0, 9)
plain = search((4, 0), goal, lambda p: 0)
smart = search((4, 0), goal, lambda p: abs(p[0] - goal[0]) + abs(p[1] - goal[1]))
print(plain[0] == smart[0], smart[1] < plain[1])
```

```text
True True
```

## Краскал и система непересекающихся множеств

Берём рёбра по возрастанию веса и пропускаем те, что замкнули бы цикл.

```python
class DisjointSet:
    def __init__(self, n):
        self.parent, self.size = list(range(n)), [1] * n

    def find(self, x):
        while self.parent[x] != x:
            self.parent[x] = self.parent[self.parent[x]]     # path halving
            x = self.parent[x]
        return x

    def union(self, a, b):
        a, b = self.find(a), self.find(b)
        if a == b:
            return False
        if self.size[a] < self.size[b]:
            a, b = b, a
        self.parent[b] = a
        self.size[a] += self.size[b]
        return True

def kruskal(n, edges):
    sets = DisjointSet(n)
    return [(a, b, w) for a, b, w in sorted(edges, key=lambda e: e[2]) if sets.union(a, b)]

edges = [(0, 1, 4), (0, 2, 1), (1, 2, 2), (1, 3, 5), (2, 3, 8)]
tree = kruskal(4, edges)
print(tree, sum(w for *_, w in tree))
```

```text
[(0, 2, 1), (1, 2, 2), (1, 3, 5)] 8
```

## Прим

Растим одно дерево, каждый раз присоединяя самую дешёвую внешнюю вершину.

```python
import heapq

def prim(graph, start):
    seen, heap, total = {start}, [(w, t) for t, w in graph[start].items()], 0
    heapq.heapify(heap)
    while heap:
        w, node = heapq.heappop(heap)
        if node in seen:
            continue
        seen.add(node)
        total += w
        for t, weight in graph[node].items():
            if t not in seen:
                heapq.heappush(heap, (weight, t))
    return total

graph = {0: {1: 4, 2: 1}, 1: {0: 4, 2: 2, 3: 5}, 2: {0: 1, 1: 2, 3: 8}, 3: {1: 5, 2: 8}}
print(prim(graph, 0))
```

```text
8
```

## Лучшие практики

- Для одной цели останавливать Дейкстру, когда она извлечена из кучи.
- Веса-деньги и расстояния хранить целыми числами, где возможно.
- Проверять алгоритм на графе с недостижимыми вершинами.

## Частые ошибки

- ❌ Завышающая эвристика в A* → ✅ путь может оказаться неоптимальным.
- ❌ Прибавить константу ко всем весам, чтобы убрать отрицательные → ✅ это штрафует длинные пути и меняет ответ.

## Сравнение с другими треками

Протоколы маршрутизации используют те же идеи: OSPF считает пути по Дейкстре, дистанционно-векторные протоколы вроде RIP — по Беллману — Форду.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Компьютерные сети](../../../networks/overview.ru.md)

## Источники

- [cp-algorithms: Bellman-Ford](https://cp-algorithms.com/graph/bellman_ford.html)
- [cp-algorithms: Floyd-Warshall](https://cp-algorithms.com/graph/all-pair-shortest-path-floyd-warshall.html)
- [cp-algorithms: Kruskal with DSU](https://cp-algorithms.com/graph/mst_kruskal_with_dsu.html)
- [cp-algorithms: Prim](https://cp-algorithms.com/graph/mst_prim.html)
