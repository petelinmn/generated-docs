---
title: "Shortest paths and spanning trees: expert"
lang: en
track: algorithms
kind: module
doc: expert
slug: 09-shortest-paths-and-mst
part: 2
tags: [computer-science, graph, dijkstra, shortest-path, minimum-spanning-tree, union-find]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Shortest paths and spanning trees: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Dijkstra's correctness** relies on the fact that extending a path cannot shorten it. A negative edge breaks that.

**Spanning trees** can be built greedily thanks to the cut property: the cheapest edge crossing any cut of the graph belongs to some minimum spanning tree.

A **disjoint set union** with path compression and union by size runs in amortized `O(α(n))`, where `α` is the inverse Ackermann function, at most 4 in practice.

## Reference

| Algorithm | Problem | Weights | Complexity |
|---|---|---|---|
| BFS | single source | equal | `O(V + E)` |
| 0-1 BFS | single source | 0 and 1 | `O(V + E)` |
| Dijkstra with a heap | single source | `≥ 0` | `O((V + E) log V)` |
| A* | single target | `≥ 0` | depends on the heuristic |
| Bellman-Ford | single source | any | `O(V·E)` |
| Floyd-Warshall | all pairs | any without negative cycles | `O(V³)` |
| Johnson | all pairs, sparse | any | `O(V·E log V)` |
| Kruskal | spanning tree | any | `O(E log E)` |
| Prim with a heap | spanning tree | any | `O(E log V)` |

## Gotchas

### A negative edge breaks Dijkstra

```python
import heapq

graph = {"A": {"B": 1, "C": 2}, "B": {"D": 1}, "C": {"B": -2}, "D": {}}

def visit_once(start):
    dist, done, heap = {start: 0}, set(), [(0, start)]
    while heap:
        _, node = heapq.heappop(heap)
        if node in done:
            continue
        done.add(node)
        for t, w in graph[node].items():
            if t not in done and dist[node] + w < dist.get(t, 10**9):
                dist[t] = dist[node] + w
                heapq.heappush(heap, (dist[t], t))
    return dist

print(visit_once("A")["D"], "correct answer is 1")
```

```text
2 correct answer is 1
```

### Loop order in Floyd-Warshall

```python
INF = 10**9

def floyd(order):
    d = [[0, INF, 1, INF], [INF, 0, INF, INF], [INF, INF, 0, 1], [INF, 1, INF, 0]]   # path 0-2-3-1
    for a in range(4):
        for b in range(4):
            for c in range(4):
                i, j, k = (a, b, c) if order == "ijk" else (b, c, a)
                d[i][j] = min(d[i][j], d[i][k] + d[k][j])
    return d[0][1]

print(floyd("kij"), floyd("ijk"))
```

```text
3 1000000000
```

The intermediate vertex `k` must be the outer loop.

### A spanning tree does not give shortest paths

```python
edges = {(0, 1): 2, (1, 2): 2, (0, 2): 3}
# minimum spanning tree takes 0-1 and 1-2 (weight 4)
print("path 0->2 inside the tree:", edges[0, 1] + edges[1, 2])
print("shortest path 0->2:", edges[0, 2])
```

```text
path 0->2 inside the tree: 4
shortest path 0->2: 3
```

### Comparing fractional distances

```python
a = 0.1 + 0.2
b = 0.3
print(a < b, a > b, a - b < 1e-9)
```

```text
False True True
```

## Trade-offs and alternatives

- **Dijkstra or A*:** A* is faster with a good heuristic, but the heuristic is problem-specific.
- **Kruskal or Prim:** the first suits an edge list, the second a dense graph.
- **Preprocessing:** navigation systems precompute auxiliary structures so that queries are instant.

## Interview questions

**1. Why does Dijkstra fail with negative weights?**

<details><summary>Answer</summary>

A finalized distance may later improve.

</details>

**2. What is relaxation?**

<details><summary>Answer</summary>

Improving a distance through an edge.

</details>

**3. How do you detect a negative cycle?**

<details><summary>Answer</summary>

With one extra Bellman-Ford iteration.

</details>

**4. What is an admissible heuristic?**

<details><summary>Answer</summary>

One never exceeding the true distance to the goal.

</details>

**5. How does A* with a zero heuristic differ from Dijkstra?**

<details><summary>Answer</summary>

Not at all.

</details>

**6. Is the minimum spanning tree unique?**

<details><summary>Answer</summary>

Yes if all weights differ; otherwise there may be several.

</details>

**7. How do you find the longest path in a DAG?**

<details><summary>Answer</summary>

With DP in topological order. In a general graph the problem is NP-hard.

</details>

**8. Where is a disjoint set union used?**

<details><summary>Answer</summary>

Kruskal, connectivity as edges are added, merging duplicates.

</details>

**9. How do you find a path minimizing the heaviest edge?**

<details><summary>Answer</summary>

The path in a minimum spanning tree, or Dijkstra with `max`.

</details>

**10. How many edges does a spanning tree have?**

<details><summary>Answer</summary>

`V − 1` for a connected graph.

</details>

## Cheat sheet

| Situation | Algorithm |
|---|---|
| weights `≥ 0` | Dijkstra |
| negative ones exist | Bellman-Ford |
| all pairs, few vertices | Floyd-Warshall |
| a goal estimate exists | A* |
| connect everything cheaply | Kruskal or Prim |

## Related materials

- [Greedy algorithms](../10-greedy/overview.en.md)
- [Dynamic programming](../11-dynamic-programming/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [cp-algorithms: Dijkstra](https://cp-algorithms.com/graph/dijkstra.html)
- [cp-algorithms: Disjoint Set Union](https://cp-algorithms.com/data_structures/disjoint_set_union.html)
- [cp-algorithms: 0-1 BFS](https://cp-algorithms.com/graph/01_bfs.html)
