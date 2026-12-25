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
updated: 2026-12-24
---

# Coping with hard problems: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [09 · Complexity classes](../09-complexity-classes/overview.en.md), [greedy algorithms](../../../algorithms/modules/10-greedy/overview.en.md) · **Time:** ~3 h

## What this module is about

[Module 09](../09-complexity-classes/basics.en.md) found that for NP-complete problems a fast exact algorithm most likely does not exist. This module answers a practical question: what to do when a problem must still be solved. By the end of the module the reader can:

- choose between exact search, an approximation algorithm, a heuristic and a special case;
- read an approximation ratio and understand what it guarantees;
- improve a found solution with local search;
- notice when a problem lies in P thanks to the structure of the input.

## The model: “fast, exact, universal — pick two”

As in a renovation (“fast, cheap, good”), for an NP-hard problem one cannot get speed, accuracy and operation on any input all at once. The table in the section “Why this matters” below lists four compromises; the choice depends on input size and the price of a mistake. An **approximation algorithm** returns a solution no worse than `ρ·OPT` for any input; a **heuristic** usually gives a good answer without a guarantee; **local search** takes a ready solution and improves it with small changes as long as possible; a **special case** is a subclass of inputs (a tree, small width) where the problem lies in P.

```mermaid
flowchart TD
  S["NP-hard problem"] --> Q1{"small input?"}
  Q1 -->|yes| X["exact search / DP"]
  Q1 -->|no| Q2{"special structure?"}
  Q2 -->|yes| P["special-case algorithm (P)"]
  Q2 -->|no| Q3{"guarantee needed?"}
  Q3 -->|yes| A["approximation algorithm"]
  Q3 -->|no| H["heuristic + local search"]
```

## Preparation

Python 3.12 or newer is needed; the example runs with `python app.py` and needs no libraries. The exact search for 8 cities and 9 items takes fractions of a second.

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

## A scenario: packing, local search and a special case in P

Three techniques on practical tasks. Packing items into bins of capacity 10: the simple greedy strategy “first fit” is compared with its variant “largest first” and with the exact optimum (a search with pruning). The 2-opt local search improves the traveling-salesman tour found by the “nearest neighbour” heuristic of this module: it reverses segments of the tour while that shortens it. For vertex cover on a tree, a special case, a greedy pass from the leaves is enough, and the result is checked against exact search.

`app.py`:

```python
import itertools
import math

# 1. Bin packing: first-fit versus first-fit decreasing versus the exact optimum
items = [3, 6, 2, 4, 2, 5, 5, 5, 7]
CAP = 10

def first_fit(sizes):
    bins = []
    for s in sizes:
        for b in bins:
            if sum(b) + s <= CAP:
                b.append(s)
                break
        else:
            bins.append([s])
    return bins

def optimum(sizes):
    """Exact search: the smallest number of bins for which an assignment exists."""
    sizes = sorted(sizes, reverse=True)
    def fits(k):
        loads = [0] * k
        def place(i):
            if i == len(sizes):
                return True
            seen = set()
            for j in range(k):
                if loads[j] + sizes[i] <= CAP and loads[j] not in seen:
                    seen.add(loads[j])
                    loads[j] += sizes[i]
                    if place(i + 1):
                        return True
                    loads[j] -= sizes[i]
            return False
        return place(0)
    k = math.ceil(sum(sizes) / CAP)
    while not fits(k):
        k += 1
    return k

print("lower bound:", math.ceil(sum(items) / CAP))
print("first fit:", len(first_fit(items)), "| decreasing:", len(first_fit(sorted(items, reverse=True))),
      "| optimum:", optimum(items))

# 2. Local search: 2-opt repairs a nearest-neighbour tour by reversing segments
pts = [(0, 0), (1, 5), (5, 2), (6, 6), (8, 3), (2, 8), (9, 9), (4, 4)]
d = lambda a, b: math.dist(pts[a], pts[b])
length = lambda t: sum(d(t[i], t[(i + 1) % len(t)]) for i in range(len(t)))

def nearest(start=0):
    tour, left = [start], set(range(len(pts))) - {start}
    while left:
        nxt = min(left, key=lambda j: d(tour[-1], j))
        tour.append(nxt); left.remove(nxt)
    return tour

def two_opt(tour):
    improved, steps = True, 0
    while improved:
        improved = False
        for i, j in itertools.combinations(range(1, len(tour)), 2):
            candidate = tour[:i] + tour[i:j + 1][::-1] + tour[j + 1:]
            if length(candidate) < length(tour) - 1e-9:
                tour, improved, steps = candidate, True, steps + 1
    return tour, steps

best = min(((0,) + p for p in itertools.permutations(range(1, len(pts)))), key=length)
start = nearest()
better, steps = two_opt(start)
print(f"nearest: {length(start):.2f} | 2-opt: {length(better):.2f} after {steps} improvements | optimum: {length(best):.2f}")

# 3. A special case in P: on a tree, taking the parent of every uncovered edge from the leaves up is exact
def tree_vertex_cover(parent):
    depth = {0: 0}
    for v in sorted(parent):                      # parents have smaller numbers than children here
        depth[v] = depth[parent[v]] + 1
    cover = set()
    for v in sorted(parent, key=lambda x: -depth[x]):
        if v not in cover and parent[v] not in cover:
            cover.add(parent[v])                  # edge (v, parent) is uncovered: take the parent
    return cover

tree = {1: 0, 2: 0, 3: 1, 4: 1, 5: 2, 6: 2, 7: 3}
edges = [(v, p) for v, p in tree.items()]
exact = min(k for k in range(9) for c in itertools.combinations(range(8), k)
            if all(a in c or b in c for a, b in edges))
print("tree cover:", sorted(tree_vertex_cover(tree)), "| exact size:", exact)
```

```text
lower bound: 4
first fit: 5 | decreasing: 4 | optimum: 4
nearest: 39.77 | 2-opt: 34.11 after 4 improvements | optimum: 34.11
tree cover: [1, 2, 3] | exact size: 3
```

### Walkthrough

- The lower bound is `⌈sum / capacity⌉ = 4` bins: fewer is impossible by any method. “First fit” in arrival order used 5 bins, “largest first” used 4, which matched the optimum. The same greedy idea with presorting gives a better result; “largest first” has a known guarantee of at most `11/9·OPT + 6/9` bins ([Johnson, 1973](https://en.wikipedia.org/wiki/Bin_packing_problem)).
- Starting from the “nearest neighbour” tour of length 39.77, the 2-opt local search came in 4 improvements to 34.11 — the length of the optimal tour found by trying all `7!` permutations. On a small input it turned out optimal, but in general 2-opt guarantees only a local minimum: no segment reversal improves further, and the global optimum may be farther away. A local-search heuristic is started from several initial tours.
- On a tree the greedy pass “if an edge is not covered, take the parent” from the leaves gives the cover `[1, 2, 3]` of size 3, and exact search confirms that it cannot be smaller. Vertex cover on arbitrary graphs is NP-hard while on trees it is solved in linear time: a special structure of the input removes the hardness.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| routes, schedules, packing on hundreds of items | a heuristic + local search | exact search |
| a quality guarantee is needed (contract terms) | an approximation algorithm with a proved `ρ` | a heuristic with no estimate |
| the input is a tree, a small graph, a small parameter | a special-case algorithm | a general approximation algorithm |
| few inputs (up to tens), high price of a mistake | an exact algorithm (pruning, DP) | approximation |
| the solution must be optimal and the input is large | a SAT/ILP solver | your own search |
| the task is in P (shortest path, matching) | an exact polynomial algorithm | approximation: “extra” inaccuracy |

Comparison with analogues: Greedy strategies, backtracking and dynamic programming from [algorithms](../../../algorithms/modules/10-greedy/overview.en.md) are the tools of this module; in [Python](../../../python/overview.en.md) ready-made solvers (OR-Tools, PuLP) solve schedules and routes without your own search. For packing, container layout and scheduling, the pod scheduler in [Kubernetes](../../../kubernetes/overview.en.md) uses a heuristic, not the optimum, because a decision is needed within fractions of a second. The [complexity classes](../09-complexity-classes/overview.en.md) serve to assess how hard a task is; the theoretical limits of approximation are in the [expert level](expert.en.md). The same compromises arise in [distributed systems](../../../distributed-systems/overview.en.md): exact consensus is expensive, so weaker guarantees are used.

> ⚠️ Verify: the estimate `11/9·OPT + 6/9` for “largest first” is taken from the Wikipedia article on bin packing and was not checked against the original paper; the heuristics of the Kubernetes scheduler were not verified by running.

## Try it yourself

1. Run `two_opt(list(range(8)))` (a tour in the order of numbers). Does the search reach the optimum?
2. Set the capacity `CAP = 12` after the definitions. What do “first fit” and “largest first” become?
3. Replace the tree with the chain `{1: 0, 2: 1, 3: 2}`. What cover does `tree_vertex_cover` return?

<details>
<summary>Answers</summary>

1. Yes: the length 45.44 shortens to 34.11 in 8 improvements, that is to the optimum. From the better starting point (nearest neighbour) 4 improvements were needed. The quality of the initial solution affects the number of steps, and the final result may depend on the start.
2. Both give 4 bins, which is the optimum: the item sum 39 at capacity 12 gives the lower bound 4. The looser the capacity, the easier the packing, and the difference between the greedy orders disappears.
3. It returns `{0, 2}`: the lowest leaf 3 adds its parent 2, then vertex 1 with an uncovered edge to the root adds 0. Size 2 is the optimum for a chain of four vertices.

</details>

## Summary

- NP-hardness does not cancel the task: one can give up speed, accuracy, universality or guarantees.
- An approximation algorithm guarantees `ρ·OPT` on any input; a heuristic gives no guarantee but is often better in practice.
- Local search (for example, 2-opt) improves a ready solution to a local minimum; it does not guarantee the global optimum.
- A special structure of the input (a tree, small width, small `k`) can move the task into P.
- First check whether the task is solved exactly in polynomial time and only then approximate.

**Next:** this completes the main course on the theory of computation; the next steps are the [advanced level](advanced.en.md) on parameterized algorithms, approximation schemes and SAT solvers, and [algorithms](../../../algorithms/overview.en.md), where these ideas are applied in code.

## Related materials

- Prerequisites: [09 · Complexity classes](../09-complexity-classes/overview.en.md), [04 · Graph theory](../04-graph-theory/overview.en.md).
- Counterparts in other tracks: [greedy algorithms](../../../algorithms/modules/10-greedy/overview.en.md), [backtracking](../../../algorithms/modules/12-backtracking/overview.en.md), [dynamic programming](../../../algorithms/modules/11-dynamic-programming/overview.en.md).

## Sources

- [Williamson, Shmoys: The Design of Approximation Algorithms](https://www.designofapproxalgs.com/)
- [Wikipedia: Approximation algorithm](https://en.wikipedia.org/wiki/Approximation_algorithm), [Vertex cover](https://en.wikipedia.org/wiki/Vertex_cover), [Set cover problem](https://en.wikipedia.org/wiki/Set_cover_problem), [Nearest neighbour algorithm](https://en.wikipedia.org/wiki/Nearest_neighbour_algorithm), [Travelling salesman problem: heuristic algorithms](https://en.wikipedia.org/wiki/Travelling_salesman_problem#Heuristic_and_approximation_algorithms)
