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
updated: 2026-12-09
---

# Complexity classes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [08 · Turing machines and computability](../08-turing-machines/overview.en.md), [complexity analysis of algorithms](../../../algorithms/modules/01-complexity-analysis/overview.en.md) · **Time:** ~3 h

All examples were run on Python 3.15 (3.12+ works).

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

## Related materials

- Next: [advanced theory](advanced.en.md). Back: [08 · Turing machines](../08-turing-machines/overview.en.md).
- [Algorithms: complexity analysis](../../../algorithms/modules/01-complexity-analysis/overview.en.md); [graph theory](../04-graph-theory/overview.en.md).

## Sources

- [Sipser, Introduction to the Theory of Computation, chapter 7](https://math.mit.edu/~sipser/book.html)
- [Clay Mathematics Institute: P vs NP](https://www.claymath.org/millennium/p-vs-np/)
- [Wikipedia: P (complexity)](https://en.wikipedia.org/wiki/P_(complexity)), [NP (complexity)](https://en.wikipedia.org/wiki/NP_(complexity)), [P versus NP problem](https://en.wikipedia.org/wiki/P_versus_NP_problem)
