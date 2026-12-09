---
title: "Coping with hard problems: expert"
lang: en
track: theory-of-computation
kind: module
doc: expert
slug: 10-coping-with-hardness
part: 3
tags: [apx, inapproximability, w-hierarchy, eth, cdcl, held-karp, unique-games, interview]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Coping with hard problems: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory · **Time:** ~3 h

Examples were run on Python 3.15.

## Reference

### The hierarchy of optimization classes

For NP optimization problems (`NPO`) the following nesting of classes is accepted (all inclusions are strict if `P ≠ NP`):

`PO ⊂ FPTAS ⊂ PTAS ⊂ APX ⊂ NPO`

| Class | Meaning | Example |
|---|---|---|
| PO | exactly in polynomial time | shortest path |
| FPTAS | `(1 + ε)` in time polynomial in both `n` and `1/ε` | knapsack |
| PTAS | `(1 + ε)` in time polynomial in `n` for fixed `ε` | Euclidean traveling salesman (Arora's scheme) |
| APX | approximation with a constant ratio | vertex cover, metric TSP, MAX-3SAT |
| NPO | everything else | general traveling salesman, clique |

### Approximability of well-known problems

| Problem | Best known algorithm | What is known about the lower bound |
|---|---|---|
| Vertex cover | 2 (matching) | NP-hard to do better than 1.36 (Dinur, Safra, 2005); better than `2 − ε` is impossible under the unique games conjecture |
| Set cover | `ln n` (greedy) | NP-hard to do better than `(1 − ε)·ln n` (Dinur, Steurer, 2014) |
| Metric TSP | 1.5 (Christofides–Serdyukov) | NP-hard to do better than some constant > 1 |
| General TSP | — | no approximation with ratio `f(n)` if `P ≠ NP` (Sahni, Gonzalez, 1976) |
| MAX-3SAT | 7/8 (a random assignment) | NP-hard to do better than `7/8 + ε` (Håstad, 2001) |
| Clique / independent set | barely nontrivial `n / polylog n` | NP-hard to do better than `n^(1−ε)` for any `ε > 0` |
| Knapsack | FPTAS | — |

### Parameterized classes

| Class | Time | Examples |
|---|---|---|
| FPT | `f(k) · nᶜ` | vertex cover, finding a path of length `k` |
| `W[1]` | believed to be wider than FPT | clique, independent set (parameter `k`) |
| `W[2]` | above `W[1]` | dominating set |
| XP | `n^f(k)` | everything in `W[t]` lies in XP |

The nesting is `FPT ⊆ W[1] ⊆ W[2] ⊆ … ⊆ XP`. It is accepted that `FPT ≠ W[1]` (an analog of `P ≠ NP`); then a `W[1]`-hard problem has no FPT algorithm.

### Hypotheses about running time

| Hypothesis | Statement |
|---|---|
| ETH (Exponential Time Hypothesis) | 3-SAT cannot be solved in time `2^(o(n))` |
| SETH | for every `ε > 0` there is a `k` for which `k`-SAT cannot be solved in `(2 − ε)ⁿ` |
| UGC (Unique Games Conjecture) | the unique games problem is hard to approximate; a consequence is tight bounds for vertex cover and MAX-CUT |

ETH gives conditional lower bounds: for example, it implies that vertex cover cannot be solved in `2^(o(k))·nᶜ`.

## Internals

**CDCL (conflict-driven clause learning).** A modern SAT solver is DPLL with four additions:

1. **Conflict-driven learning.** When propagation leads to a conflict, the solver analyzes the **implication graph**, derives a new clause (a consequence of the formula) and adds it: the same mistake is not repeated.
2. **Non-chronological backtracking** — a jump straight back to the level where the cause of the conflict lies, not one step.
3. **A selection heuristic** (VSIDS): raises the "activity" of variables that took part in conflicts.
4. **Restarts** and **watched literals**: unit propagation without scanning all clauses.

**Exact algorithms with a smaller exponent.** The Held–Karp dynamic programming solves TSP in `O(n²·2ⁿ)`: the state is the set of visited cities and the last city. It is much better than `(n − 1)!`, although still exponential.

**Integer programming.** The problem is formulated as a linear one with integer variables and handed to a solver (branch and bound + cutting planes). For TSP and covering problems this is the main industrial approach.

## Gotchas

### 1. Ratio 2 is an exact guarantee, not a reserve

```python
edges = [(2 * i, 2 * i + 1) for i in range(5)]   # a perfect matching
cover = set()
for a, b in edges:
    if a not in cover and b not in cover:
        cover |= {a, b}
print(len(cover), "vs optimum", len(edges))
```

```text
10 vs optimum 5
```

Five disjoint edges: the optimum is one vertex per edge (5), while the algorithm takes both endpoints (10). The bound 2 cannot be improved for the algorithm itself — it is attained.

### 2. A random assignment already gives 7/8

```python
import itertools, math
from fractions import Fraction

clauses = [(1, 2, 3), (-1, -2, 3), (1, -2, -3), (2, 3, 4), (-1, 3, -4)]
n = 4
tot = 0
for bits in itertools.product((False, True), repeat=n):
    tot += sum(any(bits[abs(l) - 1] == (l > 0) for l in c) for c in clauses)
print(Fraction(tot, 2**n * len(clauses)))
```

```text
7/8
```

A disjunction of three distinct variables is false in exactly one case out of eight, so on average over all assignments `7/8` of the clauses are satisfied — for any formula with three **distinct** variables in each clause. Doing better than 7/8 is NP-hard (Håstad): a random choice is optimal in the worst case.

### 3. Held–Karp versus brute force

```python
def held_karp(dist):
    n = len(dist)
    C = {(1 << k, k): (dist[0][k], 0) for k in range(1, n)}
    for size in range(2, n):
        for sub in itertools.combinations(range(1, n), size):
            bits = sum(1 << k for k in sub)
            for k in sub:
                prev = bits & ~(1 << k)
                C[(bits, k)] = min((C[(prev, m)][0] + dist[m][k], m) for m in sub if m != k)
    bits = (1 << n) - 2
    return min(C[(bits, k)][0] + dist[k][0] for k in range(1, n))

pts = [(0, 0), (1, 5), (5, 2), (6, 6), (8, 3), (2, 8), (9, 9), (4, 4)]
D = [[math.dist(a, b) for b in pts] for a in pts]
print(round(held_karp(D), 2))
print([(n, n * n * 2 ** n, math.factorial(n - 1) // 2) for n in (8, 12, 16, 20)])
```

```text
34.11
[(8, 16384, 2520), (12, 589824, 19958400), (16, 16777216, 653837184000), (20, 419430400, 60822550204416000)]
```

The optimum 34.11 matched the brute force. At `n = 8` the formula `n²·2ⁿ` is even worse than brute force, but at `n = 20` it is 4·10⁸ against 6·10¹⁶. An exponential algorithm with a better base lets you solve problems out of reach of brute force.

### 4. FPT versus XP: where the parameter stands

```python
import math
print([(k, math.comb(2000, k), 2**k * 2000) for k in (3, 5, 10)])
```

```text
[(3, 1331334000, 16000), (5, 265335665000400, 64000), (10, 275898785946005613288829800, 2048000)]
```

Enumerating `C(n, k)` subsets is `n^k`: the parameter in the exponent, class XP. A search tree `2ᵏ·n` is FPT. At `k = 10` the difference is about 3·10²⁶ against 2·10⁶. But when `k` is of the order of `n`, the exponential `2ᵏ` ruins FPT anyway: it is useful **when the parameter is small**.

### 5. NP-hardness is about the worst case, not about an instance

A scheduler can solve an "NP-complete" problem with thousands of variables every day in milliseconds if the input structure is favorable (SAT solvers in hardware verification). Hardness is a property of a family of problems, not of every input. The converse is also true: a small but "tight" instance (the pigeonhole principle from the [advanced level](advanced.en.md#sat-solvers)) can be beyond reach.

## Trade-offs and alternatives

| Approach | Quality guarantee | Time guarantee | When |
|---|---|---|---|
| Exact brute force / branch and bound | the optimum | none | small inputs, accuracy needed |
| Approximation algorithm | `ρ` | polynomial | a guarantee is needed |
| FPTAS | `1 + ε` | polynomial | numeric problems (knapsack) |
| FPT | the optimum | `f(k)·nᶜ` | small parameter |
| SAT / MILP solver | the optimum or a good answer | none | reduces to SAT/ILP |
| Heuristic / metaheuristic | none | as you wish | large input, "good enough" |
| Randomized algorithms | on average | polynomial | MAX-SAT, MAX-CUT |

## Interview questions

<details><summary>1. An NP-hard problem: what to do in practice?</summary>

Give up one of the requirements: accuracy (an approximation algorithm or a heuristic), generality (a special case in P, a small parameter) or speed (an exact algorithm for small inputs).
</details>

<details><summary>2. What is an approximation ratio?</summary>

A guarantee: for minimization the answer is no worse than `ρ·OPT` on any input. It is the worst case, not an average.
</details>

<details><summary>3. Give a 2-approximation for vertex cover.</summary>

While there is an uncovered edge, take both of its endpoints. The chosen edges form a matching of size `k`: the optimum needs at least `k` vertices, while the cover has `2k`.
</details>

<details><summary>4. Trick: can greedy for set cover be improved?</summary>

Not substantially: if `P ≠ NP`, nothing better than `(1 − ε)·ln n` can be achieved (Dinur, Steurer). Greedy is almost optimal.
</details>

<details><summary>5. How does FPT differ from XP?</summary>

FPT: `f(k)·nᶜ` — the parameter does not affect the degree of `n`; XP: `n^f(k)` — it does. For clique there is an XP algorithm `n^k`, but no FPT algorithm is known.
</details>

<details><summary>6. What is an FPTAS and for which problems does it exist?</summary>

A scheme that gives a `(1 + ε)`-approximation in time polynomial in `n` and `1/ε`. It exists, for example, for the knapsack; for strongly NP-hard problems there is none if `P ≠ NP`.
</details>

<details><summary>7. Trick: metric TSP is approximable within 1.5. Does that mean ordinary TSP is too?</summary>

No. For general TSP (without the triangle inequality) no approximation with a ratio depending on `n` can exist if `P ≠ NP`.
</details>

<details><summary>8. How is CDCL better than DPLL?</summary>

Through conflict-driven learning, non-chronological backtracking, a variable-selection heuristic (VSIDS), restarts and watched literals.
</details>

<details><summary>9. What is a kernel?</summary>

A polynomial transformation that shrinks the input to a size depending only on the parameter `k`, with the same answer. A problem is FPT ⇔ it has a kernel.
</details>

<details><summary>10. What is ETH and what is it for?</summary>

The hypothesis that 3-SAT cannot be solved in `2^(o(n))`. It is used to derive conditional lower bounds: that the known algorithms for other problems are almost optimal.
</details>

<details><summary>11. Trick: is an NP-complete problem "unsolvable" in practice?</summary>

No. NP-completeness is about the worst case. SAT solvers solve industrial instances with millions of variables, while small, highly structured instances can be hard.
</details>

<details><summary>12. Why does a random assignment give 7/8 for MAX-3SAT?</summary>

A disjunction of three distinct variables is false on only one of eight assignments. So the expected fraction satisfied is `7/8`. Doing better is NP-hard (Håstad).
</details>

## Cheat sheet

- Three ways: approximation (guarantee `ρ`), parameter (FPT), structure (a special case in P) — plus heuristics and solvers.
- Vertex cover: a 2-approximation by matching, FPT `2ᵏ`; set cover: greedy `ln n`; knapsack: FPTAS; metric TSP: 1.5.
- FPT is `f(k)·nᶜ`; XP is `n^f(k)`; clique is `W[1]`-hard.
- SAT in practice is CDCL: conflict-driven learning, VSIDS, restarts.

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- Prerequisites: [09 · Complexity classes](../09-complexity-classes/overview.en.md); counterparts: [cryptography: post-quantum](../../../cryptography/modules/12-post-quantum/overview.en.md), [algorithms: dynamic programming](../../../algorithms/modules/11-dynamic-programming/overview.en.md).

## Sources

- [Vazirani, Approximation Algorithms](https://link.springer.com/book/10.1007/978-3-662-04565-7)
- [Cygan et al., Parameterized Algorithms](https://www.mimuw.edu.pl/~malcin/book/parameterized-algorithms.pdf)
- [Wikipedia: APX](https://en.wikipedia.org/wiki/APX), [Exponential time hypothesis](https://en.wikipedia.org/wiki/Exponential_time_hypothesis), [Unique games conjecture](https://en.wikipedia.org/wiki/Unique_games_conjecture), [Conflict-driven clause learning](https://en.wikipedia.org/wiki/Conflict-driven_clause_learning), [Held–Karp algorithm](https://en.wikipedia.org/wiki/Held%E2%80%93Karp_algorithm), [Christofides algorithm](https://en.wikipedia.org/wiki/Christofides_algorithm), [Parameterized complexity](https://en.wikipedia.org/wiki/Parameterized_complexity), [Maximum satisfiability problem](https://en.wikipedia.org/wiki/Maximum_satisfiability_problem)
