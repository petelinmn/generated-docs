---
title: "Graph theory"
lang: en
track: theory-of-computation
kind: module
doc: overview
slug: 04-graph-theory
part: 1
levels: [1, 2, 3, 4]
tags: [graph-theory, graph, tree, euler-path, hamiltonian-cycle, graph-coloring, planar-graph, bipartite-graph]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Graph theory

🌐 [Русский](overview.ru.md) · **English**

## In short

A graph is a set of vertices and the edges that join them. The model describes roads, networks, task dependencies, social networks and program states. Graph theory answers questions about such structures: is the graph connected, is there a walk through all the edges, how many colors does a coloring need, can the graph be drawn without crossings.

## Key ideas

- The degree of a vertex is the number of its edges; the degrees sum to `2·|E|` (the handshake lemma), so the number of odd-degree vertices is even.
- Graphs are stored as adjacency lists (compact) or an adjacency matrix (fast edge lookup).
- A tree is a connected graph without cycles; it has exactly `n − 1` edges, and there are `n^(n−2)` labeled trees on `n` vertices (Cayley's formula).
- An Euler path exists by a simple degree criterion; a Hamiltonian cycle is an NP-complete problem with no simple criterion.
- A graph is bipartite if and only if it has no odd cycles; a breadth-first traversal checks it.
- Vertex coloring: the greedy algorithm depends on the order and may use more colors than needed; finding the chromatic number is hard.
- Planar graphs obey Euler's formula `V − E + F = 2`; `K₅` and `K₃,₃` are not planar.

## Minimal example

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

## When to use it and when not to

- ✅ The data is objects and links between them: routes, dependencies, networks, schedules.
- ✅ You need to prove impossibility (no traversal, no coloring) through a simple invariant.
- ❌ If there are almost no links, or they are ordered linearly, an array or list is enough.
- ❌ For practical algorithms (shortest paths, spanning trees, flows) see [graph algorithms](../../../algorithms/modules/08-graphs/overview.en.md): this module is theory and proofs.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | definitions, degrees, representations, paths and connectivity, BFS, trees |
| [2. Advanced](advanced.en.md) | Euler paths, Hamiltonian cycles, bipartiteness, coloring, spanning trees, planarity |
| [3. Expert](expert.en.md) | theorem reference, Ramsey's theorem, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn theory-of-computation 04 level 5` |
| 6. Tests | not created yet — `/learn theory-of-computation 04 level 6` |

## Related materials

- Prerequisites: [03 · Combinatorics and probability](../03-combinatorics-and-probability/overview.en.md). Next: [05 · Number theory and cryptography](../05-number-theory/overview.en.md).
- Practice: [algorithms: graphs](../../../algorithms/modules/08-graphs/overview.en.md), [shortest paths and spanning trees](../../../algorithms/modules/09-shortest-paths-and-mst/overview.en.md), [flows and matching](../../../algorithms/modules/16-flows-and-matching/overview.en.md).
