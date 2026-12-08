---
title: "Exercises: shortest paths and spanning trees"
lang: en
track: algorithms
kind: module
doc: exercises
slug: 09-shortest-paths-and-mst
part: 2
tags: [computer-science, graph, dijkstra, shortest-path, minimum-spanning-tree, union-find]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: shortest paths and spanning trees

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Broadcast time

**Task:** how long until a signal from the source reaches all nodes; `-1` if not all.

**Expected result:**

```text
2 -1
```

<details><summary>Hint</summary>

The maximum of shortest distances.

</details>

<details><summary>Solution</summary>

```python
import heapq

def delivery_time(times, n, source):
    graph = {i: [] for i in range(1, n + 1)}
    for a, b, t in times:
        graph[a].append((b, t))
    dist, heap = {}, [(0, source)]
    while heap:
        d, node = heapq.heappop(heap)
        if node in dist:
            continue
        dist[node] = d
        for b, t in graph[node]:
            if b not in dist:
                heapq.heappush(heap, (d + t, b))
    return max(dist.values()) if len(dist) == n else -1

print(delivery_time([(2, 1, 1), (2, 3, 1), (3, 4, 1)], 4, 2), delivery_time([(1, 2, 1)], 2, 2))
```

```text
2 -1
```

The mark-on-pop variant needs no distance array up front.

</details>

## 2. 🟡 The redundant link

**Task:** find the first edge that closes a cycle.

**Expected result:**

```text
(1, 4)
```

<details><summary>Hint</summary>

Disjoint set union.

</details>

<details><summary>Solution</summary>

```python
def redundant(n, edges):
    parent = list(range(n + 1))

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for a, b in edges:
        ra, rb = find(a), find(b)
        if ra == rb:
            return a, b
        parent[ra] = rb

print(redundant(4, [(1, 2), (2, 3), (3, 4), (1, 4), (1, 3)]))
```

```text
(1, 4)
```

Traversing the graph after every edge would be quadratic.

</details>

## 3. 🔴 A profitable exchange loop

**Task:** detect whether exchanging in a loop yields more than you started with.

**Expected result:**

```text
False True
```

<details><summary>Hint</summary>

A rate product above 1 is a negative sum of `-log`.

</details>

<details><summary>Solution</summary>

```python
import math

def best_rate(rates, start):
    # a profitable cycle is a negative cycle for weights -log(rate)
    edges = [(a, b, -math.log(r)) for (a, b), r in rates.items()]
    nodes = {a for a, _, _ in edges} | {b for _, b, _ in edges}
    dist = {v: 0.0 if v == start else math.inf for v in nodes}
    for _ in range(len(nodes) - 1):
        for a, b, w in edges:
            dist[b] = min(dist[b], dist[a] + w)
    return any(dist[a] + w < dist[b] - 1e-12 for a, b, w in edges)

fair = {("usd", "eur"): 0.9, ("eur", "usd"): 1.1}
rich = {("usd", "eur"): 0.9, ("eur", "gbp"): 0.9, ("gbp", "usd"): 1.3}
print(best_rate(fair, "usd"), best_rate(rich, "usd"))
```

```text
False True
```

The logarithm turns a product into a sum, and Bellman-Ford finds the negative cycle. The tolerance covers rounding.

</details>
