---
title: "Graph theory: advanced"
lang: en
track: theory-of-computation
kind: module
doc: advanced
slug: 04-graph-theory
part: 1
tags: [euler-path, hamiltonian-cycle, bipartite-graph, graph-coloring, spanning-tree, cayley-formula, planar-graph, euler-formula]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Graph theory: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~4 h

Examples were run on Python 3.15. The functions `bfs`, `defaultdict`, `deque` come from the [basic level](basics.en.md).

## Euler paths

An **Euler path** goes through every edge exactly once. The Königsberg bridges problem started it all. Euler's criterion for a graph connected by its edges:

- an Euler **circuit** exists if and only if all degrees are even;
- an Euler **path** (not a circuit) exists if and only if there are exactly two odd vertices — the path runs from one to the other.

```python
def euler_status(vs, es):
    a = defaultdict(set)
    for u, v in es:
        a[u].add(v)
        a[v].add(u)
    for v in vs:
        a[v]
    nz = [v for v in vs if a[v]]
    if len(bfs(a, nz[0])) != len(nz):
        return "not connected"
    odd = [v for v in vs if len(a[v]) % 2]
    return {0: "circuit", 2: "path"}.get(len(odd), "none")

print(euler_status({1, 2, 3, 4}, [(1, 2), (2, 3), (3, 4), (4, 1)]))
print(euler_status({1, 2, 3, 4}, [(1, 2), (2, 3), (3, 4), (4, 1), (1, 3)]))
```

```text
circuit
path
```

The square is a circuit (all degrees 2). After adding the diagonal `1–3`, vertices 1 and 3 have degree 3 — two odd vertices, so only a path remains. Königsberg (4 land masses, 7 bridges) is a multigraph with degrees:

```python
from collections import Counter
kb = [('A','B'),('A','B'),('A','C'),('A','C'),('A','D'),('B','D'),('C','D')]
c = Counter()
for u, v in kb:
    c[u] += 1
    c[v] += 1
print(dict(sorted(c.items())))
```

```text
{'A': 5, 'B': 3, 'C': 3, 'D': 3}
```

Four odd vertices — neither a path nor a circuit. The walk itself is built by Hierholzer's algorithm in `O(E)`.

```python
def hierholzer(edges):
    a = defaultdict(list)
    for u, v in edges:
        a[u].append(v)
        a[v].append(u)
    st = [next(iter(a))]
    out = []
    while st:
        u = st[-1]
        if a[u]:
            v = a[u].pop()
            a[v].remove(u)
            st.append(v)
        else:
            out.append(st.pop())
    return out[::-1]

print(hierholzer([(1, 2), (2, 3), (3, 1), (3, 4), (4, 5), (5, 3)]))
```

```text
[1, 3, 5, 4, 3, 2, 1]
```

## Hamiltonian cycles

A **Hamiltonian cycle** visits every **vertex** exactly once. It sounds similar to an Euler circuit, but the problem is fundamentally harder: there is no simple criterion, and the check is NP-complete. What remains is trying permutations: `(n − 1)!` options.

```python
import itertools

def ham_cycle(a):
    vs = sorted(a)
    s = vs[0]
    for p in itertools.permutations(vs[1:]):
        path = (s,) + p
        if all(path[(i + 1) % len(path)] in a[path[i]] for i in range(len(path))):
            return path

cube = {i: {i ^ (1 << b) for b in range(3)} for i in range(8)}
print(ham_cycle(cube))
print(ham_cycle({0: {1}, 1: {0, 2}, 2: {1}}))
```

```text
(0, 1, 3, 2, 6, 7, 5, 4)
None
```

The cube (vertices are 3-bit numbers, edges join numbers differing in one bit) has a cycle — it is a Gray code. The path `0–1–2` has no cycle. Sufficient conditions (Dirac's theorem: for `n ≥ 3` and `deg(v) ≥ n/2` for all vertices there is a cycle) help only partly.

## Bipartite graphs

A graph is **bipartite** if its vertices split into two parts so that all edges go between the parts. The criterion: **there are no odd-length cycles**. The check is a 2-coloring by traversal.

```python
def two_color(adj):
    col = {}
    for s in sorted(adj):
        if s in col:
            continue
        col[s] = 0
        q = deque([s])
        while q:
            u = q.popleft()
            for w in adj[u]:
                if w not in col:
                    col[w] = 1 - col[u]
                    q.append(w)
                elif col[w] == col[u]:
                    return None
    return col

cyc = lambda n: {i: {(i - 1) % n, (i + 1) % n} for i in range(n)}
print(two_color(cyc(4)), two_color(cyc(5)))
```

```text
{0: 0, 1: 1, 3: 1, 2: 0} None
```

A quadrilateral is bipartite, a pentagon is not. Bipartite graphs model "workers — tasks" assignments; matchings are found with [matching algorithms](../../../algorithms/modules/16-flows-and-matching/overview.en.md).

## Vertex coloring

A **proper coloring** gives adjacent vertices different colors. The minimum number of colors is the **chromatic number** `χ(G)`. The greedy algorithm takes vertices in order and assigns the smallest free color; the result depends on the order.

```python
def greedy(adj, order):
    col = {}
    for v in order:
        used = {col[w] for w in adj[v] if w in col}
        col[v] = next(c for c in itertools.count() if c not in used)
    return col

A = ['a1', 'a2', 'a3']
B = ['b1', 'b2', 'b3']
g = defaultdict(set)
for i in range(3):
    for j in range(3):
        if i != j:
            g[A[i]].add(B[j])
            g[B[j]].add(A[i])
good = greedy(g, A + B)
bad = greedy(g, ['a1', 'b1', 'a2', 'b2', 'a3', 'b3'])
print(max(good.values()) + 1, max(bad.values()) + 1)
```

```text
2 3
```

The graph is bipartite (2 colors suffice), but the "bad" order gives 3. The greedy upper bound is `Δ + 1`, where `Δ` is the maximum degree. The exact `χ` is found by brute force:

```python
def chromatic(adj):
    vs = sorted(adj)
    for k in range(1, len(vs) + 1):
        for assign in itertools.product(range(k), repeat=len(vs)):
            col = dict(zip(vs, assign))
            if all(col[u] != col[v] for u in vs for v in adj[u]):
                return k

K = lambda n: {i: set(range(n)) - {i} for i in range(n)}
print(chromatic(K(4)), chromatic(cyc(5)), chromatic(cyc(6)))
```

```text
4 3 2
```

The complete graph `Kₙ` needs `n` colors, an odd cycle needs 3, an even one 2. Applications: timetables (vertices are classes, edges are conflicts), register allocation in a compiler.

## Spanning trees and Cayley's formula

A **spanning tree** is a subtree containing all vertices. The number of labeled trees on `n` vertices is `n^(n−2)` (Cayley's formula):

```python
def count_trees(n):
    all_e = list(itertools.combinations(range(n), 2))
    cnt = 0
    for es in itertools.combinations(all_e, n - 1):
        a = defaultdict(set)
        for u, v in es:
            a[u].add(v)
            a[v].add(u)
        if len(a) == n and len(bfs(a, 0)) == n:
            cnt += 1
    return cnt

print([count_trees(n) for n in (2, 3, 4, 5)], [n ** (n - 2) for n in (2, 3, 4, 5)])
```

```text
[1, 3, 16, 125] [1, 3, 16, 125]
```

A minimum spanning tree in a weighted graph is found by Prim's and Kruskal's algorithms — see [algorithms](../../../algorithms/modules/09-shortest-paths-and-mst/overview.en.md).

## Planar graphs

A graph is **planar** if it can be drawn in the plane without crossing edges. For a connected planar graph **Euler's formula** holds: `V − E + F = 2`, where `F` is the number of faces (including the outer one). For the cube `8 − 12 + 6 = 2`.

It implies a bound for a simple planar graph with `V ≥ 3`: `E ≤ 3V − 6`, and for a bipartite one `E ≤ 2V − 4`. Therefore:

```python
print(10 > 3 * 5 - 6, 9 > 2 * 6 - 4)
```

```text
True True
```

`K₅` (5 vertices, 10 edges, limit 9) and `K₃,₃` (6 vertices, 9 edges, limit 8) are not planar. Kuratowski's theorem: a graph is planar if and only if it contains no subdivision of `K₅` or `K₃,₃`. The four color theorem: every planar graph can be colored with 4 colors.

## Common mistakes

- ❌ Confusing an Euler path (edges) and a Hamiltonian one (vertices) → ✅ the first is checked by degrees in linear time, the second is NP-complete.
- ❌ Checking Euler's criterion without connectivity → ✅ isolated vertices are allowed, but all edges must lie in one component.
- ❌ Treating greedy coloring as optimal → ✅ the vertex order decides; the result is at least `χ`, but not necessarily equal to it.
- ❌ Using `E ≤ 3V − 6` as a sufficient condition for planarity → ✅ it is only necessary.

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [Algorithms: graphs](../../../algorithms/modules/08-graphs/overview.en.md), [shortest paths and MST](../../../algorithms/modules/09-shortest-paths-and-mst/overview.en.md), [flows and matching](../../../algorithms/modules/16-flows-and-matching/overview.en.md), [backtracking](../../../algorithms/modules/12-backtracking/overview.en.md) (searching for Hamiltonian cycles).

## Sources

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Wikipedia: Eulerian path](https://en.wikipedia.org/wiki/Eulerian_path), [Hamiltonian path](https://en.wikipedia.org/wiki/Hamiltonian_path), [Planar graph](https://en.wikipedia.org/wiki/Planar_graph), [Cayley's formula](https://en.wikipedia.org/wiki/Cayley%27s_formula), [Kuratowski's theorem](https://en.wikipedia.org/wiki/Kuratowski%27s_theorem)
- [Python: `itertools`](https://docs.python.org/3/library/itertools.html)
