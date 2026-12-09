---
title: "Coping with hard problems"
lang: en
track: theory-of-computation
kind: module
doc: overview
slug: 10-coping-with-hardness
part: 3
levels: [1, 2, 3, 4]
tags: [approximation-algorithm, heuristic, fpt, parameterized-complexity, fptas, sat-solver, local-search, np-hard]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Coping with hard problems

🌐 [Русский](overview.ru.md) · **English**

## In brief

Proving that a problem is [NP-complete](../09-complexity-classes/overview.en.md) does not mean giving up on it. It means there is probably **no fast exact algorithm for all inputs**, and you must choose what to sacrifice: accuracy (an approximation algorithm, a heuristic), generality (a special case, a small parameter) or speed (an exact algorithm for small inputs). Most real hard problems are solved exactly this way.

## Key ideas

- An approximation algorithm gives a **guarantee** `ρ·OPT` on every input; a heuristic does not.
- Vertex cover is approximable within 2 (matching), set cover within `ln n` (greedy), the metric traveling salesman within 1.5.
- A parameterized algorithm (FPT) runs in `f(k)·nᶜ`: the exponential depends only on a small parameter `k`.
- A kernel (kernelization) shrinks the input to a size depending on `k`.
- An approximation scheme (PTAS, FPTAS) gives `(1 + ε)` for any `ε`; an FPTAS is also polynomial in `1/ε` (knapsack).
- Local search and metaheuristics give good answers without guarantees; SAT solvers (CDCL) solve industrial problems with millions of variables, although SAT is NP-complete.
- NP-hardness is about the worst case: instances can be easy, and small ones can be out of reach.

## Minimal example

```python
import itertools

edges = [(0, 1), (1, 2), (2, 3), (3, 4), (4, 5)]   # a path of 6 vertices

cover = set()
for a, b in edges:
    if a not in cover and b not in cover:
        cover |= {a, b}                              # take both endpoints

opt = next(k for k in range(7) for c in itertools.combinations(range(6), k)
           if all(a in c or b in c for a, b in edges))
print(len(cover), opt, len(cover) <= 2 * opt)
```

```text
6 3 True
```

The algorithm took both endpoints of each uncovered edge and got a cover of 6 vertices against an optimum of 3 — exactly twice as many, but no worse than the guarantee `2·OPT`. Checking the optimum by brute force is possible here only because the input is small.

## When to use it and when not

- ✅ After a problem has been recognized as NP-hard: choose a strategy instead of searching for a "fast exact" algorithm.
- ✅ If a quality guarantee is needed — an approximation algorithm; if the parameter is small — FPT; if the problem reduces to SAT or integer programming — a ready-made solver.
- ❌ Do not apply approximation algorithms to a problem that already lies in P (shortest path, matching, flow): an exact solution exists there.
- ❌ Do not pass off a heuristic as an algorithm with a guarantee: without a proof it is a heuristic.

## Levels of the material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | four strategies, approximation algorithms (vertex cover, set cover), heuristics and nearest neighbor |
| [2. Advanced](advanced.en.md) | FPT and kernels, PTAS and FPTAS (knapsack), metric TSP and 2-opt, SAT solvers and DPLL |
| [3. Expert](expert.en.md) | the APX hierarchy, bounds of approximability, the `W[t]` classes, ETH and UGC, CDCL, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn theory-of-computation 10 level 5` |
| 6. Tests | not created yet — `/learn theory-of-computation 10 level 6` |

## Related materials

- Prerequisites: [09 · Complexity classes](../09-complexity-classes/overview.en.md), [04 · Graph theory](../04-graph-theory/overview.en.md).
- Applications: [greedy algorithms](../../../algorithms/modules/10-greedy/overview.en.md), [backtracking](../../../algorithms/modules/12-backtracking/overview.en.md), [dynamic programming](../../../algorithms/modules/11-dynamic-programming/overview.en.md), [spanning trees](../../../algorithms/modules/09-shortest-paths-and-mst/overview.en.md).
