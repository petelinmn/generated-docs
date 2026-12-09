---
title: "Exercises: graph theory"
lang: en
track: theory-of-computation
kind: module
doc: exercises
slug: 04-graph-theory
part: 1
tags: [graph-theory, havel-hakimi, euler-path, graph-coloring, spanning-tree]
status: draft
updated: 2026-12-09
---

# Exercises: graph theory

🌐 [Русский](exercises.ru.md) · **English**

> Try on your own first; hints and solutions are under spoilers. Setup:

```python
import itertools
from collections import defaultdict, deque

def build(es):
    a = defaultdict(set)
    for u, v in es:
        a[u].add(v)
        a[v].add(u)
    return a

def bfs(adj, s):
    dist = {s: 0}
    q = deque([s])
    while q:
        u = q.popleft()
        for w in adj[u]:
            if w not in dist:
                dist[w] = dist[u] + 1
                q.append(w)
    return dist
```

## 1. Does such a graph exist?

Write `graphical(seq)`: given a list of degrees, decide whether a simple graph with those degrees exists. Check `[3,3,2,2,2]`, `[3,3,3]`, `[4,1,1,1,1]`, `[3,3,3,1]`.

<details><summary>Hint</summary>

The Havel–Hakimi algorithm: take the largest degree `d`, remove it and subtract 1 from the next `d` largest. If a negative number appears or there are not enough vertices, there is no graph. The sum must be even ([handshake lemma](basics.en.md#the-handshake-lemma)), but that is not enough.
</details>

<details><summary>Solution</summary>

```python
def graphical(seq):
    seq = sorted(seq, reverse=True)
    while seq:
        if seq[0] < 0 or seq[0] > len(seq) - 1:
            return False
        d = seq.pop(0)
        for i in range(d):
            seq[i] -= 1
        seq.sort(reverse=True)
        if seq and seq[-1] < 0:
            return False
    return True

print(graphical([3, 3, 2, 2, 2]), graphical([3, 3, 3]), graphical([4, 1, 1, 1, 1]), graphical([3, 3, 3, 1]))
```

```text
True False True False
```

For `[3,3,3,1]` the sum is even (10) but no graph exists: three vertices of degree 3 must each join all the other three, so the fourth would have degree 3, not 1.
</details>

## 2. Components and trees

For the graph with edges `(1,2),(2,3),(4,5),(5,6),(6,4)` find the connected components and decide which one is a tree.

<details><summary>Hint</summary>

A component with `k` vertices is a tree if it has `k − 1` edges. See [trees](basics.en.md#trees).
</details>

<details><summary>Solution</summary>

```python
es = [(1, 2), (2, 3), (4, 5), (5, 6), (6, 4)]
a = build(es)
seen = set()
for s in sorted(a):
    if s in seen:
        continue
    c = set(bfs(a, s))
    seen |= c
    m = sum(1 for u, v in es if u in c)
    print(sorted(c), "tree" if m == len(c) - 1 else "has cycle")
```

```text
[1, 2, 3] tree
[4, 5, 6] has cycle
```
</details>

## 3. The "house" in one stroke

The "house" graph has edges `(1,2),(2,3),(3,4),(4,1),(1,5),(2,5)`. Can you draw it without lifting the pencil and without repeating edges? What happens if you add the edges `(3,5)` and `(4,5)`?

<details><summary>Hint</summary>

Count the odd-degree vertices. See [Euler paths](advanced.en.md#euler-paths).
</details>

<details><summary>Solution</summary>

```python
def odd(es):
    a = build(es)
    return sorted(v for v in a if len(a[v]) % 2)

house = [(1, 2), (2, 3), (3, 4), (4, 1), (1, 5), (2, 5)]
print(odd(house), odd(house + [(3, 5), (4, 5)]))
```

```text
[1, 2] [1, 2, 3, 4]
```

Two odd vertices — an Euler path exists, running from 1 to 2 (or back). After adding the edges there are four odd vertices — it cannot be drawn.
</details>

## 4. The chromatic number of the Petersen graph

Build the Petersen graph (outer cycle `0–4`, inner "star" `5–9`, spokes `i–(i+5)`) and find its chromatic number by brute force.

<details><summary>Hint</summary>

The outer cycle is odd, so two colors are not enough. Check 3 colors by full enumeration ([coloring](advanced.en.md#vertex-coloring)).
</details>

<details><summary>Solution</summary>

```python
pet = ([(i, (i + 1) % 5) for i in range(5)]
       + [(i, i + 5) for i in range(5)]
       + [(5 + i, 5 + (i + 2) % 5) for i in range(5)])
P = build(pet)

def chromatic(adj):
    vs = sorted(adj)
    for k in range(1, len(vs) + 1):
        for assign in itertools.product(range(k), repeat=len(vs)):
            col = dict(zip(vs, assign))
            if all(col[u] != col[v] for u in vs for v in adj[u]):
                return k

print(len(pet), {len(P[v]) for v in P}, chromatic(P))
```

```text
15 {3} 3
```

15 edges, all degrees 3, `χ = 3`.
</details>

## 5. Spanning trees

Count the spanning trees of `K₄`, of `K₄` without one edge, and of the 4-cycle.

<details><summary>Hint</summary>

A spanning tree is a subset of `n − 1` edges that connects all vertices. For `K₄` expect the answer of Cayley's formula ([spanning trees](advanced.en.md#spanning-trees-and-cayleys-formula)).
</details>

<details><summary>Solution</summary>

```python
def count_spanning(es, vs):
    c = 0
    for sub in itertools.combinations(es, len(vs) - 1):
        a = build(sub)
        if len(a) == len(vs) and len(bfs(a, vs[0])) == len(vs):
            c += 1
    return c

k4 = list(itertools.combinations(range(4), 2))
print(count_spanning(k4, list(range(4))),
      count_spanning([e for e in k4 if e != (0, 1)], list(range(4))),
      count_spanning([(0, 1), (1, 2), (2, 3), (3, 0)], list(range(4))))
```

```text
16 8 4
```

The 4-cycle: remove any of the 4 edges — 4 trees.
</details>
