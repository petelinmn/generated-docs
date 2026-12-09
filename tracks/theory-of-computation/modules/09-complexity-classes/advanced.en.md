---
title: "Complexity classes: advanced"
lang: en
track: theory-of-computation
kind: module
doc: advanced
slug: 09-complexity-classes
part: 3
tags: [polynomial-reduction, np-complete, sat, cook-levin, independent-set, vertex-cover, clique, pseudo-polynomial]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Complexity classes: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md), [graph theory](../04-graph-theory/advanced.en.md) · **Time:** ~4 h

Examples were run on Python 3.15.

## Polynomial reduction

A **reduction** `A ≤ₚ B`: a polynomial-time algorithm that turns any input `x` of problem `A` into an input `f(x)` of problem `B` so that `x` is "yes" ⇔ `f(x)` is "yes". Consequences:

- if `B` is solved quickly, so is `A` (reduce and solve) — so `B` is **no easier** than `A`;
- if `A` is hard, `B` is hard too.

In the [computability module](../08-turing-machines/advanced.en.md#reductions) reductions carried over undecidability; here they carry over **hardness** (polynomial time).

## NP-hardness and NP-completeness

- A problem is **NP-hard** if every problem in NP reduces to it (it is no easier than any NP problem).
- A problem is **NP-complete** if it is NP-hard **and** lies in NP.

If even one NP-complete problem is solved in polynomial time, then `P = NP`. If, on the other hand, it is proved that some NP-complete problem has no fast algorithm, we get `P ≠ NP`.

## The Cook–Levin theorem

**SAT** asks whether a Boolean formula is satisfiable, that is, whether there is an assignment of the variables making it true. The Cook–Levin theorem (1971–1973): SAT is NP-complete. The idea of the proof: a polynomial-time computation of a nondeterministic TM is written as a table (the configuration at each step), and the machine's rules as a Boolean formula of polynomial size, satisfiable exactly when the machine accepts the input. After that NP-completeness is proved by a chain of reductions: it is enough to reduce **one already known** NP-complete problem to the new one.

**3-SAT** is SAT where each clause has exactly three literals; it is also NP-complete. Its 2-variant (two literals per clause) lies in P.

## The chain: 3-SAT to independent set to clique

An **independent set** is a set of vertices with no edges between them; a **clique** is a set of pairwise adjacent vertices; a **vertex cover** is a set of vertices touching every edge. The three problems are closely related:

- a set `S` is independent ⇔ its complement `V \ S` is a vertex cover, so `α(G) + τ(G) = n` (the size of the largest independent set plus the size of the smallest cover);
- an independent set in `G` is a clique in the complement `Ḡ`.

Let us check on cycles (the complement is the graph with edges exactly where `G` has none):

```python
import itertools

def cycle(n):
    return {frozenset({i, (i + 1) % n}) for i in range(n)}

def max_indep(n, edges):
    best = 0
    for mask in range(1 << n):
        S = [i for i in range(n) if mask >> i & 1]
        if all(frozenset({a, b}) not in edges for a, b in itertools.combinations(S, 2)):
            best = max(best, len(S))
    return best

def min_vc(n, edges):
    for k in range(n + 1):
        for C in itertools.combinations(range(n), k):
            if all(any(v in C for v in e) for e in edges):
                return k

def max_clique(n, edges):
    best = 0
    for mask in range(1 << n):
        S = [i for i in range(n) if mask >> i & 1]
        if all(frozenset({a, b}) in edges for a, b in itertools.combinations(S, 2)):
            best = max(best, len(S))
    return best

for n in (5, 6, 7):
    E = cycle(n)
    comp = {frozenset(p) for p in itertools.combinations(range(n), 2)} - E
    print(n, max_indep(n, E), min_vc(n, E), max_indep(n, E) + min_vc(n, E), max_clique(n, comp))
```

```text
5 2 3 5 2
6 3 3 6 3
7 3 4 7 3
```

The columns are `n`, `α`, `τ`, `α + τ` (always `n`) and the size of the maximum clique in the complement (equal to `α`).

**The reduction 3-SAT → independent set.** For a formula with `m` clauses build a graph: one vertex for every literal of every clause, the three vertices of one clause are joined (a triangle), and a literal `x` is joined to the literal `¬x` in other clauses. The formula is satisfiable ⇔ the graph has an independent set of size `m`: one literal is chosen from each triangle, and the chosen literals do not contradict one another.

```python
import random

def brute_sat(clauses, nvars):
    for bits in itertools.product((False, True), repeat=nvars):
        if all(any((bits[abs(l) - 1] if l > 0 else not bits[abs(l) - 1]) for l in c) for c in clauses):
            return True
    return False

def sat_to_is(clauses):
    V = [(i, j) for i, c in enumerate(clauses) for j in range(len(c))]
    idx = {v: k for k, v in enumerate(V)}
    E = set()
    for i, c in enumerate(clauses):
        for a, b in itertools.combinations(range(len(c)), 2):
            E.add(frozenset({idx[(i, a)], idx[(i, b)]}))
    for (i, a), (j, b) in itertools.combinations(V, 2):
        if clauses[i][a] == -clauses[j][b]:
            E.add(frozenset({idx[(i, a)], idx[(j, b)]}))
    return len(V), E, len(clauses)

rng = random.Random(1)
agree = total = 0
for _ in range(60):
    nv = 3
    clauses = [tuple(rng.choice((-1, 1)) * rng.randint(1, nv) for _ in range(3)) for _ in range(rng.randint(2, 4))]
    n, E, m = sat_to_is(clauses)
    total += 1
    agree += brute_sat(clauses, nv) == (max_indep(n, E) >= m)
print(agree, total)
unsat = [(1, 1, 1), (-1, -1, -1)]
n, E, m = sat_to_is(unsat)
print(brute_sat(unsat, 1), max_indep(n, E), m)
```

```text
60 60
False 1 2
```

On 60 random formulas (a fixed generator seed) satisfiability matched the existence of an independent set of size `m`. The unsatisfiable formula `x ∧ ¬x` gives a maximum of 1 < 2. The reduction is built in polynomial time, so "independent set" is NP-hard; and since the certificate is the set itself, it is NP-complete. Further along the chain: clique, vertex cover, Hamiltonian cycle, coloring, subset sum and the others of Karp's 21 problems (1972).

## Easy and hard versions of one problem

Small changes of the condition can move a problem from P to NP-complete:

| Easy (P) | Hard (NP-complete) |
|---|---|
| 2-SAT | 3-SAT |
| 2-coloring of a graph | 3-coloring of a graph |
| Euler circuit | Hamiltonian cycle |
| matching in a bipartite graph | 3-dimensional matching |
| shortest path | longest simple path |

Let us compare 2- and 3-coloring on an odd cycle of 7 vertices: for 2 colors we must try all `2⁷ = 128` colorings and conclude that there is none (breadth-first search would answer in `O(V + E)`), while a 3-coloring is found on the 276th attempt of the enumeration.

```python
def colorable(adj, k):
    vs = sorted(adj)
    count = 0
    for assign in itertools.product(range(k), repeat=len(vs)):
        count += 1
        col = dict(zip(vs, assign))
        if all(col[u] != col[v] for u in vs for v in adj[u]):
            return True, count
    return False, count

def cyc(n):
    return {i: {(i - 1) % n, (i + 1) % n} for i in range(n)}

print(colorable(cyc(7), 2), colorable(cyc(7), 3))
```

```text
(False, 128) (True, 276)
```

## Pseudo-polynomial time

Subset sum is solved by dynamic programming in `O(n·T)`, where `T` is the target sum. This is **not a polynomial** algorithm: the input size is the number of bits of `T` (`log₂ T`), while the time grows as `T`, that is, exponentially in the size of the encoding.

```python
def subset_sum_table(nums, target):
    dp = [False] * (target + 1)
    dp[0] = True
    ops = 0
    for x in nums:
        for s in range(target, x - 1, -1):
            ops += 1
            if dp[s - x]:
                dp[s] = True
    return dp[target], ops

nums = [3, 34, 4, 12, 5, 2]
print(subset_sum_table(nums, 9))
print(subset_sum_table([x * 1000 for x in nums], 9000))
print(subset_sum_table([x * 1000000 for x in nums], 9_000_000)[1])
print((9).bit_length(), (9000).bit_length(), (9_000_000).bit_length())
```

```text
(True, 26)
(True, 22004)
22000004
4 14 24
```

The size of the encoding of the target grew from 4 to 24 bits (6 times), while the number of operations grew from 26 to 22 million. Such algorithms are called **pseudo-polynomial**; problems that stay NP-complete even for small numbers (3-SAT, Hamiltonian cycle) are called NP-complete in the strong sense.

## Common mistakes

- ❌ Reducing "the wrong way" (the new problem to a known hard one) → ✅ to prove hardness you must reduce a **known hard** problem **to the new one**.
- ❌ Forgetting to check membership in NP → ✅ NP-completeness = NP-hardness + a certificate.
- ❌ Considering a dynamic-programming algorithm with `O(n·T)` polynomial → ✅ it is pseudo-polynomial.
- ❌ Applying NP-completeness directly to optimization problems → ✅ it is defined for decision problems; optimization is turned into the question "is there a solution no worse than `k`".

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [Graph theory: coloring, Hamiltonian cycles](../04-graph-theory/advanced.en.md), [algorithms: dynamic programming](../../../algorithms/modules/11-dynamic-programming/overview.en.md), [logic: satisfiability and DPLL](../01-logic-and-proofs/advanced.en.md).

## Sources

- [Sipser, Introduction to the Theory of Computation, sections 7.3–7.5](https://math.mit.edu/~sipser/book.html)
- [Wikipedia: Karp's 21 NP-complete problems](https://en.wikipedia.org/wiki/Karp%27s_21_NP-complete_problems)
- [Wikipedia: Cook–Levin theorem](https://en.wikipedia.org/wiki/Cook%E2%80%93Levin_theorem), [Independent set](https://en.wikipedia.org/wiki/Independent_set_(graph_theory)), [Pseudo-polynomial time](https://en.wikipedia.org/wiki/Pseudo-polynomial_time)
