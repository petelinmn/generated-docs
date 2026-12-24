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
updated: 2026-12-24
---

# Shortest paths and spanning trees: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [graphs](../08-graphs/basics.en.md), [heaps](../07-heaps-and-priority-queues/basics.en.md) · **Time:** ~1 h

## What this module is about

In [module 08](../08-graphs/basics.en.md) BFS found shortest paths by number of edges. Real roads and channels have a length, cost or time on edges and "fewer edges" does not mean "shorter". The [heap](../07-heaps-and-priority-queues/basics.en.md) is used here to pick the closest vertex. By the end of the module the reader can:

- find shortest paths from one vertex with Dijkstra's algorithm and restore the route;
- explain why negative weights break the algorithm;
- build a minimum spanning tree with Kruskal's algorithm and union-find.

## The model: a navigator and laying cable

A navigator always continues from the closest unprocessed junction: its distance is already final because any other path would go through farther points. That is **Dijkstra's algorithm**; a heap provides the closest vertex. A **shortest path** is a path with the minimum sum of weights. A **spanning tree** is a set of edges connecting all vertices without cycles; a **minimum** one has the smallest sum of weights. This is a different problem: a path from one vertex versus a network for all.

```mermaid
flowchart LR
  D[Depot] -- 2 --> E[East]
  D -- 7 --> N[North]
  E -- 3 --> N
  E -- 8 --> P[Port]
  N -- 2 --> P
```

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

## A scenario: a courier route and a cable network

Two related questions: how to get from a depot to a port by the shortest way (Dijkstra's algorithm) and how to connect all offices with the cheapest set of cables (a minimum spanning tree, Kruskal's algorithm). It also shows what breaks with a negative weight.

```python
import heapq

roads = {
    "Depot": {"North": 7, "East": 2},
    "East": {"North": 3, "Port": 8},
    "North": {"Port": 2},
    "Port": {},
}

def shortest(graph, start):
    dist, parent, heap = {start: 0}, {start: None}, [(0, start)]
    while heap:
        d, node = heapq.heappop(heap)
        if d > dist[node]:
            continue                      # stale heap entry
        for nxt, w in graph[node].items():
            if d + w < dist.get(nxt, float("inf")):
                dist[nxt], parent[nxt] = d + w, node
                heapq.heappush(heap, (d + w, nxt))
    return dist, parent

def route(parent, goal):
    out = []
    while goal is not None:
        out.append(goal)
        goal = parent[goal]
    return out[::-1]

dist, parent = shortest(roads, "Depot")
print(dist["Port"], route(parent, "Port"))

# Minimum spanning tree (Kruskal): connect all offices with the cheapest cable
links = [("A", "B", 4), ("A", "C", 1), ("B", "C", 2), ("B", "D", 5), ("C", "D", 8), ("D", "E", 3)]
root = {x: x for x in "ABCDE"}

def find(x):
    while root[x] != x:
        root[x] = root[root[x]]           # path halving
        x = root[x]
    return x

chosen, total = [], 0
for a, b, w in sorted(links, key=lambda e: e[2]):
    if find(a) != find(b):                # does not close a cycle
        root[find(a)] = find(b)
        chosen.append((a, b, w))
        total += w
print(chosen, total)

# Classic Dijkstra finalises a vertex once it is popped; a negative edge breaks this
def classic(graph, start):
    dist, done, heap = {start: 0}, set(), [(0, start)]
    while heap:
        d, node = heapq.heappop(heap)
        if node in done:
            continue
        done.add(node)                    # distance is considered final
        for nxt, w in graph[node].items():
            if nxt not in done and d + w < dist.get(nxt, float("inf")):
                dist[nxt] = d + w
                heapq.heappush(heap, (d + w, nxt))
    return dist

neg = {"S": {"A": 2, "B": 3}, "A": {}, "B": {"A": -2}}
print(classic(neg, "S")["A"], "instead of 1")
```

```text
7 ['Depot', 'East', 'North', 'Port']
[('A', 'C', 1), ('B', 'C', 2), ('D', 'E', 3), ('B', 'D', 5)] 11
2 instead of 1
```

### Walkthrough

- The direct road `Depot → North → Port` costs 9 and the detour via `East` costs `2 + 3 + 2 = 7`. The `parent` dictionary stores where each vertex was reached from; `route` walks back from the goal along the parents and reverses the list. This is `O(V)` memory instead of a copy of the route in every heap entry.
- Kruskal sorts edges by weight and takes an edge if it does not close a cycle. The check is done by a **disjoint-set union** (union-find): `find` returns the representative of a group and merging two groups is one assignment. The edges `C–D` (8) and `A–B` (4) are skipped: `A`, `B` and `C` are already connected. The result is 4 edges for 5 vertices with a total cost of 11.
- A spanning tree does not give shortest paths: the tree minimises the sum of all edges and Dijkstra minimises distances from one vertex.
- Classic Dijkstra (a vertex is final once popped from the heap) with the edge `B → A` of weight `-2` returned 2 instead of 1: vertex `A` was already considered final when a cheaper path was found. The variant with the `d > dist[node]` check would survive by luck in this tiny graph, but on larger graphs it can take exponential time; there are no guarantees. The assumption "a path through farther vertices will not become shorter" holds only without negative weights; then Bellman–Ford is needed.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| the shortest path, weights non-negative | Dijkstra on a heap | BFS (ignores weights) |
| negative weights exist | Bellman–Ford | Dijkstra |
| edges without weights | BFS ([module 08](../08-graphs/basics.en.md)) | Dijkstra (slower for no reason) |
| connect all points at the minimum price | Kruskal or Prim | a set of shortest paths |
| paths between all pairs in a small graph | Floyd–Warshall | Dijkstra from every vertex if the graph is huge |

Comparison with analogues: Dijkstra runs in `O((V + E) log V)` with a heap; BFS in `O(V + E)` but only for equal weights. Routers use the related OSPF algorithm and maps use A* with a heuristic. Kruskal with edge sorting gives `O(E log E)`; Prim grows from one vertex and suits dense graphs. See the [advanced theory](advanced.en.md) and [networks](../../../networks/overview.en.md).

## Try it yourself

1. What changes in the scenario output if the `d > dist[node]` check is removed?
2. Why does a spanning tree of 5 vertices always have exactly 4 edges?
3. Why is BFS better than Dijkstra when all edge weights are equal?

<details>
<summary>Answers</summary>

1. The result stays correct but stale heap entries are processed again: extra work, noticeable on large graphs.
2. Fewer than 4 edges do not connect all vertices and 4 or more with an extra edge on 5 vertices form a cycle. A tree is a connected graph without cycles and has `V - 1` edges.
3. Both find the right answer but BFS is simpler and faster: `O(V + E)` without a heap.

</details>

## Beginner mistakes

- ❌ Not skipping stale heap entries → ✅ check `d > dist[node]`.
- ❌ Dijkstra with negative weights → ✅ Bellman-Ford.
- ❌ Treating a path in a spanning tree as shortest → ✅ these are different problems.

## Summary

- Dijkstra picks the closest unprocessed vertex whose distance is final; with a heap it is `O((V + E) log V)`.
- Stale heap entries are skipped with `d > dist[node]`; the route is restored from a parent dictionary.
- Negative weights break the assumption of the algorithm; Bellman–Ford is needed.
- A minimum spanning tree connects all vertices at the minimum sum and has `V - 1` edges; Kruskal takes edges by increasing weight skipping those that close a cycle (checked with union-find).
- A spanning tree and shortest paths are different problems.

**Next:** the greedy choice behind both Dijkstra and Kruskal as a general technique — in [module 10](../10-greedy/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Priority queues](../07-heaps-and-priority-queues/overview.en.md)

## Sources

- [cp-algorithms: Dijkstra](https://cp-algorithms.com/graph/dijkstra.html)
- [Python: heapq](https://docs.python.org/3/library/heapq.html)
