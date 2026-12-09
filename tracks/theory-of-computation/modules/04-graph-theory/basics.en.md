---
title: "Graph theory: basics"
lang: en
track: theory-of-computation
kind: module
doc: basics
slug: 04-graph-theory
part: 1
tags: [graph, degree, handshake-lemma, adjacency-list, adjacency-matrix, bfs, connected-components, tree]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Graph theory: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Sets, relations, functions](../02-sets-relations-functions/overview.en.md) (a graph is a set of vertices and a relation on it) · **Time:** ~3 h

All examples were run on Python 3.15 (3.12+ works).

## Why this matters

Any problem about "objects and links" — a road map, package dependencies, friends in a social network, transitions between states — is a graph. The same theorems work on all of these problems.

## Definitions

A **graph** `G = (V, E)` is a set of vertices `V` and a set of edges `E`. In an undirected graph an edge is an unordered pair `{u, v}`; in a directed one it is an ordered pair `(u, v)` (an "arc"). In a **weighted** graph every edge has a number (the weight).

| Term | Meaning |
|---|---|
| adjacent vertices | joined by an edge |
| degree `deg(v)` | number of edges at the vertex (a loop counts twice) |
| path | a sequence of vertices where consecutive ones are joined by edges |
| cycle | a path that returns to its start |
| connected graph | there is a path between any two vertices |
| connected component | a maximal connected part of the graph |
| simple graph | no loops and no multiple edges |

## The handshake lemma

Every edge contributes 2 to the sum of degrees (one for each end), so `Σ deg(v) = 2·|E|`. Hence **the number of odd-degree vertices is even**. You cannot draw a graph with degrees 3, 3, 3: the sum 9 is odd.

```python
from collections import defaultdict

edges = [(1, 2), (1, 3), (2, 3), (3, 4), (4, 5)]
adj = defaultdict(set)
for u, v in edges:
    adj[u].add(v)
    adj[v].add(u)
deg = {v: len(adj[v]) for v in sorted(adj)}
print(deg, sum(deg.values()), 2 * len(edges))
```

```text
{1: 2, 2: 2, 3: 3, 4: 2, 5: 1} 10 10
```

## Representations

An **adjacency list** stores a set of neighbors for each vertex. Memory is `O(V + E)` and iterating over neighbors is fast. An **adjacency matrix** is a `V × V` table where `M[u][v] = 1` if the edge exists. Memory is `O(V²)`, but an edge check is `O(1)`.

```python
n = 5
M = [[0] * n for _ in range(n)]
for u, v in edges:
    M[u - 1][v - 1] = M[v - 1][u - 1] = 1
print(M)
print(sum(map(sum, M)) // 2)
```

```text
[[0, 1, 1, 0, 0], [1, 0, 1, 0, 0], [1, 1, 0, 1, 0], [0, 0, 1, 0, 1], [0, 0, 0, 1, 0]]
5
```

For an undirected graph the matrix is symmetric, and the number of edges is half of the sum of all entries.

| | Adjacency list | Adjacency matrix |
|---|---|---|
| memory | `O(V + E)` | `O(V²)` |
| is there an edge `u–v` | `O(deg)`, or `O(1)` with a set | `O(1)` |
| iterate neighbors | `O(deg)` | `O(V)` |
| when to use | sparse graphs | dense graphs |

## Breadth-first search and connectivity

BFS (breadth-first search) goes outward from a vertex in waves: first the neighbors, then the neighbors of neighbors. It finds distances (in number of edges) and connected components.

```python
from collections import deque

def bfs(adj, s):
    dist = {s: 0}
    q = deque([s])
    while q:
        u = q.popleft()
        for w in sorted(adj[u]):
            if w not in dist:
                dist[w] = dist[u] + 1
                q.append(w)
    return dist

print(bfs(adj, 1))

def components(adj):
    seen, comps = set(), []
    for s in sorted(adj):
        if s not in seen:
            c = set(bfs(adj, s))
            seen |= c
            comps.append(sorted(c))
    return comps

adj2 = {1: {2}, 2: {1}, 3: {4}, 4: {3}, 5: set()}
print(components(adj2))
```

```text
{1: 0, 2: 1, 3: 1, 4: 2, 5: 3}
[[1, 2], [3, 4], [5]]
```

A graph is connected if BFS from any vertex reaches all of them.

## Trees

A **tree** is a connected graph without cycles. Equivalent definitions for a graph on `n` vertices: connected with `n − 1` edges; acyclic with `n − 1` edges; exactly one simple path between any two vertices. A tree with `n ≥ 2` vertices has at least two leaves (vertices of degree 1).

```python
def is_tree(vs, es):
    if len(es) != len(vs) - 1:
        return False
    a = defaultdict(set)
    for u, v in es:
        a[u].add(v)
        a[v].add(u)
    return len(bfs(a, next(iter(vs)))) == len(vs)

print(is_tree({1, 2, 3, 4}, [(1, 2), (2, 3), (3, 4)]), is_tree({1, 2, 3, 4}, [(1, 2), (2, 3), (1, 3)]))
```

```text
True False
```

The second graph has the right number of edges (3 for 4 vertices) but is not a tree: vertex 4 is unreachable and `1–2–3` form a cycle.

## Common beginner mistakes

- ❌ Assuming a graph is "connected" because it has `n − 1` edges → ✅ this is the tree condition only together with connectivity or acyclicity.
- ❌ Forgetting that a directed graph distinguishes in-degree and out-degree.
- ❌ Using an adjacency matrix for a sparse graph with a million vertices → ✅ an adjacency list.
- ❌ Treating the BFS distance as the path length in a weighted graph → ✅ use Dijkstra's algorithm (see [shortest paths](../../../algorithms/modules/09-shortest-paths-and-mst/overview.en.md)).

## Related materials

- Next: [advanced theory](advanced.en.md). Back: [03 · Combinatorics and probability](../03-combinatorics-and-probability/overview.en.md).
- [Algorithms: graphs](../../../algorithms/modules/08-graphs/overview.en.md) — BFS, DFS and their uses; [trees](../../../algorithms/modules/06-trees/overview.en.md).

## Sources

- [MIT 6.042J: Mathematics for Computer Science, chapters on graphs](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Python: `collections.deque`, `defaultdict`](https://docs.python.org/3/library/collections.html)
- [Wikipedia: Handshaking lemma](https://en.wikipedia.org/wiki/Handshaking_lemma), [Tree (graph theory)](https://en.wikipedia.org/wiki/Tree_(graph_theory))
