---
title: "Coping with hard problems: basics"
lang: en
track: theory-of-computation
kind: module
doc: basics
slug: 10-coping-with-hardness
part: 3
tags: [approximation-algorithm, heuristic, vertex-cover, set-cover, tsp, np-hard, greedy]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Coping with hard problems: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [09 · Complexity classes](../09-complexity-classes/overview.en.md), [greedy algorithms](../../../algorithms/modules/10-greedy/overview.en.md) · **Time:** ~3 h

All examples were run on Python 3.15 (3.12+ will do).

## Why this matters

Proving NP-completeness is not the end of the work but the start of choosing a strategy. The problem still has to be solved: schedules, routes and cargo layouts do not vanish because they are NP-hard. NP-hardness only says that there is probably **no fast exact algorithm for all inputs**. But you can give up one of the requirements — speed, accuracy, generality or guarantees:

| What we give up | What we get | Example |
|---|---|---|
| speed | an exact algorithm usable for small inputs | brute force with pruning, dynamic programming over subsets |
| accuracy | a fast algorithm with a **guarantee** on the deviation from the optimum | an approximation algorithm: the answer is at most twice the optimum |
| generality | a fast and exact algorithm for a **subclass** of inputs | 2-SAT instead of 3-SAT, trees instead of arbitrary graphs |
| guarantees | a fast algorithm that is "usually good" | a heuristic: nearest neighbor, local search |

This map is the basis of the module: the basic level introduces approximation algorithms and heuristics, the [advanced level](advanced.en.md) introduces parameterization, approximation schemes and SAT solvers.

## Approximation algorithms

An algorithm is **ρ-approximate** if, for a minimization problem, it always returns a solution no worse than `ρ · OPT`, where `OPT` is the optimum (for maximization, no worse than `OPT / ρ`). The number `ρ` is called the **approximation ratio**. It is a guarantee for **every** input, not an average.

### Vertex cover: ratio 2

A vertex cover is a set of vertices touching all edges ([an NP-complete problem](../09-complexity-classes/advanced.en.md#the-chain-3-sat-to-independent-set-to-clique)). A simple idea: take any edge that is not yet covered and put **both** of its endpoints into the cover.

```python
import itertools, math

# Petersen graph: 10 vertices, 15 edges
pet = ([(i, (i + 1) % 5) for i in range(5)]
       + [(i, i + 5) for i in range(5)]
       + [(5 + i, 5 + (i + 2) % 5) for i in range(5)])

def exact_vc(n, edges):
    for k in range(n + 1):
        for c in itertools.combinations(range(n), k):
            s = set(c)
            if all(a in s or b in s for a, b in edges):
                return k

def approx_vc(edges):
    cover = set()
    for a, b in edges:
        if a not in cover and b not in cover:
            cover |= {a, b}   # take both endpoints of an uncovered edge
    return cover

c = approx_vc(pet)
print(exact_vc(10, pet), len(c), sorted(c))
```

```text
6 10 [0, 1, 2, 3, 4, 5, 6, 7, 8, 9]
```

The optimum is 6, the algorithm returned 10 ≤ 2·6 = 12. Why this always holds: the chosen edges share no vertices (they form a matching), and any cover needs **at least one** vertex from each such edge, so `OPT ≥ k`, where `k` is the number of chosen edges, while our cover has `2k` vertices. Hence `2k ≤ 2·OPT`.

Improving the ratio 2 to `2 − ε` is not known to be possible: under the unique games conjecture it is impossible, see the [expert level](expert.en.md).

### Set cover: greedy and the logarithm

The task: choose the fewest sets whose union contains the whole "universe". The greedy strategy: each time take the set covering the most still-uncovered elements.

```python
def greedy_cover(universe, sets):
    left, chosen = set(universe), []
    while left:
        name = max(sets, key=lambda k: len(sets[k] & left))
        chosen.append(name)
        left -= sets[name]
    return chosen

def opt_cover(universe, sets):
    names = list(sets)
    for k in range(1, len(names) + 1):
        for c in itertools.combinations(names, k):
            if set().union(*(sets[x] for x in c)) >= universe:
                return list(c)

U = set(range(1, 29))
def cols(a, b):
    return set(range(1 + a, 1 + b)) | set(range(15 + a, 15 + b))

sets = {"R1": set(range(1, 15)), "R2": set(range(15, 29)),
        "X1": cols(0, 8), "X2": cols(8, 12), "X3": cols(12, 14)}
print(greedy_cover(U, sets), opt_cover(U, sets))
```

```text
['X1', 'X2', 'X3'] ['R1', 'R2']
```

The greedy algorithm took three "decoy" sets instead of the two rows. For a universe of size `n` it is guaranteed to be no worse than `H(n) ≈ ln n` times the optimum, and this bound cannot be substantially improved (if `P ≠ NP`): greedy is almost the best possible here.

## Heuristics

A **heuristic** is an algorithm without a proved guarantee that usually gives a good answer in practice. A typical example is the traveling salesman problem: build the shortest closed route through all cities ([NP-hard](../09-complexity-classes/expert.en.md#reference)). The "nearest neighbor" heuristic: from the current city go to the nearest unvisited one.

```python
pts = [(0, 0), (1, 5), (5, 2), (6, 6), (8, 3), (2, 8), (9, 9), (4, 4)]
d = lambda a, b: math.dist(pts[a], pts[b])

def length(t):
    return sum(d(t[i], t[(i + 1) % len(t)]) for i in range(len(t)))

def nn(start=0):
    t, left = [start], set(range(len(pts))) - {start}
    while left:
        nxt = min(left, key=lambda j: d(t[-1], j))
        t.append(nxt)
        left.remove(nxt)
    return t

best = min(((0,) + p for p in itertools.permutations(range(1, len(pts)))), key=length)
print(round(length(nn()), 2), round(length(best), 2), round(length(nn()) / length(best), 3))
```

```text
39.77 34.11 1.166
```

On 8 cities the heuristic gives a route 16.6 % longer than the optimum, but it runs in `O(n²)`, while brute force grows as `(n − 1)!` ([the gotcha about the number of routes](../09-complexity-classes/expert.en.md#2-the-number-of-traveling-salesman-routes)). But **there are no guarantees**: there is no constant bounding the error; in the worst case the ratio of the length to the optimum grows with the number of cities (for the metric case, as `log n`, Rosenkrantz, Stearns, Lewis, 1977).

| | Approximation algorithm | Heuristic |
|---|---|---|
| Guarantee on the worst input | yes (`ρ`) | no |
| Proof | required | not required |
| In practice | sometimes worse than heuristics | often better |

## Which strategy when

- The input is small (tens of elements) — exact brute force with pruning or dynamic programming.
- A quality guarantee is needed — an approximation algorithm.
- Just a "good enough" answer on a large input is needed — a heuristic or local search ([advanced level](advanced.en.md)).
- Inputs have structure — look for a **special case** that lies in P (a tree, small width, small `k`).

## Common mistakes

- Thinking that an approximation algorithm is "approximately exact": ratio 2 allows an answer twice as bad as the optimum.
- Passing off a heuristic as an algorithm with a guarantee. If the guarantee is not proved, it is a heuristic.
- Solving approximately what can be solved exactly: first check whether your special case lies in P (shortest path, matching, flow).

## What next

[Advanced level](advanced.en.md): parameterized algorithms, approximation schemes (FPTAS), local search and SAT solvers.

## Related materials

- Prerequisites: [09 · Complexity classes](../09-complexity-classes/overview.en.md), [04 · Graph theory](../04-graph-theory/overview.en.md).
- Counterparts in other tracks: [greedy algorithms](../../../algorithms/modules/10-greedy/overview.en.md), [backtracking](../../../algorithms/modules/12-backtracking/overview.en.md), [dynamic programming](../../../algorithms/modules/11-dynamic-programming/overview.en.md).

## Sources

- [Williamson, Shmoys: The Design of Approximation Algorithms](https://www.designofapproxalgs.com/)
- [Wikipedia: Approximation algorithm](https://en.wikipedia.org/wiki/Approximation_algorithm), [Vertex cover](https://en.wikipedia.org/wiki/Vertex_cover), [Set cover problem](https://en.wikipedia.org/wiki/Set_cover_problem), [Nearest neighbour algorithm](https://en.wikipedia.org/wiki/Nearest_neighbour_algorithm), [Travelling salesman problem: heuristic algorithms](https://en.wikipedia.org/wiki/Travelling_salesman_problem#Heuristic_and_approximation_algorithms)
