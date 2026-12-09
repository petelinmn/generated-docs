---
title: "Combinatorics and probability"
lang: en
track: theory-of-computation
kind: module
doc: overview
slug: 03-combinatorics-and-probability
part: 1
levels: [1, 2, 3, 4]
tags: [combinatorics, probability, permutations, combinations, expectation, birthday-paradox, bayes]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Combinatorics and probability

🌐 [Русский](overview.ru.md) · **English**

## In brief

Combinatorics counts how many options a problem has (hence the cost of brute force), and probability theory estimates how likely an event is and what to expect on average. This is the basis for analysing randomized algorithms, hash collisions, A/B tests and reliability estimates.

## Key ideas

- The sum and product rules; permutations `n!`, arrangements `P(n, k)`, combinations `C(n, k)`.
- Binomial coefficients and Pascal's triangle: `C(n, k) = C(n−1, k−1) + C(n−1, k)`; a row sums to `2ⁿ`.
- Inclusion–exclusion: count a union through intersections; derangements are `≈ n!/e`.
- Probability is the share of favourable outcomes when outcomes are equally likely; conditional probability `P(A|B) = P(A∩B)/P(B)`; Bayes' formula.
- Expectation is linear: `E[X + Y] = E[X] + E[Y]` even for dependent variables.
- The birthday paradox: with 23 people the probability of a shared birthday is above 1/2; that is why hash collisions appear earlier than expected.
- Intuition about probability often fails (Monty Hall, a rare disease and a test); exact counting by enumeration helps.

## Minimal example

```python
import math
print(math.factorial(5), math.perm(5, 3), math.comb(5, 3), math.comb(52, 5))
```

```text
120 60 10 2598960
```

## When to use and when not to

- ✅ Estimating the size of a search space, the number of collisions, the expected running time of a randomized algorithm.
- ✅ Checking intuition by exact enumeration on small cases.
- ❌ Equal likelihood of outcomes must be justified: "either yes or no" does not mean a probability of 1/2.
- ❌ For large spaces enumeration is impossible — formulas and inequalities are needed.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | counting rules, permutations, combinations, binomial coefficients, probability, conditional probability, expectation |
| [2. Advanced](advanced.en.md) | permutations with repeats, stars and bars, inclusion–exclusion, Bayes, Monty Hall, linearity of expectation, variance, birthdays |
| [3. Expert](expert.en.md) | reference of formulas and distributions, inequalities, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn theory-of-computation 03 level 5` |
| 6. Tests | not created yet — `/learn theory-of-computation 03 level 6` |

## Related materials

- Prerequisites: [02 · Sets, relations, functions](../02-sets-relations-functions/overview.en.md). Next: [04 · Graph theory](../04-graph-theory/overview.en.md).
- Application: [algorithms: complexity analysis](../../../algorithms/modules/01-complexity-analysis/overview.en.md); [algorithms: probabilistic structures](../../../algorithms/modules/15-probabilistic-structures/overview.en.md).
