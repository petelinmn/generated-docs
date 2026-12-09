---
title: "Graph theory: expert"
lang: en
track: theory-of-computation
kind: module
doc: expert
slug: 04-graph-theory
part: 1
tags: [graph-theory, ramsey-theory, hall-theorem, menger-theorem, kuratowski, four-color-theorem, graph-isomorphism, interview]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Graph theory: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory · **Time:** ~3 h

Examples were run on Python 3.15.

## Reference

### Graph families

| Graph | Vertices | Edges | Properties |
|---|---|---|---|
| complete `Kₙ` | `n` | `n(n−1)/2` | `χ = n`, planar for `n ≤ 4` |
| cycle `Cₙ` | `n` | `n` | bipartite for even `n`; `χ = 2` or `3` |
| path `Pₙ` | `n` | `n − 1` | a tree |
| complete bipartite `Kₘ,ₙ` | `m + n` | `m·n` | `K₃,₃` is not planar |
| tree | `n` | `n − 1` | connected, acyclic, `n^(n−2)` labeled |
| hypercube `Qₖ` | `2ᵏ` | `k·2ᵏ⁻¹` | bipartite, Hamiltonian (Gray code) |

### Classical theorems

| Theorem | Statement |
|---|---|
| handshake lemma | `Σ deg(v) = 2·|E|` |
| Euler (paths) | circuit — all degrees even; path — exactly two odd |
| Euler (polyhedra) | `V − E + F = 2` for a connected planar graph |
| Cayley | `n^(n−2)` labeled trees on `n` vertices |
| Kőnig | a graph is bipartite ⇔ it has no odd cycles |
| Dirac | `n ≥ 3`, `deg(v) ≥ n/2` for all `v` ⇒ a Hamiltonian cycle exists |
| Kuratowski | planar ⇔ no subdivision of `K₅` or `K₃,₃` |
| four colors | planar graph: `χ ≤ 4` |
| Brooks | connected, neither complete nor an odd cycle: `χ ≤ Δ` |
| Hall | in a bipartite graph a matching covering side `X` exists ⇔ `|N(S)| ≥ |S|` for all `S ⊆ X` |
| Menger | the largest number of edge-disjoint `s→t` paths equals the smallest cut |
| Ramsey | `R(3, 3) = 6` |

### Problem complexity

| Problem | Complexity |
|---|---|
| connectivity, traversal, bipartiteness | linear time `O(V + E)` |
| Euler path | linear time |
| shortest paths, MST | polynomial |
| maximum matching | polynomial |
| Hamiltonian cycle | NP-complete |
| coloring with `k ≥ 3` colors | NP-complete |
| clique, independent set | NP-complete |
| graph isomorphism | neither P nor NP-completeness is known (Babai's quasi-polynomial algorithm) |

## Internals

**Why Euler's criterion works.** Passing through a vertex, a path enters along one edge and leaves along another, so it spends edges in pairs. Hence inner vertices of the path have even degree; only the start and end may be odd. The converse is proved by induction: remove a cycle and shrink the graph.

**Why `V − E + F = 2`.** For a tree `E = V − 1` and there is one face: `V − (V − 1) + 1 = 2`. Each added edge closes a cycle and adds a face: `E` and `F` grow by 1 and the sum does not change.

**Ramsey's theorem** — "in a large enough mess, order appears". `R(3, 3) = 6` means: under any 2-coloring of the edges of `K₆` there is a monochromatic triangle, while for `K₅` a coloring without one exists. Check by brute force over all colorings (`2¹⁰` and `2¹⁵`):

```python
import itertools

def has_mono_triangle(n, color):
    return any(color[(a, b)] == color[(a, c)] == color[(b, c)]
               for a, b, c in itertools.combinations(range(n), 3))

def coloring_without_triangle_exists(n):
    pairs = list(itertools.combinations(range(n), 2))
    for bits in itertools.product((0, 1), repeat=len(pairs)):
        if not has_mono_triangle(n, dict(zip(pairs, bits))):
            return True
    return False

print(coloring_without_triangle_exists(5), coloring_without_triangle_exists(6))
```

```text
True False
```

Consequence: among any six people there are three who all know each other or three who are all strangers.

## Gotchas

### 1. Accessing a defaultdict creates a vertex

```python
from collections import defaultdict
adj = defaultdict(set)
adj[1].add(2)
print(3 in adj, len(adj), list(adj))
_ = adj[3]
print(len(adj))
```

```text
False 1 [1]
2
```

The check `3 in adj` is safe, while `adj[3]` silently adds a vertex. To look at neighbors safely use `adj.get(v, ())`.

### 2. `[[0] * n] * n` is one and the same row

```python
n = 3
M = [[0] * n] * n
M[0][1] = 1
print(M)
M = [[0] * n for _ in range(n)]
M[0][1] = 1
print(M)
```

```text
[[0, 1, 0], [0, 1, 0], [0, 1, 0]]
[[0, 1, 0], [0, 0, 0], [0, 0, 0]]
```

Multiplying a list copies the reference to the same row: editing one "row" changes all of them.

### 3. Recursive DFS on a long chain

```python
import sys
print(sys.getrecursionlimit())
def dfs(a, u, seen):
    seen.add(u)
    for w in a[u]:
        if w not in seen:
            dfs(a, w, seen)
chain = {i: {i + 1} for i in range(2000)}
chain[2000] = set()
try:
    dfs(chain, 0, set())
except RecursionError:
    print("RecursionError")
```

```text
1000
RecursionError
```

CPython's default recursion limit is 1000. On graphs with long paths use an iterative traversal with a stack.

### 4. BFS knows nothing about weights

```python
from collections import deque
w = {('A', 'B'): 1, ('B', 'C'): 1, ('A', 'C'): 5}
g = defaultdict(set)
for (u, v) in w:
    g[u].add(v)
    g[v].add(u)
dist = {'A': 0}
q = deque('A')
while q:
    u = q.popleft()
    for x in sorted(g[u]):
        if x not in dist:
            dist[x] = dist[u] + 1
            q.append(x)
print(dist['C'], 'weighted shortest =', min(5, 1 + 1))
```

```text
1 weighted shortest = 2
```

BFS minimizes the number of edges: the direct edge `A–C` of weight 5 is "shorter" than two edges of weight 1. For weights you need Dijkstra.

### 5. A loop and the degree

```python
edges = [(1, 1), (1, 2)]
a = defaultdict(set)
for u, v in edges:
    a[u].add(v)
    a[v].add(u)
print(len(a[1]), sum(2 if u == v else 1 for u, v in edges if 1 in (u, v)))
```

```text
2 3
```

A set of neighbors stores the loop once, but by definition it adds 2 to the degree. The handshake lemma breaks under such storage: you need multigraphs or an explicit loop count.

## Trade-offs and alternatives

- Adjacency lists versus a matrix — see the table in the [basic level](basics.en.md#representations).
- For dense graphs and linear-algebra operations (the number of paths of length `k` is a matrix power) the matrix is convenient; for sparse ones, lists.
- When exactness is needed on NP-hard problems (coloring, Hamiltonian cycle), people use SAT solvers, heuristics and backtracking instead of plain enumeration.

## Interview questions

<details><summary>1. How many edges does a tree on `n` vertices have and why?</summary>

`n − 1`. Start with one vertex; each next one attaches by exactly one edge, otherwise a cycle would appear or the graph would become disconnected.
</details>

<details><summary>2. Why does every graph have an even number of odd-degree vertices?</summary>

The sum of degrees equals `2·|E|`, so it is even. A sum of even terms is even, so the number of odd terms is even.
</details>

<details><summary>3. When does a graph have an Euler circuit?</summary>

When it is connected (by edges) and all vertex degrees are even. For a path — exactly two odd vertices.
</details>

<details><summary>4. Why is a Hamiltonian cycle harder than an Euler one?</summary>

An Euler circuit is checked by degrees in linear time. A Hamiltonian cycle is an NP-complete problem; only sufficient conditions such as Dirac's theorem are known.
</details>

<details><summary>5. How do you test bipartiteness?</summary>

Color the vertices with two colors by breadth-first traversal; a conflict on an edge means an odd cycle. Time `O(V + E)`.
</details>

<details><summary>6. Trick: is a graph with `n − 1` edges always a tree?</summary>

No. You also need connectivity or acyclicity: a triangle plus an isolated vertex has `n − 1 = 3` edges but is not a tree.
</details>

<details><summary>7. Why is `K₅` not planar?</summary>

A simple planar graph has `E ≤ 3V − 6 = 9`, while `K₅` has 10 edges.
</details>

<details><summary>8. How many colors does a planar map need?</summary>

Four are enough (the four color theorem, proved with computer help). For arbitrary graphs the chromatic number can be arbitrarily large.
</details>

<details><summary>9. Trick: does greedy coloring give the optimum?</summary>

No. The result depends on the vertex order; even a bipartite graph gets 3 colors under a bad order. The guarantee is at most `Δ + 1`.
</details>

<details><summary>10. What is the meaning of Ramsey's `R(3, 3) = 6`?</summary>

In a group of six people there are three who all know each other or three who are all strangers; for five this is false.
</details>

<details><summary>11. When is an adjacency matrix better than a list?</summary>

For dense graphs, when you need an edge check in `O(1)` or matrix operations. For sparse ones a list: memory `O(V + E)`.
</details>

<details><summary>12. Trick: what is wrong with recursive DFS on a graph of 100,000 vertices?</summary>

Python's recursion limit (1000) will be exceeded, giving a `RecursionError`. Use an iterative DFS with a stack.
</details>

## Cheat sheet

- Handshake: `Σ deg = 2E`. Tree: `E = V − 1`. Planarity: `E ≤ 3V − 6`.
- Euler — degrees; Hamilton — NP-complete. Bipartite — no odd cycles.
- Greedy coloring ≤ `Δ + 1`, but not optimal.

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- [Algorithms: graphs](../../../algorithms/modules/08-graphs/overview.en.md); next in the track: [05 · Number theory and cryptography](../05-number-theory/overview.en.md) and [09 · Complexity classes](../09-complexity-classes/overview.en.md) (NP-completeness).

## Sources

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Wikipedia: Ramsey's theorem](https://en.wikipedia.org/wiki/Ramsey%27s_theorem), [Hall's marriage theorem](https://en.wikipedia.org/wiki/Hall%27s_marriage_theorem), [Menger's theorem](https://en.wikipedia.org/wiki/Menger%27s_theorem), [Brooks' theorem](https://en.wikipedia.org/wiki/Brooks%27_theorem), [Dirac's theorem](https://en.wikipedia.org/wiki/Dirac%27s_theorem_on_Hamiltonian_cycles), [Four color theorem](https://en.wikipedia.org/wiki/Four_color_theorem)
- [Python: `sys.getrecursionlimit`](https://docs.python.org/3/library/sys.html#sys.getrecursionlimit)
