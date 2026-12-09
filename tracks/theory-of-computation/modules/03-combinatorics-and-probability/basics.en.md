---
title: "Combinatorics and probability: basics"
lang: en
track: theory-of-computation
kind: module
doc: basics
slug: 03-combinatorics-and-probability
part: 1
tags: [combinatorics, permutations, combinations, binomial, probability, conditional-probability, expectation]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Combinatorics and probability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Sets, relations, functions](../02-sets-relations-functions/overview.en.md) · **Time:** ~3 h

All examples were run on Python 3.15 (3.12+ will do). Fractions use `fractions.Fraction` so that the result is exact.

## Why this matters

How many passwords of length 8 from 62 characters are there? How many checks will brute force make? How likely is a hash collision? How many attempts are needed on average before success? Combinatorics and probability answer such questions.

## Counting rules

- **Sum:** if a choice is made *either* from `n` options *or* from `m` (non-overlapping), there are `n + m` in total.
- **Product:** if the steps are independent, the number of options multiplies: a binary string of length 4 is `2·2·2·2 = 16`.

```python
import itertools, math
print(len(list(itertools.product("01", repeat=4))), 2 ** 4)
```

```text
16 16
```

## Permutations, arrangements, combinations

| What | Formula | Python |
|---|---|---|
| permutations of `n` elements | `n!` | `math.factorial(n)` |
| arrangements (order matters) | `P(n, k) = n!/(n−k)!` | `math.perm(n, k)` |
| combinations (order does not matter) | `C(n, k) = n!/(k!(n−k)!)` | `math.comb(n, k)` |

```python
print(math.factorial(5), math.perm(5, 3), math.comb(5, 3), math.comb(52, 5))
print(len(list(itertools.permutations(range(5), 3))), len(list(itertools.combinations(range(5), 3))))
```

```text
120 60 10 2598960
60 10
```

From 5 elements you can form 60 ordered triples and 10 unordered ones (each unordered one accounts for `3! = 6` orders). The number of 5-card poker hands from a 52-card deck is `2 598 960`.

## Binomial coefficients

`C(n, k)` is the number of ways to choose `k` from `n`; these are the coefficients in the expansion of `(x + y)ⁿ` and the numbers of Pascal's triangle: `C(n, k) = C(n−1, k−1) + C(n−1, k)`.

```python
row = [1]
for _ in range(5):
    row = [1] + [a + b for a, b in zip(row, row[1:])] + [1]
print(row, [math.comb(6, k) for k in range(7)])
print(sum(math.comb(10, k) for k in range(11)) == 2 ** 10)
print(all(math.comb(n, k) == math.comb(n - 1, k - 1) + math.comb(n - 1, k) for n in range(2, 15) for k in range(1, n)))
x, y = 3, 5
print(sum(math.comb(7, k) * x ** k * y ** (7 - k) for k in range(8)) == (x + y) ** 7)
```

```text
[1, 5, 10, 10, 5, 1] [1, 6, 15, 20, 15, 6, 1]
True
True
True
```

A row sums to `2ⁿ` (the number of subsets from [module 02](../02-sets-relations-functions/basics.en.md#the-power-set-and-the-cartesian-product)): the subsets of size `k` number `C(n, k)`.

## Probability

The **sample space** `S` is the set of all results of an experiment, an **event** is a subset of it. If the outcomes are equally likely, `P(A) = |A| / |S|`. Throw two dice, `S` is 36 pairs:

```python
from fractions import Fraction as F
S = list(itertools.product(range(1, 7), repeat=2))
P = lambda ev: F(sum(1 for s in S if ev(s)), len(S))
print(P(lambda s: sum(s) == 7), P(lambda s: s[0] == 6), P(lambda s: sum(s) >= 10))
```

```text
1/6 1/6 1/12
```

A sum of 7 is the most likely: six pairs out of 36. The value `0 ≤ P(A) ≤ 1`, `P(not A) = 1 − P(A)`, and for mutually exclusive events `P(A ∪ B) = P(A) + P(B)`.

## Conditional probability and independence

**Conditional probability** is the probability of `A` given that `B` has happened: `P(A|B) = P(A ∩ B) / P(B)`.

```python
A = lambda s: sum(s) >= 10
B = lambda s: s[0] == 6
print(P(lambda s: A(s) and B(s)) / P(B))
print(P(lambda s: sum(s) == 7 and s[0] == 3) == P(lambda s: sum(s) == 7) * P(lambda s: s[0] == 3))
```

```text
1/2
True
```

If the first die shows 6, the probability of a sum of at least 10 is `1/2` (against `1/12` without the condition). Events `A` and `B` are **independent** if `P(A ∩ B) = P(A)·P(B)`: "the sum is 7" and "the first is 3" are independent.

## Expected value

The **expected value** of a random variable is the average weighted by probabilities: `E[X] = Σ x·P(X = x)`.

```python
print(sum(F(k, 6) for k in range(1, 7)))
print(sum(F(s[0] + s[1], 36) for s in S))
```

```text
7/2
7
```

One die gives `7/2` on average, the sum of two gives `7`: the expectation of a sum is the sum of the expectations.

## Common beginner mistakes

- ❌ Confusing arrangements and combinations → ✅ if order matters, `P(n, k)`; otherwise `C(n, k)`.
- ❌ Assuming outcomes are equally likely without justification → ✅ "will happen or not" is not 1/2.
- ❌ Adding probabilities of overlapping events → ✅ subtract the intersection.
- ❌ Treating "mutually exclusive" and "independent" as the same → ✅ mutually exclusive events with non-zero probability are dependent.
- ❌ Computing probabilities in `float` where precision is needed → ✅ `Fraction`.

## Related materials

- Next: [advanced theory](advanced.en.md). Back: [02 · Sets, relations, functions](../02-sets-relations-functions/overview.en.md).
- [Algorithms: complexity analysis](../../../algorithms/modules/01-complexity-analysis/overview.en.md) — brute force and its size.

## Sources

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Python: `math.comb`, `math.perm`](https://docs.python.org/3/library/math.html#math.comb), [`fractions`](https://docs.python.org/3/library/fractions.html), [`itertools`](https://docs.python.org/3/library/itertools.html)
