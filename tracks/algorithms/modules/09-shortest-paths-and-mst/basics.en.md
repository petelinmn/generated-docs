---
title: "Shortest paths and spanning trees: basics"
lang: en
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

# Shortest paths and spanning trees: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [graphs](../08-graphs/basics.en.md), [heaps](../07-heaps-and-priority-queues/basics.en.md) · **Time:** ~1 h

## Why it matters

A route of two short roads may beat one long road. BFS counts edges, not lengths, and gets this wrong.

## Dijkstra's algorithm

Always continue from the closest unprocessed vertex. Its distance is final: any other path would go through farther vertices and could not become shorter.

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

## The path itself

Besides the distance, remember the route — or the parent of every vertex.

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

Copying the route in every entry is handy for small graphs; for large ones store parents.

## Beginner mistakes

- ❌ Not skipping stale heap entries → ✅ check `d > dist[node]`.
- ❌ Dijkstra with negative weights → ✅ Bellman-Ford.
- ❌ Treating a path in a spanning tree as shortest → ✅ these are different problems.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Priority queues](../07-heaps-and-priority-queues/overview.en.md)

## Sources

- [cp-algorithms: Dijkstra](https://cp-algorithms.com/graph/dijkstra.html)
- [Python: heapq](https://docs.python.org/3/library/heapq.html)
