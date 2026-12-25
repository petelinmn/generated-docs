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
updated: 2026-12-24
---

# Combinatorics and probability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Sets, relations, functions](../02-sets-relations-functions/overview.en.md) · **Time:** ~3 h

## What this module is about

In [module 02](../02-sets-relations-functions/basics.en.md) sets and functions described the structure of data. Here the task is different: to count how many variants a task has and to estimate how often an event happens. By the end of the module the reader can:

- count variants with the sum and product rules, permutations, arrangements and combinations;
- compute the probability of events and conditional probability;
- find the expected value and use it to estimate the number of attempts;
- estimate the size of a brute-force search and the probability of a collision.

## The model: counting variants as an answer to “how many” and “how often”

**Combinatorics** answers the question “how many variants exist”, **probability** — “how often will it happen”. The link is simple: if all **outcomes** are equally likely, the probability of an event is the share of favourable outcomes `P(A) = |A| / |S|`, and every probability task reduces to counting. The analogy is dice and a deck of cards: to know the chances, the combinations must be counted. The main rules: sum (a choice among non-overlapping groups), product (independent steps multiply), arrangements (order matters), combinations (order does not matter). The **expected value** is the average weighted by probabilities; the **conditional probability** `P(A|B)` is the probability of `A` given that `B` has already happened.

```mermaid
flowchart LR
  C["counting variants<br/>sum, product,<br/>permutations, combinations"] --> P["probability<br/>share of favourable"]
  P --> U["conditional probability<br/>and independence"]
  P --> E["expected value<br/>average over probabilities"]
```

## Preparation

Python 3.12 or newer is needed; the example runs with `python app.py` and needs no libraries. `fractions.Fraction` is used for exact fractions and logarithms from `math` for large `n`.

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
1/6 1/6 1/6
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

## A scenario: brute-force size, hash collisions and rare events

Four practical questions answered by combinatorics and probability. How many passwords must be tried with an alphabet of 62 symbols at 10⁹ guesses per second? What is the probability that among `n` keys two have the same hash (the birthday paradox)? How many attempts are needed on average until the first success? How far can an alarm be trusted for a rare event? The product in the collision probability is computed through logarithms so that large `n` does not slow the calculation.

`app.py`:

```python
import math
from fractions import Fraction

# 1. Size of a brute-force search
alphabet = 62                      # a-z, A-Z, 0-9
for length in (6, 8, 10):
    space = alphabet ** length
    seconds = space / 10**9        # 10^9 guesses per second
    print(f"length {length:2}: {space:.3e} passwords, {seconds:,.0f} s = {seconds / 86400:,.1f} days")

# 2. Birthday paradox: probability of at least one hash collision
def collision_probability(n, buckets):
    """1 - prod((buckets - i) / buckets); logs keep large n fast and accurate."""
    log_no_collision = sum(math.log1p(-i / buckets) for i in range(n))
    return -math.expm1(log_no_collision)

for n in (10, 23, 57):
    print(f"{n:2} people, 365 days: {collision_probability(n, 365):.3f}")
print("1000 keys in 2**32 buckets:", f"{collision_probability(1000, 2**32):.6f}")
print("77000 keys in 2**32 buckets:", f"{collision_probability(77000, 2**32):.3f}")

# 3. Expected number of attempts until the first success is 1/p
p = Fraction(1, 6)
expected = sum(k * (1 - p) ** (k - 1) * p for k in range(1, 400))
print("expected rolls until a six:", round(float(expected), 6), "= 1/p =", 1 / p)

# 4. Conditional probability: a rare event and a good test
prevalence = Fraction(1, 1000)       # P(bug)
sensitivity = Fraction(99, 100)      # P(alarm | bug)
false_alarm = Fraction(5, 100)       # P(alarm | no bug)
p_alarm = sensitivity * prevalence + false_alarm * (1 - prevalence)
p_bug_given_alarm = sensitivity * prevalence / p_alarm
print("P(bug | alarm) =", f"{float(p_bug_given_alarm):.4f}")
```

```text
length  6: 5.680e+10 passwords, 57 s = 0.0 days
length  8: 2.183e+14 passwords, 218,340 s = 2.5 days
length 10: 8.393e+17 passwords, 839,299,366 s = 9,714.1 days
10 people, 365 days: 0.117
23 people, 365 days: 0.507
57 people, 365 days: 0.990
1000 keys in 2**32 buckets: 0.000116
77000 keys in 2**32 buckets: 0.499
expected rolls until a six: 6.0 = 1/p = 6
P(bug | alarm) = 0.0194
```

### Walkthrough

- The number of passwords `62ˡ` grows as a power of the length: 6 symbols — 5.68·10¹⁰ (57 seconds at 10⁹ guesses per second), 8 symbols — 2.18·10¹⁴ (about 2.5 days), 10 symbols — 8.39·10¹⁷ (about 9700 days, around 27 years). Each extra symbol multiplies the work by 62: the product rule.
- The birthday paradox: with 23 people the probability of a shared birthday is already 0.507, with 57 it is 0.990. With 2³² hash buckets (4.3 billion), 1000 keys give a collision with probability 0.000116, but with 77000 keys the probability is about 0.5. The threshold is of order √N, not N: so short hashes and random identifiers collide much earlier than it seems.
- The expected number of rolls until the first six is 6 = 1/p: the expected number of attempts until success equals the inverse of the success probability (the geometric distribution).
- A test with 99 % sensitivity and 5 % false alarms at a bug rate of 1 in 1000 gives `P(bug | alarm) = 0.0194`: only about 2 % of alarms are real, because the bug is rare and false alarms among the 999 healthy cases outnumber the real ones. This is Bayes' formula; it is forgotten when tuning alerts and medical tests.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| estimating the size of a search (passwords, states) | the product rule, powers | a run “let's see how long it takes” |
| probability of hash or identifier collisions | the birthday paradox, √N | the linear estimate `n / N` |
| average number of attempts, average cost | the expected value | the worst case where average load matters |
| assessing the reliability of a test or an alert | Bayes' formula | equating “99 % accuracy” with “99 % of alarms are real” |
| outcomes are not equally likely | weighted probabilities, distributions | dividing by the number of outcomes |

Comparison with analogues: Estimating the size of a search is the basis of [complexity analysis](../../../algorithms/modules/01-complexity-analysis/overview.en.md) and [cryptography](../../../cryptography/overview.en.md): the strength of a password or key is the size of the search space. Probabilistic structures (the Bloom filter, hash tables) count the probability of collisions, and [probability in networks and distributed systems](../../../distributed-systems/overview.en.md) determines failure rates. Formulas give an exact closed-form answer, while [tests with random inputs](../../../testing/overview.en.md) and Monte Carlo simulation give an approximate one when a formula is hard to derive. The expected value underlies estimates of average time ([hash tables](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md), quicksort).

## Try it yourself

1. Change the alphabet in the scenario to 36 symbols (lowercase letters and digits) and the length to 8. How many seconds of search?
2. Find the number of keys at which the collision probability in 2¹⁶ buckets first reaches 0.5.
3. Put the bug rate 1 in 10 instead of 1 in 1000. How does `P(bug | alarm)` change?

<details>
<summary>Answers</summary>

1. 36⁸ = 2.82·10¹², that is about 2821 seconds (around 47 minutes): a smaller alphabet shortens the search thousands of times compared with 62⁸. Length matters more than alphabet size: each extra symbol multiplies by the alphabet size.
2. About √(2·ln 2 · 65536) ≈ 301 keys: at 302 the probability is 0.5007, at 301 it is 0.4984. By order of magnitude the threshold is √N, not N/2 = 32768.
3. The probability rises to 0.6875: the more frequent the event, the bigger the share of real alarms. The credibility of a signal depends not only on the accuracy of the test but also on how often the sought event occurs.

</details>

## Summary

- The number of variants is counted with the sum and product rules; order matters — arrangements, does not matter — combinations.
- With equally likely outcomes the probability is the share of favourable outcomes; `Fraction` is used for exact answers.
- Conditional probability and Bayes' formula explain why an alarm for a rare event is more often false.
- The expected value is a weighted average; the number of attempts until success with probability `p` is `1/p`.
- The search space grows as a power, collisions appear at about `√N` elements.

**Next:** how to model relations between objects and find paths is in [module 04](../04-graph-theory/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md). Back: [02 · Sets, relations, functions](../02-sets-relations-functions/overview.en.md).
- [Algorithms: complexity analysis](../../../algorithms/modules/01-complexity-analysis/overview.en.md) — brute force and its size.

## Sources

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Python: `math.comb`, `math.perm`](https://docs.python.org/3/library/math.html#math.comb), [`fractions`](https://docs.python.org/3/library/fractions.html), [`itertools`](https://docs.python.org/3/library/itertools.html)
