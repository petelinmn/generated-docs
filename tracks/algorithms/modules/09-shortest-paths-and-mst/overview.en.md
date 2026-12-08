---
title: "Shortest paths and spanning trees"
lang: en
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

# Shortest paths and spanning trees

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

When edges have weights — distance, time, price — breadth-first search is not enough. Shortest paths are found by the Dijkstra, Bellman-Ford, Floyd-Warshall and A* algorithms. A different problem — connecting all vertices as cheaply as possible — is the minimum spanning tree.

## Key ideas

- Edge relaxation: found a shorter path, update the distance.
- Dijkstra is fast but requires non-negative weights.
- Bellman-Ford tolerates negative weights and detects negative cycles.
- A* steers the search to the goal with a heuristic.
- A spanning tree is not the same as shortest paths.
- A disjoint set union quickly answers "are they connected".

## Minimal example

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

## When to use and when not

- ✅ Routes, network latency, transition costs.
- ✅ Laying a minimum-cost network, clustering.
- ❌ All weights are equal: [BFS](../08-graphs/overview.en.md) is enough.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | Dijkstra and path reconstruction |
| [2. Advanced](advanced.en.md) | Bellman-Ford, Floyd-Warshall, A*, spanning trees |
| [3. Expert](expert.en.md) | why the algorithms are correct, gotchas, interviews |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn algorithms 09-shortest-paths-and-mst level 5` |
| 6. Tests | not generated yet — `/learn algorithms 09-shortest-paths-and-mst level 6` |

## Related materials

- Prerequisites: [07 · Heaps](../07-heaps-and-priority-queues/overview.en.md), [08 · Graphs](../08-graphs/overview.en.md)
- Next: [10 · Greedy algorithms](../10-greedy/overview.en.md)
- Routing in networks: [computer networks](../../../networks/overview.en.md)
