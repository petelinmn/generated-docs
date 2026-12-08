---
title: "Graphs and traversals: advanced"
lang: en
track: algorithms
kind: module
doc: advanced
slug: 08-graphs
part: 2
tags: [computer-science, graph, bfs, dfs, topological-sort]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Graphs and traversals: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Searching a grid

The graph need not be stored: a cell's neighbours are computed on the fly.

```python
from collections import deque

grid = ["S.#.",
        ".##.",
        "....",
        "#.#E"]

def shortest(grid):
    cells = {(r, c): ch for r, row in enumerate(grid) for c, ch in enumerate(row) if ch != "#"}
    start = next(p for p, ch in cells.items() if ch == "S")
    queue, steps = deque([start]), {start: 0}
    while queue:
        r, c = queue.popleft()
        if cells[r, c] == "E":
            return steps[r, c]
        for p in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if p in cells and p not in steps:
                steps[p] = steps[r, c] + 1
                queue.append(p)

print(shortest(grid))
```

```text
6
```

## Topological sort

An order in which every vertex follows its dependencies. The standard library has `graphlib`; the dictionary values are predecessors.

```python
from graphlib import CycleError, TopologicalSorter

deps = {"deploy": {"test", "build"}, "test": {"build"}, "build": {"fetch"}}
print(list(TopologicalSorter(deps).static_order()))

try:
    list(TopologicalSorter({"a": {"b"}, "b": {"a"}}).static_order())
except CycleError:
    print("cycle")
```

```text
['fetch', 'build', 'test', 'deploy']
cycle
```

## Kahn's algorithm

Take vertices with no incoming edges and remove them. If vertices remain, there is a cycle. Here the values are successors, the other way round.

```python
from collections import deque

def topological(graph):
    incoming = {node: 0 for node in graph}
    for targets in graph.values():
        for t in targets:
            incoming[t] += 1
    queue = deque(n for n, k in incoming.items() if k == 0)
    order = []
    while queue:
        node = queue.popleft()
        order.append(node)
        for t in graph[node]:
            incoming[t] -= 1
            if incoming[t] == 0:
                queue.append(t)
    return order if len(order) == len(graph) else None      # None means a cycle

print(topological({"fetch": ["build"], "build": ["test", "deploy"], "test": ["deploy"], "deploy": []}))
print(topological({"a": ["b"], "b": ["a"]}))
```

```text
['fetch', 'build', 'test', 'deploy']
None
```

## Cycle detection with three colours

An edge into a vertex on the current path means a cycle; an edge into a finished one does not.

```python
def has_cycle(graph):
    state = {}                                  # 1 = on the current path, 2 = finished
    def visit(node):
        state[node] = 1
        for t in graph[node]:
            if state.get(t) == 1 or (t not in state and visit(t)):
                return True
        state[node] = 2
        return False
    return any(node not in state and visit(node) for node in graph)

print(has_cycle({1: [2, 3], 2: [3], 3: []}), has_cycle({1: [2], 2: [3], 3: [1]}))
```

```text
False True
```

## Bipartiteness

A graph is bipartite if vertices can be two-coloured with no same-colour edges — that is, there are no odd cycles.

```python
def two_coloring(graph):
    color = {}
    for start in graph:
        if start in color:
            continue
        color[start], stack = 0, [start]
        while stack:
            node = stack.pop()
            for t in graph[node]:
                if t not in color:
                    color[t] = 1 - color[node]
                    stack.append(t)
                elif color[t] == color[node]:
                    return None
    return color

square = {0: [1, 3], 1: [0, 2], 2: [1, 3], 3: [2, 0]}
triangle = {0: [1, 2], 1: [0, 2], 2: [0, 1]}
print(two_coloring(square) is not None, two_coloring(triangle) is not None)
```

```text
True False
```

## Best practices

- Write DFS iteratively for deep graphs.
- Agree explicitly on what a dependency edge means: "depends on" or "is needed by".
- Add vertices without outgoing edges to the dictionary too.

## Common mistakes

- ❌ Treating a repeated vertex in a directed graph as a cycle → ✅ only if it is on the current path.
- ❌ BFS for paths with different weights → ✅ Dijkstra.

## Comparison with other tracks

Topological order is used by [CI/CD](../../../cicd/overview.en.md): jobs with `needs` form a directed acyclic graph.

## Related materials

- Next: [expert theory](expert.en.md)
- [Shortest paths](../09-shortest-paths-and-mst/overview.en.md)

## Sources

- [Python: graphlib](https://docs.python.org/3/library/graphlib.html)
- [cp-algorithms: Topological sorting](https://cp-algorithms.com/graph/topological-sort.html)
- [cp-algorithms: Bipartite check](https://cp-algorithms.com/graph/bipartite-check.html)
