---
title: "Graphs and traversals: basics"
lang: en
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

# Graphs and traversals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [stacks and queues](../03-stacks-queues-hash-tables/basics.en.md) · **Time:** ~1 h

## Why it matters

The questions "can I get there", "what depends on what", "how many steps at least" are questions about a graph.

## Representations

| Representation | Memory | Edge test | Neighbours |
|---|---|---|---|
| adjacency list | `O(V + E)` | `O(degree)` | fast |
| adjacency matrix | `O(V²)` | `O(1)` | `O(V)` |
| edge list | `O(E)` | `O(E)` | `O(E)` |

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

## Breadth-first search

Vertices are visited in layers by distance from the start, so the first visit is via a shortest path. A queue is needed.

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

## Depth-first search and components

DFS follows a path to its end and returns. Starting a traversal from every unvisited vertex finds the connected components.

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

## Beginner mistakes

- ❌ Not marking visited vertices → ✅ in a graph with a cycle the traversal never ends.
- ❌ `list.pop(0)` in BFS → ✅ `deque.popleft()` in `O(1)`.
- ❌ Adding an edge one way in an undirected graph → ✅ both ways.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Trees are a special case of graphs](../06-trees/overview.en.md)

## Sources

- [Python: collections.deque](https://docs.python.org/3/library/collections.html#collections.deque)
- [cp-algorithms: Breadth-first search](https://cp-algorithms.com/graph/breadth-first-search.html)
- [cp-algorithms: Depth-first search](https://cp-algorithms.com/graph/depth-first-search.html)
