---
title: "Complexity classes: basics"
lang: en
track: theory-of-computation
kind: module
doc: basics
slug: 09-complexity-classes
part: 3
tags: [polynomial-time, exponential-time, complexity-class-p, complexity-class-np, certificate, verifier]
versions: "Python 3.12+"
status: draft
updated: 2026-12-24
---

# Complexity classes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [08 · Turing machines and computability](../08-turing-machines/overview.en.md), [complexity analysis of algorithms](../../../algorithms/modules/01-complexity-analysis/overview.en.md) · **Time:** ~3 h

## What this module is about

[Module 08](../08-turing-machines/basics.en.md) separated the computable from the incomputable. Here the question is different: among computable tasks, which are solved in reasonable time. For this the number of steps of a Turing machine as a function of input length and [complexity analysis](../../../algorithms/modules/01-complexity-analysis/overview.en.md) of algorithms are used. By the end of the module the reader can:

- distinguish polynomial from exponential time and estimate what it amounts to;
- explain the classes P and NP and the role of a certificate;
- understand the meaning of the P = NP question;
- see that input size is the number of bits.

## The model: “solve” and “verify”

Complexity is measured by the **number of steps as a function of the input size** `n`. An algorithm is **polynomial** if the time is bounded by `nᵏ` for some `k`: when the input doubles the time grows by a finite factor. An algorithm is **exponential** if the time grows as `2ⁿ`: each extra element doubles the work, and already at `n = 60` the computation takes years. The analogy is a jigsaw puzzle: assembling it is hard, but verifying that the picture is assembled correctly is quick. The class **P** is the tasks solved in polynomial time; the class **NP** is the tasks whose “yes” answer can be **verified** in polynomial time from a short hint, a **certificate** (witness). Every task in P lies in NP; the converse is the main open question.

```mermaid
flowchart LR
  P["P<br/>quick to solve"] --> NP["NP<br/>quick to verify"]
  NP --> C["NP-complete<br/>the hardest in NP"]
```

## Preparation

Python 3.12 or newer is needed; the example runs with `python app.py` and needs no libraries. The search for a ring of 10 vertices takes fractions of a second, for 15 vertices and more it is already noticeably longer.

## Why this matters

From the [computability module](../08-turing-machines/overview.en.md) we know that some problems are undecidable. But even among the decidable ones, many take so much time that they cannot be solved on large inputs. Complexity theory separates "practically solvable" from "practically unsolvable".

## Polynomial and exponential time

The running time of an algorithm is measured by the number of steps as a function of the input size `n`. **Polynomial** time is `O(n)`, `O(n²)`, `O(n³)`: as the input grows, the time grows moderately. **Exponential** time is `O(2ⁿ)`, `O(n!)`: each extra element doubles (or multiplies) the work.

```python
import math

for n in (10, 20, 30, 50, 60):
    secs = 2**n / 1e9          # at 10^9 operations per second
    print(n, n**2, 2**n, f"{secs:.3g}s", f"{secs / 3600 / 24 / 365:.3g}y" if secs > 3.15e7 else "")
print(math.factorial(20), math.factorial(19))
```

```text
10 100 1024 1.02e-06s 
20 400 1048576 0.00105s 
30 900 1073741824 1.07s 
50 2500 1125899906842624 1.13e+06s 
60 3600 1152921504606846976 1.15e+09s 36.6y
2432902008176640000 121645100408832000
```

The columns are `n`, `n²`, `2ⁿ` and the time at a billion operations per second; the last line is `20!` and `19!`: enumerating permutations grows even faster. A quadratic algorithm on `n = 60` is 3600 operations, an exponential one — 36 years. Buying a computer 1000 times faster adds only about 10 to the maximum `n` for an exponential algorithm (`2¹⁰ ≈ 1000`).

## The class P

**P** is the class of **decision** problems (the answer is "yes" or "no") solvable in polynomial time on a deterministic Turing machine. Examples: graph connectivity, primality testing (the AKS algorithm, 2002), "is an element in the array", 2-coloring. Polynomial algorithms are considered **efficient**, and this is a convention: `O(n¹⁰⁰)` is useless in practice, but "natural" polynomial algorithms almost always have small exponents.

The input size is the length of its encoding: the number of bits. For a number `N` the size is `log₂ N`, not `N`. An algorithm with time `O(N)` on a number `N` is exponential in the input size (more in the [advanced level](advanced.en.md#pseudo-polynomial-time)).

## Verification versus search

For many problems finding the answer is hard, while checking a ready one is easy. A **certificate** (witness) is a short hint from which a "yes" answer is verified quickly. For subset sum the certificate is the subset itself; for a Hamiltonian cycle it is the order of vertices.

```python
nums = [3, 34, 4, 12, 5, 2]
target = 9

def verify(nums, target, subset_idx):
    return sum(nums[i] for i in subset_idx) == target

def solve(nums, target):
    checked = 0
    for mask in range(1 << len(nums)):
        checked += 1
        if sum(x for i, x in enumerate(nums) if mask >> i & 1) == target:
            return [i for i in range(len(nums)) if mask >> i & 1], checked
    return None, checked

print(verify(nums, target, [2, 4]))
print(solve(nums, target), solve(nums, 1000))
print([2**n for n in (10, 20, 30, 40)])
```

```text
True
([2, 4], 21) (None, 64)
[1024, 1048576, 1073741824, 1099511627776]
```

Verification is one summation, while naive search tries up to `2ⁿ` subsets (on 40 numbers — more than a trillion).

## The class NP

**NP** is the class of decision problems for which every "yes" answer has a certificate of polynomial length verifiable in polynomial time. The name comes from "nondeterministic polynomial": a nondeterministic machine "guesses" the certificate and checks it. **NP does not mean "non-polynomial"**: P ⊆ NP, because a problem from P can be solved without a certificate.

| Problem | Question | Certificate |
|---|---|---|
| subset sum | is there a subset with sum `T` | the subset itself |
| Hamiltonian cycle | is there a cycle through all vertices | the order of vertices |
| SAT | is a Boolean formula satisfiable | an assignment of the variables |
| `k`-coloring | can the graph be colored | the coloring |
| compositeness | is `N` composite | a divisor |

For a "no" answer there is, generally speaking, no certificate: that is how the class NP is defined.

## The main question

Every problem in P lies in NP. **Is it true that P = NP?** An equivalent formulation: "if a solution can be quickly verified, can it also be quickly found?" This is one of the Millennium Problems (Clay Mathematics Institute): there is neither a proof nor a refutation. Most specialists believe that `P ≠ NP`: for decades no fast algorithm has been found for any NP-complete problem.

## Common beginner mistakes

- ❌ Expanding NP as "non-polynomial" → ✅ nondeterministic polynomial.
- ❌ Assuming P ≠ NP is proved → ✅ the question is open.
- ❌ Mixing up computability and complexity → ✅ all problems in P and NP are decidable; the question is about resources.
- ❌ Measuring the input size by the value of a number → ✅ the size is the number of bits.
- ❌ Thinking "NP" means "hard" → ✅ the NP-complete problems are hard; NP also contains easy problems.

## A scenario: verification versus search on graph coloring and SAT

The coloring task: paint the vertices of a ring with `k` colors so that neighbours differ. Verifying a ready coloring is one pass over the edges (`verify_coloring`), while the search tries `kⁿ` assignments. For two colors there is a fast algorithm (breadth-first search), for three no fast algorithm is known. Then the number of satisfying assignments of a small SAT task is counted, and it is shown that input size is the number of bits: trial division of primes grows exponentially in the length of the representation.

`app.py`:

```python
from itertools import product
from collections import deque

# 1. Verifying a certificate is cheap, searching for it is not: 3-coloring of a ring of n vertices
def ring(n):
    return [(i, (i + 1) % n) for i in range(n)]

def verify_coloring(edges, colors):
    """Polynomial: one pass over the edges."""
    return all(colors[u] != colors[v] for u, v in edges)

def find_coloring(n, k=3):
    """Exponential: tries up to k**n assignments."""
    edges, tried = ring(n), 0
    for colors in product(range(k), repeat=n):
        tried += 1
        if verify_coloring(edges, colors):
            return colors, tried
    return None, tried

for n in (4, 7, 10):
    colors, tried = find_coloring(n)
    print(f"n={n:2}: found {colors} after {tried} of {3**n} assignments")
print("a ring of 5 vertices cannot be 2-colored:", find_coloring(5, 2)[0])

# 2. Two colors is in P (BFS), three colors is NP-complete
def two_colorable(edges, n):
    adj = {i: [] for i in range(n)}
    for u, v in edges:
        adj[u].append(v); adj[v].append(u)
    color = {}
    for s in range(n):
        if s in color:
            continue
        color[s] = 0
        queue = deque([s])
        while queue:
            u = queue.popleft()
            for w in adj[u]:
                if w not in color:
                    color[w] = 1 - color[u]; queue.append(w)
                elif color[w] == color[u]:
                    return False
    return True

print("2-colorable ring: n=6", two_colorable(ring(6), 6), "| n=7", two_colorable(ring(7), 7),
      "| n=10001", two_colorable(ring(10001), 10001))

# 3. SAT: (x or y) and (not x or z) and (not y or not z) -- count assignments checked
clauses = [[1, 2], [-1, 3], [-2, -3]]            # positive = variable, negative = its negation
def satisfied(assignment):
    return all(any(assignment[abs(l) - 1] == (l > 0) for l in clause) for clause in clauses)

solutions = [a for a in product([False, True], repeat=3) if satisfied(a)]
print("satisfying assignments:", len(solutions), "of", 2**3)

# 4. Input size is the number of bits: trial division is exponential in the length of N
def trial_division_steps(n):
    steps, d = 0, 2
    while d * d <= n:
        steps += 1
        if n % d == 0:
            return steps
        d += 1
    return steps

for p in (1_000_003, 1_000_000_007, 1_000_000_000_039):
    print(f"{p.bit_length():2} bits: {trial_division_steps(p):>9} steps")
```

```text
n= 4: found (0, 1, 0, 1) after 11 of 81 assignments
n= 7: found (0, 1, 0, 1, 0, 1, 2) after 276 of 2187 assignments
n=10: found (0, 1, 0, 1, 0, 1, 0, 1, 0, 1) after 7382 of 59049 assignments
a ring of 5 vertices cannot be 2-colored: None
2-colorable ring: n=6 True | n=7 False | n=10001 False
satisfying assignments: 2 of 8
20 bits:       999 steps
30 bits:     31621 steps
40 bits:    999999 steps
```

### Walkthrough

- Searching a 3-coloring of a ring of 4, 7, 10 vertices needed 11, 276 and 7382 checks out of 81, 2187 and 59049 possible: with every three added vertices the number of checks grows about 27-fold. Verifying a found coloring is one pass over `n` edges. This is exactly the difference “verification is easy, finding is hard” on which the class NP is built: the coloring serves as the certificate.
- A ring of 5 vertices cannot be colored with 2 colors (`None`), and `two_colorable` gives the same answer for odd rings (7, 10001 vertices) in linear time: with two colors the colors alternate and an odd cycle does not allow that. Two colors is a problem of class P, three is NP-complete: a small change of the condition moves the problem from “easy” to “hard”.
- The formula `(x ∨ y) ∧ (¬x ∨ z) ∧ (¬y ∨ ¬z)` is satisfied on two assignments out of 8. For three variables everything can be enumerated; for a hundred variables 2¹⁰⁰ assignments cannot be enumerated, and SAT is the first problem proved NP-complete.
- Trial division of primes uses 999, 31621, 999999 steps for a representation length of 20, 30, 40 bits: every +10 bits multiplies the time about 32-fold. The algorithm is “linear in `√N`”, but in the input size (the number of bits `b`) the time `~2^(b/2)` is exponential. That is why input size is always the length of the representation, not the value of the number.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| estimating whether an algorithm scales | comparing time growth (polynomial or exponential) | measuring on one small input |
| learning whether to look for an exact fast algorithm | NP-completeness proved → look for an approximation or heuristic | looking for a “clever” exact algorithm for years |
| checking a solution found another way | a certificate and polynomial-time verification | repeating the search |
| a task with small inputs (n ≤ 20) | brute force or dynamic programming | complex heuristics |
| cryptography | tasks where verification is easy and search is hard | tasks solvable in polynomial time |

Comparison with analogues: Polynomiality is the criterion of “efficiency” in theory, but in practice the constant and the degree matter: `O(n³)` on a million elements is also unacceptable. NP-complete problems occur in scheduling, routing and packing; they are solved by [heuristics and approximation algorithms](../10-coping-with-hardness/overview.en.md) and SAT solvers that cope with real instances despite the worst case. The security of [cryptography](../../../cryptography/overview.en.md) rests on the assumption that some NP problems (factoring, the discrete logarithm) are hard in practice; if P = NP, most modern cryptography would be at risk. Other dimensions of complexity — memory and the [number of requests in a distributed system](../../../distributed-systems/overview.en.md) — are organised similarly.

## Try it yourself

1. Add the single-literal clause `[3]` to `clauses` and recount the satisfying assignments. How many are there?
2. Run `find_coloring(12)`. How many times more checks than at `n = 10`, and why?
3. Estimate how the number of steps of `trial_division_steps` changes for a prime 50 bits long.

<details>
<summary>Answers</summary>

1. One: `z` must be true, then `¬y ∨ ¬z` requires `y = false` and `x ∨ y` requires `x = true`; the clause `¬x ∨ z` holds. Each added condition narrows the solution space.
2. For `n = 12` 66431 checks are needed against 7382 at `n = 10`: exactly 9 times more, like the total number of assignments (`3¹² = 531441` against `3¹⁰ = 59049`); for an even ring the first coloring found alternates 0 and 1. The search grows exponentially while verifying a found coloring still takes one pass over `n` edges.
3. About `2²⁵ ≈ 3·10⁷` steps: for every +10 bits the number of steps is multiplied by about 32, and at 40 bits it was about a million. The algorithm itself did not get worse: the input became 10 bits longer and the time grows as `2^(b/2)`.

</details>

## Summary

- Complexity is the number of steps as a function of the input size; size is the number of bits of the representation.
- Polynomial algorithms scale, exponential ones stop working already at `n ≈ 50–60`.
- P is solvable in polynomial time, NP is verifiable by a certificate in polynomial time; P ⊆ NP.
- NP is not “non-polynomial” problems: the class contains both easy and the hardest (NP-complete) ones.
- P = NP is neither proved nor refuted; most specialists believe `P ≠ NP`.

**Next:** what to do when a task turns out to be NP-hard is in [module 10](../10-coping-with-hardness/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md). Back: [08 · Turing machines](../08-turing-machines/overview.en.md).
- [Algorithms: complexity analysis](../../../algorithms/modules/01-complexity-analysis/overview.en.md); [graph theory](../04-graph-theory/overview.en.md).

## Sources

- [Sipser, Introduction to the Theory of Computation, chapter 7](https://math.mit.edu/~sipser/book.html)
- [Clay Mathematics Institute: P vs NP](https://www.claymath.org/millennium/p-vs-np/)
- [Wikipedia: P (complexity)](https://en.wikipedia.org/wiki/P_(complexity)), [NP (complexity)](https://en.wikipedia.org/wiki/NP_(complexity)), [P versus NP problem](https://en.wikipedia.org/wiki/P_versus_NP_problem)
