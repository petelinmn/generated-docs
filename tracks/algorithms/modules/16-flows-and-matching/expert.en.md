---
title: "Flows and matching: expert"
lang: en
track: algorithms
kind: module
doc: expert
slug: 16-flows-and-matching
part: 3
tags: [computer-science, max-flow, min-cut, bipartite-matching, graph]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Flows and matching: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Max-flow min-cut.** Any flow is at most any cut. When there are no augmenting paths, edges leaving the reachable part are saturated and incoming ones empty — the flow equals this cut, so both are optimal.

```python
from itertools import combinations

edges = {("s", "a"): 3, ("s", "b"): 2, ("a", "b"): 1, ("a", "t"): 2, ("b", "t"): 3}
middle = ["a", "b"]
cuts = []
for k in range(len(middle) + 1):
    for group in combinations(middle, k):
        side = {"s", *group}
        cuts.append((sum(c for (u, v), c in edges.items() if u in side and v not in side), sorted(side)))
print(min(cuts))
```

```text
(5, ['a', 'b', 's'])
```

**Integrality:** with integer capacities an integer maximum flow exists, which is why matching can be solved as flow.

## Reference

| Algorithm | Time | Note |
|---|---|---|
| Ford–Fulkerson | `O(E·F)` | `F` is the flow value |
| Edmonds–Karp | `O(V·E²)` | BFS |
| Dinic | `O(V²·E)` | levels and blocking flow |
| push–relabel | `O(V²·√E)` and variants | fast in practice |
| Kuhn (matching) | `O(V·E)` | very short |
| Hopcroft–Karp | `O(E·√V)` | large bipartite graphs |
| Hungarian | `O(n³)` | assignment with costs |

**Minimum-cost assignment** by brute force is `O(n!)`; the Hungarian algorithm solves it in `O(n³)`.

```python
from itertools import permutations

cost = [[9, 2, 7], [6, 4, 3], [5, 8, 1]]       # cost[worker][job]
best = min(permutations(range(3)), key=lambda p: sum(cost[w][j] for w, j in enumerate(p)))
print(best, sum(cost[w][j] for w, j in enumerate(best)))
```

```text
(1, 0, 2) 9
```

## Gotchas

### An undirected edge

```python
def as_directed(edges):
    capacity = {}
    for u, v, c in edges:
        capacity.setdefault(u, {})
        capacity.setdefault(v, {})
        capacity[u][v] = capacity[u].get(v, 0) + c
        capacity[v][u] = capacity[v].get(u, 0) + c      # both directions
    return capacity

print(as_directed([("a", "b", 4)]))
```

```text
{'a': {'b': 4}, 'b': {'a': 4}}
```

### Parallel edges overwrite each other

```python
edges = [("a", "b", 3), ("a", "b", 4)]
overwritten, summed = {}, {}
for u, v, c in edges:
    overwritten[(u, v)] = c
    summed[(u, v)] = summed.get((u, v), 0) + c
print(overwritten, summed)
```

```text
{('a', 'b'): 4} {('a', 'b'): 7}
```

### Reachability after the last iteration

The minimum cut is determined from the residual network, not from saturated edges: a saturated edge need not belong to the cut.

### Recursion on large graphs

A recursive path search in Python hits the depth limit; for thousands of vertices rewrite it with an explicit stack.

## Trade-offs and alternatives

- **Kuhn or Hopcroft–Karp:** the first is simpler, the second faster on large graphs.
- **Flow or linear programming:** flow is faster, LP allows richer constraints.
- **Own code or a library:** `networkx` and OR-Tools cover most needs.

## Interview questions

**1. What is a flow?**

<details><summary>Answer</summary>

An edge function within capacities, conserved at vertices other than source and sink.

</details>

**2. Why reverse edges?**

<details><summary>Answer</summary>

To redistribute flow already sent.

</details>

**3. What is a cut?**

<details><summary>Answer</summary>

A split of vertices with source and sink on different sides.

</details>

**4. How do you find the minimum cut?**

<details><summary>Answer</summary>

After max flow take the vertices reachable in the residual network.

</details>

**5. Why is Edmonds–Karp independent of the flow value?**

<details><summary>Answer</summary>

Shortest paths give at most `O(V·E)` augmentations.

</details>

**6. How is matching reduced to flow?**

<details><summary>Answer</summary>

Source to the left part, right part to sink, capacities 1.

</details>

**7. How do you model vertex capacity?**

<details><summary>Answer</summary>

Split into two vertices joined by an edge of that capacity.

</details>

**8. How do you count edge-disjoint paths?**

<details><summary>Answer</summary>

Maximum flow with unit capacities.

</details>

**9. What does Kőnig's theorem say?**

<details><summary>Answer</summary>

In a bipartite graph the maximum matching size equals the minimum vertex cover size.

</details>

**10. What changes with costs?**

<details><summary>Answer</summary>

You need min-cost flow or the Hungarian algorithm.

</details>

## Cheat sheet

| Task | Reduction |
|---|---|
| assign as many as possible | matching |
| network throughput | max-flow |
| cheapest set to sever | min-cut |
| several sources | a common super-source |
| vertex limit | split it |

## Related materials

- [Shortest paths](../09-shortest-paths-and-mst/overview.en.md)
- [Load balancing](../../../system-design/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [cp-algorithms: Maximum flow — Dinic's algorithm](https://cp-algorithms.com/graph/dinic.html)
- [cp-algorithms: Hungarian Algorithm](https://cp-algorithms.com/graph/hungarian-algorithm.html)
- [NetworkX: Flows](https://networkx.org/documentation/stable/reference/algorithms/flow.html)
