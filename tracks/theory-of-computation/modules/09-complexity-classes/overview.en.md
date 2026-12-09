---
title: "Complexity classes"
lang: en
track: theory-of-computation
kind: module
doc: overview
slug: 09-complexity-classes
part: 3
levels: [1, 2, 3, 4]
tags: [complexity-classes, p-vs-np, np-complete, polynomial-reduction, sat, certificate, pspace, cook-levin]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Complexity classes

🌐 [Русский](overview.ru.md) · **English**

## In short

Computability theory asks whether a problem can be solved at all. Complexity theory asks **how much time and memory** it takes. Problems are divided into classes: P — solved quickly (in polynomial time), NP — a "yes" answer can be quickly **verified** given a certificate, and the NP-complete problems are the hardest in NP: if any one of them is solved quickly, all are. Whether P equals NP is the main open question of computer science.

## Key ideas

- An algorithm with polynomial time `O(nᵏ)` is considered efficient; exponential algorithms are unusable on large inputs.
- **P** — problems solvable in polynomial time; **NP** — problems whose "yes" answer has a certificate verifiable in polynomial time (not "non-polynomial").
- A polynomial-time reduction carries hardness over: if `A` reduces to `B`, then `B` is no easier than `A`.
- A problem is **NP-complete** if it is in NP and every problem in NP reduces to it; the first such problem was SAT (the Cook–Levin theorem).
- Almost all "classic" hard problems (3-SAT, clique, vertex cover, Hamiltonian cycle, subset sum, 3-coloring) are NP-complete.
- The question `P = NP?` is open; most researchers believe that `P ≠ NP`.
- Above NP lie PSPACE, EXP and other classes; the full picture is the table in the [expert level](expert.en.md).

## Minimal example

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
```

```text
True
([2, 4], 21) (None, 64)
```

Verifying a ready answer (`4 + 5 = 9`) is one addition. Finding one means, in the worst case, trying all `2ⁿ` subsets (here 64).

## When to use it and when not to

- ✅ To understand in advance that a problem is probably **hard**, and not to look for a perfect fast algorithm.
- ✅ To choose a strategy: an exact algorithm for small inputs, an approximate or heuristic one for large ([module 10](../10-coping-with-hardness/overview.en.md)).
- ❌ NP-completeness is about the worst case: in practice many instances are solved quickly.
- ❌ Do not confuse "NP" with "hard": P lies inside NP; it is the NP-complete problems that are hard.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | polynomial and exponential time, P, certificates and NP, verification versus search |
| [2. Advanced](advanced.en.md) | reductions, NP-completeness, SAT and the Cook–Levin theorem, a chain of reductions, pseudo-polynomial time |
| [3. Expert](expert.en.md) | a reference of classes, the hierarchy, NP ∩ co-NP, PSPACE, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn theory-of-computation 09 level 5` |
| 6. Tests | not created yet — `/learn theory-of-computation 09 level 6` |

## Related materials

- Prerequisites: [08 · Turing machines and computability](../08-turing-machines/overview.en.md), [04 · Graph theory](../04-graph-theory/overview.en.md). Next: [10 · Coping with hard problems](../10-coping-with-hardness/overview.en.md).
- Applications: [algorithms: complexity analysis](../../../algorithms/modules/01-complexity-analysis/overview.en.md), [backtracking](../../../algorithms/modules/12-backtracking/overview.en.md), [greedy algorithms](../../../algorithms/modules/10-greedy/overview.en.md), [dynamic programming](../../../algorithms/modules/11-dynamic-programming/overview.en.md).
