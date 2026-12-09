---
title: "Graphs and traversals"
lang: en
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

# Graphs and traversals

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A graph is vertices and the links between them. Networks, package dependencies, routes, social ties, game states are all graphs. The two basic traversals, breadth-first (BFS) and depth-first (DFS), solve most problems in time proportional to the size of the graph.

## Key ideas

- An adjacency list is the default representation.
- BFS finds the shortest path in an unweighted graph.
- DFS reveals structure: components, cycles, order.
- A topological order exists only without cycles.
- A set of visited vertices prevents looping.
- A traversal costs `O(V + E)`.

## Minimal example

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

## When to use and when not

- ✅ Objects and links between them, reachability, dependency order.
- ✅ Finding the minimum number of steps.
- ❌ Links have costs: you need [weighted algorithms](../09-shortest-paths-and-mst/overview.en.md).

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | representations, BFS, DFS, components |
| [2. Advanced](advanced.en.md) | topological order, cycles, bipartiteness, grid search |
| [3. Expert](expert.en.md) | strong components, bridges, gotchas, interviews |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn algorithms 08-graphs level 5` |
| 6. Tests | not generated yet — `/learn algorithms 08-graphs level 6` |

## Related materials

- Prerequisites: [03 · Stacks, queues and hash tables](../03-stacks-queues-hash-tables/overview.en.md), [04 · Recursion](../04-recursion-and-binary-search/overview.en.md)
- Next: [09 · Shortest paths and spanning trees](../09-shortest-paths-and-mst/overview.en.md)
- Graph mathematics: [graph theory](../../../theory-of-computation/modules/04-graph-theory/overview.en.md)
