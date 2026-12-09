---
title: "Exercises: coping with hard problems"
lang: en
track: theory-of-computation
kind: module
doc: exercises
slug: 10-coping-with-hardness
part: 3
tags: [approximation-algorithm, vertex-cover, tsp, fpt, knapsack, dpll]
status: draft
updated: 2026-12-09
---

# Exercises: coping with hard problems

🌐 [Русский](exercises.ru.md) · **English**

> Try on your own first; hints and solutions are under spoilers. Starter:

```python
import itertools
import math
import random
```

## 1. Vertex cover of a path

For the path of 6 vertices `(0,1),(1,2),…,(4,5)` find the size of the cover built by the 2-approximation and the optimal size.

<details><summary>Hint</summary>

The algorithm takes both endpoints of every edge not yet covered. See [vertex cover](basics.en.md#vertex-cover-ratio-2).
</details>

<details><summary>Solution</summary>

```python
def approx_vc(edges):
    cover = set()
    for a, b in edges:
        if a not in cover and b not in cover:
            cover |= {a, b}
    return cover

def exact_vc(n, edges):
    for k in range(n + 1):
        for c in itertools.combinations(range(n), k):
            s = set(c)
            if all(a in s or b in s for a, b in edges):
                return k

path6 = [(i, i + 1) for i in range(5)]
print(len(approx_vc(path6)), exact_vc(6, path6))
```

```text
6 3
```

Exactly twice: the bound 2 is attained.
</details>

## 2. Nearest neighbor from different starts

Run "nearest neighbor" from every city on the 8 points and compare the best result with the optimum 34.11.

<details><summary>Hint</summary>

The heuristic depends on the starting city; run it 8 times. See [heuristics](basics.en.md#heuristics).
</details>

<details><summary>Solution</summary>

```python
pts = [(0, 0), (1, 5), (5, 2), (6, 6), (8, 3), (2, 8), (9, 9), (4, 4)]
d = lambda a, b: math.dist(pts[a], pts[b])

def length(t):
    return sum(d(t[i], t[(i + 1) % len(t)]) for i in range(len(t)))

def nn(start):
    t, left = [start], set(range(len(pts))) - {start}
    while left:
        nxt = min(left, key=lambda j: d(t[-1], j))
        t.append(nxt)
        left.remove(nxt)
    return t

res = [round(length(nn(s)), 2) for s in range(len(pts))]
print(res, min(res))
```

```text
[39.77, 39.77, 35.47, 38.13, 36.35, 40.55, 43.89, 34.24] 34.24
```

The best start (city 7) gave 34.24 — almost the optimum, the worst (city 6) gave 43.89. Repeated runs from different points are a simple way to improve a heuristic.
</details>

## 3. The cover itself, not just its size

Modify the FPT search tree so that it returns a cover of size at most `k` (or `None`). Test it on the Petersen graph with `k = 6` and `k = 5`.

<details><summary>Hint</summary>

Return a set of vertices; at each step add the chosen vertex to the result of the recursive call. See [parameterized algorithms](advanced.en.md#parameterized-algorithms).
</details>

<details><summary>Solution</summary>

```python
def vc_cover(edges, k):
    if not edges:
        return set()
    if k == 0:
        return None
    a, b = edges[0]
    for v in (a, b):
        r = vc_cover([e for e in edges if v not in e], k - 1)
        if r is not None:
            return r | {v}
    return None

pet = ([(i, (i + 1) % 5) for i in range(5)]
       + [(i, i + 5) for i in range(5)]
       + [(5 + i, 5 + (i + 2) % 5) for i in range(5)])
c = vc_cover(pet, 6)
print(len(c), all(a in c or b in c for a, b in pet), vc_cover(pet, 5))
```

```text
6 True None
```

For `k = 6` a cover of 6 vertices is found and the check passes; for `k = 5` there is no cover.
</details>

## 4. Checking the knapsack guarantee

Check on 1000 random inputs (`random.Random(1)`) that the greedy algorithm "by value density + the best single item" is no worse than `OPT / 2`, and compare it with naive greedy without the single item.

<details><summary>Hint</summary>

For each input compute the exact optimum by dynamic programming and the ratio `OPT / answer`; take the maximum. See [approximation schemes](advanced.en.md#approximation-schemes).
</details>

<details><summary>Solution</summary>

```python
def exact_knap(items, cap):
    dp = [0] * (cap + 1)
    for w, v in items:
        for x in range(cap, w - 1, -1):
            dp[x] = max(dp[x], dp[x - w] + v)
    return dp[cap]

def naive(items, cap):
    tot = wt = 0
    for w, v in sorted(items, key=lambda it: it[1] / it[0], reverse=True):
        if wt + w <= cap:
            wt += w
            tot += v
    return tot

def greedy_knap(items, cap):
    return max(naive(items, cap), max((v for w, v in items if w <= cap), default=0))

rng = random.Random(1)
worst = worst_naive = 1.0
for _ in range(1000):
    items = [(rng.randint(1, 30), rng.randint(1, 50)) for _ in range(rng.randint(2, 8))]
    cap = rng.randint(10, 60)
    ex = exact_knap(items, cap)
    if ex:
        worst = max(worst, ex / greedy_knap(items, cap))
        worst_naive = max(worst_naive, ex / max(naive(items, cap), 1))
print(worst <= 2, round(worst, 3), round(worst_naive, 3))
```

```text
True 1.765 2.438
```

With the single item the worst ratio is 1.765 (< 2, as guaranteed); naive greedy gave 2.438: it has no guarantee.
</details>

## 5. What unit propagation gives

Add a flag `up` to `dpll` that disables unit propagation, and compare the number of nodes for `php(3..5)` and for the chain `x₁, x₁→x₂, …, x₂₉→x₃₀, ¬x₃₀`.

<details><summary>Hint</summary>

In the propagation loop remember a unit clause only when `up = True`. The definition of `php` is from the [advanced level](advanced.en.md#sat-solvers).
</details>

<details><summary>Solution</summary>

```python
def dpll(clauses, assign=None, stats=None, up=True):
    assign = dict(assign or {})
    if stats is not None:
        stats[0] += 1
    while True:
        unit, new = None, []
        for c in clauses:
            if any(assign.get(abs(l)) == (l > 0) for l in c):
                continue
            rest = [l for l in c if abs(l) not in assign]
            if not rest:
                return None
            if len(rest) == 1 and up:
                unit = rest[0]
            new.append(rest)
        clauses = new
        if unit is None:
            break
        assign[abs(unit)] = unit > 0
    if not clauses:
        return assign
    v = abs(clauses[0][0])
    for val in (True, False):
        r = dpll(clauses, {**assign, v: val}, stats, up)
        if r is not None:
            return r
    return None

def php(n):
    var = lambda p, h: p * n + h + 1
    cl = [[var(p, h) for h in range(n)] for p in range(n + 1)]
    for h in range(n):
        for p1, p2 in itertools.combinations(range(n + 1), 2):
            cl.append([-var(p1, h), -var(p2, h)])
    return cl

for n in (3, 4, 5):
    a, b = [0], [0]
    dpll(php(n), None, a, True)
    dpll(php(n), None, b, False)
    print(n, a[0], b[0])

chain = [[1]] + [[-i, i + 1] for i in range(1, 30)] + [[-30]]
a, b = [0], [0]
dpll(chain, None, a, True)
dpll(chain, None, b, False)
print(a[0], b[0])
```

```text
3 11 97
4 47 521
5 239 3261
1 61
```

Without propagation the number of nodes on the pigeonhole principle is 9–14 times higher, while on the chain of implications the solver with propagation needs a single node (everything is derived without branching), and without it, 61.
</details>
