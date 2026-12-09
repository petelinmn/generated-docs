---
title: "Coping with hard problems: advanced"
lang: en
track: theory-of-computation
kind: module
doc: advanced
slug: 10-coping-with-hardness
part: 3
tags: [fpt, parameterized-complexity, kernelization, fptas, ptas, local-search, sat-solver, dpll, 2-opt]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Coping with hard problems: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md), [09 · Complexity classes](../09-complexity-classes/advanced.en.md) · **Time:** ~4 h

All examples were run on Python 3.15 (3.12+ will do). The code blocks continue one another within the file.

## Parameterized algorithms

The input size `n` is not the only measure of hardness. If a problem has a **parameter** `k` (the size of the sought solution, the width of a graph), the exponential part sometimes depends only on `k`. An **FPT** (fixed-parameter tractable) algorithm runs in `f(k) · nᶜ`: an arbitrary function of `k` times a polynomial in `n` with a constant degree `c`.

Vertex cover of size at most `k`: take any uncovered edge `(a, b)`. At least one of its endpoints must be in the cover — try both options and decrease `k`. The depth of the search tree is `k`, the branching is 2, hence `O(2ᵏ · m)`.

```python
import itertools, math

def vc_fpt(edges, k, calls=None):
    if calls is not None:
        calls[0] += 1
    if not edges:
        return True
    if k == 0:
        return False
    a, b = edges[0]
    for v in (a, b):
        rest = [e for e in edges if v not in e]
        if vc_fpt(rest, k - 1, calls):
            return True
    return False

pet = ([(i, (i + 1) % 5) for i in range(5)]
       + [(i, i + 5) for i in range(5)]
       + [(5 + i, 5 + (i + 2) % 5) for i in range(5)])
for k in (5, 6):
    c = [0]
    print(k, vc_fpt(pet, k, c), c[0])

path = [(i, i + 1) for i in range(2000)]
c = [0]
print(vc_fpt(path, 3, c), c[0])
```

```text
5 False 63
6 True 33
False 15
```

For the Petersen graph a cover of 5 vertices does not exist, a cover of 6 does. On a path of 2000 edges the question "are 3 vertices enough" is answered in 15 calls: the time is not exponential in `n`. This is fundamentally better than enumerating `C(n, k)` subsets, where `k` stands in the **exponent** of `n`.

### Kernelization

A **kernel** is a polynomial-time transformation that shrinks the input to a size depending only on `k` without changing the answer. For vertex cover (Buss's rule): a vertex of degree greater than `k` must be in the cover (otherwise all its neighbors would have to be taken), and if more than `k²` edges remain after that, the answer is "no" (each vertex covers at most `k` edges).

```python
def buss(edges, k):
    edges = list(edges)
    forced = set()
    changed = True
    while changed:
        changed = False
        deg = {}
        for a, b in edges:
            deg[a] = deg.get(a, 0) + 1
            deg[b] = deg.get(b, 0) + 1
        for v, dv in deg.items():
            if dv > k - len(forced):
                forced.add(v)
                edges = [e for e in edges if v not in e]
                changed = True
                break
    if len(forced) > k or len(edges) > (k - len(forced)) ** 2:
        return None          # no cover of size <= k exists
    return forced, edges

star_plus = [(0, i) for i in range(1, 50)] + [(100, 101), (101, 102)]
print(buss(star_plus, 3))
print(buss([(i, i + 1) for i in range(0, 40, 2)], 3))
```

```text
({0}, [(100, 101), (101, 102)])
None
```

A star of 49 edges shrank to one forced vertex `0` and two remaining edges. In the second example 20 disjoint edges do not fit into `k = 3` (a vertex per edge is needed): there are more than `k² = 9` edges, and the answer "no" is obtained without a search.

Important: **not every** parameter makes a problem FPT. For clique with parameter `k` no FPT algorithm is known: it is believed to be `W[1]`-hard (see the [expert level](expert.en.md)).

## Approximation schemes

The approximation ratio does not have to be a constant tied to the problem:

| Scheme | What it guarantees | Time |
|---|---|---|
| **PTAS** | for each fixed `ε > 0` a solution no worse than `(1 + ε)·OPT` (minimization) | polynomial in `n`, but the degree may depend on `ε` |
| **FPTAS** | the same | polynomial in `n` **and** `1/ε` |

An FPTAS is the strongest thing possible for an NP-hard problem (except for "strongly NP-hard" ones, which have none if `P ≠ NP`). The classical example is the knapsack: items `(weight, value)`, maximize the value in a knapsack of capacity `cap`. The exact algorithm `O(n·cap)` is [pseudo-polynomial](../09-complexity-classes/advanced.en.md#pseudo-polynomial-time). The FPTAS idea is to **round the values** and solve the problem over the sum of (rounded) values.

First, plain greedy: sorting by value density can fail.

```python
def exact_knap(items, cap):
    dp = [0] * (cap + 1)
    for w, v in items:
        for c in range(cap, w - 1, -1):
            dp[c] = max(dp[c], dp[c - w] + v)
    return dp[cap]

def naive(items, cap):
    tot = wt = 0
    for w, v in sorted(items, key=lambda it: it[1] / it[0], reverse=True):
        if wt + w <= cap:
            wt += w
            tot += v
    return tot

def greedy_knap(items, cap):
    best_single = max((v for w, v in items if w <= cap), default=0)
    return max(naive(items, cap), best_single)   # the fix gives ratio 2

bad = [(1, 2), (100, 100)]
print(exact_knap(bad, 100), naive(bad, 100), greedy_knap(bad, 100))
```

```text
100 2 100
```

Naive greedy took the item with the better ratio (1, 2) and could no longer fit the second: 2 against 100 — an error by a factor of 50. Adding "the best single item" makes greedy a 2-approximation.

Now the FPTAS: divide the values by `K = ε·vmax/n` and round down; the dynamic programming stores the minimum weight for each rounded sum.

```python
def fptas_knap(items, cap, eps):
    items = [(w, v) for w, v in items if w <= cap]
    n = len(items)
    vmax = max(v for w, v in items)
    K = eps * vmax / n
    scaled = [(w, int(v // K)) for w, v in items]
    V = sum(s for _, s in scaled)
    INF = float("inf")
    dp = [0] + [INF] * V          # dp[s] = min weight reaching scaled value s
    pick = [[] for _ in range(V + 1)]
    for i, (w, s) in enumerate(scaled):
        for t in range(V, s - 1, -1):
            if dp[t - s] + w < dp[t]:
                dp[t] = dp[t - s] + w
                pick[t] = pick[t - s] + [i]
    t = max(t for t in range(V + 1) if dp[t] <= cap)
    return sum(items[i][1] for i in pick[t])

items = [(23, 505), (26, 352), (20, 458), (18, 220), (32, 354),
         (27, 414), (29, 498), (26, 545), (30, 473), (27, 543)]
cap = 67
ex = exact_knap(items, cap)
for eps in (0.5, 0.1, 0.01):
    f = fptas_knap(items, cap, eps)
    print(eps, ex, f, f >= (1 - eps) * ex)
print(greedy_knap(items, cap))
```

```text
0.5 1270 1270 True
0.1 1270 1270 True
0.01 1270 1270 True
1183
```

On this input the FPTAS finds the optimum even at `ε = 0.5` (the guarantee is no worse than 635). Ordinary greedy gives 1183, that is 93 % of the optimum. The rounding error per item is less than `K`, in total less than `n·K = ε·vmax ≤ ε·OPT`, which gives the guarantee `(1 − ε)·OPT`. The time is `O(n³/ε)`: polynomial in `n` and `1/ε`.

## Metric traveling salesman problem

If the distances satisfy the **triangle inequality** (`d(a, c) ≤ d(a, b) + d(b, c)`, as for Euclidean points), there is a simple 2-approximation: build a minimum spanning tree ([graph algorithms](../../../algorithms/modules/09-shortest-paths-and-mst/overview.en.md)) and walk it in preorder, skipping repeated vertices.

Why `≤ 2·OPT`: the weight of the tree is at most the length of the optimal tour (remove one edge from the tour — you get a spanning tree), the walk traverses each tree edge twice, and the "shortcuts" do not lengthen the path by the triangle inequality.

```python
pts = [(0, 0), (1, 5), (5, 2), (6, 6), (8, 3), (2, 8), (9, 9), (4, 4)]
d = lambda a, b: math.dist(pts[a], pts[b])

def length(t):
    return sum(d(t[i], t[(i + 1) % len(t)]) for i in range(len(t)))

def mst_tour():
    n = len(pts)
    in_t, adj = {0}, {i: [] for i in range(n)}
    while len(in_t) < n:
        a, b = min(((a, b) for a in in_t for b in range(n) if b not in in_t),
                   key=lambda e: d(*e))
        adj[a].append(b)
        in_t.add(b)
    tour = []
    def dfs(u):
        tour.append(u)
        for v in adj[u]:
            dfs(v)
    dfs(0)
    return tour

best = min(((0,) + p for p in itertools.permutations(range(1, len(pts)))), key=length)
m = mst_tour()
print(round(length(best), 2), round(length(m), 2), round(length(m) / length(best), 3),
      length(m) <= 2 * length(best))
```

```text
34.11 38.71 1.135 True
```

Christofides's algorithm improves the ratio to 1.5 (for decades it was the best known result; in 2020 it was improved only by a negligible amount); for the **general** (non-metric) problem no constant-factor approximation is possible if `P ≠ NP` ([expert level](expert.en.md)).

### Local search: 2-opt

**Local search** starts from any solution and, while it can, replaces it with a better neighboring one. For the traveling salesman problem the "2-opt" neighborhood is: pick two edges of the tour, remove them and reconnect by reversing the segment between them.

```python
def two_opt(t):
    t = t[:]
    improved = True
    while improved:
        improved = False
        for i in range(1, len(t) - 1):
            for j in range(i + 1, len(t)):
                new = t[:i] + t[i:j + 1][::-1] + t[j + 1:]
                if length(new) < length(t) - 1e-9:
                    t, improved = new, True
    return t

o = two_opt(m)
print(round(length(m), 2), "->", round(length(o), 2), round(length(best), 2))
```

```text
38.71 -> 34.11 34.11
```

Starting from the 2-approximation (38.71), 2-opt reached the optimum 34.11. But this is a **local** optimum: the method has no guarantee. In practice: run it from different starts and accept worsening steps now and then (simulated annealing).

## SAT solvers

SAT is [NP-complete](../09-complexity-classes/advanced.en.md#the-cooklevin-theorem), but modern solvers cope with formulas of millions of variables. The basis is the DPLL algorithm: backtracking search plus **unit propagation** (if one literal remains in a clause, it must be true).

```python
def dpll(clauses, assign=None, stats=None):
    assign = dict(assign or {})
    if stats is not None:
        stats[0] += 1
    while True:                       # unit propagation
        unit, new = None, []
        for c in clauses:
            if any(assign.get(abs(l)) == (l > 0) for l in c):
                continue              # clause already satisfied
            rest = [l for l in c if abs(l) not in assign]
            if not rest:
                return None           # conflict: clause is falsified
            if len(rest) == 1:
                unit = rest[0]
            new.append(rest)
        clauses = new
        if unit is None:
            break
        assign[abs(unit)] = unit > 0
    if not clauses:
        return assign
    v = abs(clauses[0][0])
    for val in (True, False):         # branch on a variable
        r = dpll(clauses, {**assign, v: val}, stats)
        if r is not None:
            return r
    return None

print(dpll([[1, 2, 3], [-1, -2, 3], [1, -2, -3]]))
print(dpll([[1], [-1, 2], [-2]]))
```

```text
{1: True, 2: True, 3: True}
None
```

Literals are integers: `-2` means `¬x₂`. The first formula is satisfiable; the second is not: `x₁` and `x₁ → x₂` imply `x₂`, but `¬x₂` is also there. Modern solvers (CDCL) add **conflict-driven learning** (a new clause is derived from a conflict that forbids repeating the mistake), variable-selection heuristics and restarts — details are in the [expert level](expert.en.md).

But DPLL has instances it cannot crack. The **pigeonhole principle**: `n + 1` pigeons cannot be seated in `n` holes one per hole. The formula is unsatisfiable, but a simple search has to go through almost everything:

```python
def php(n):
    var = lambda p, h: p * n + h + 1
    cl = [[var(p, h) for h in range(n)] for p in range(n + 1)]
    for h in range(n):
        for p1, p2 in itertools.combinations(range(n + 1), 2):
            cl.append([-var(p1, h), -var(p2, h)])
    return cl

for n in range(2, 8):
    s = [0]
    r = dpll(php(n), None, s)
    print(n, r is None, s[0])
```

```text
2 True 3
3 True 11
4 True 47
5 True 239
6 True 1439
7 True 10079
```

The number of nodes grows roughly like a factorial. The pigeonhole principle is a well-known example: for such formulas a "resolution" solver must produce an exponentially long proof of unsatisfiability (Haken, 1985).

## Choosing a strategy

| Situation | Tool |
|---|---|
| Small parameter `k`, large `n` | FPT, kernel |
| A guarantee is needed, the triangle inequality holds | an approximation algorithm (Christofides) |
| An arbitrarily accurate solution of a numeric problem is needed | an FPTAS (knapsack) |
| The problem reduces to SAT or integer programming | a ready-made solver (CDCL SAT, MILP) |
| Just a good answer quickly | local search, simulated annealing, genetic algorithms |

## Common mistakes

- Applying the metric 2-approximation to data without the triangle inequality (for example, travel times with one-way streets): the guarantee disappears.
- Confusing `f(k)·nᶜ` and `n^f(k)`: in the second case (class XP) the parameter stands in the exponent, which is not FPT.
- Assuming an FPTAS exists for any problem: strongly NP-hard ones (for example, TSP) have none if `P ≠ NP`.
- Writing your own SAT solver instead of a ready-made one: industrial solvers (CaDiCaL, Kissat, MiniSat) are orders of magnitude faster than naive DPLL.

## Related materials

- Prerequisites: [basic theory](basics.en.md), [09 · Complexity classes: advanced](../09-complexity-classes/advanced.en.md).
- Next steps: [expert level](expert.en.md).
- Counterparts: [backtracking](../../../algorithms/modules/12-backtracking/overview.en.md), [dynamic programming](../../../algorithms/modules/11-dynamic-programming/overview.en.md), [spanning trees](../../../algorithms/modules/09-shortest-paths-and-mst/overview.en.md).

## Sources

- [Cygan et al., Parameterized Algorithms](https://www.mimuw.edu.pl/~malcin/book/parameterized-algorithms.pdf)
- [Williamson, Shmoys: The Design of Approximation Algorithms](https://www.designofapproxalgs.com/)
- [Wikipedia: Parameterized complexity](https://en.wikipedia.org/wiki/Parameterized_complexity), [Kernelization](https://en.wikipedia.org/wiki/Kernelization), [Polynomial-time approximation scheme](https://en.wikipedia.org/wiki/Polynomial-time_approximation_scheme), [Knapsack problem](https://en.wikipedia.org/wiki/Knapsack_problem), [2-opt](https://en.wikipedia.org/wiki/2-opt), [DPLL algorithm](https://en.wikipedia.org/wiki/DPLL_algorithm), [Boolean satisfiability problem: algorithms](https://en.wikipedia.org/wiki/Boolean_satisfiability_problem#Algorithms_for_solving_SAT)
- [Haken, The intractability of resolution (1985)](https://doi.org/10.1016/0304-3975(85)90144-6)
