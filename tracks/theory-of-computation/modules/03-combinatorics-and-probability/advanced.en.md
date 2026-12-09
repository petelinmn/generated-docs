---
title: "Combinatorics and probability: advanced"
lang: en
track: theory-of-computation
kind: module
doc: advanced
slug: 03-combinatorics-and-probability
part: 1
tags: [combinatorics, inclusion-exclusion, derangements, bayes, monty-hall, expectation, variance, birthday-paradox]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Combinatorics and probability: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~5 h

All examples were run on Python 3.15 (3.12+ will do). The imports and the `P` function are from the [basic level](basics.en.md#probability).

## Permutations with repeats

A word of `n` letters in which a letter repeats `k₁, k₂, …` times has `n! / (k₁! k₂! …)` distinct permutations.

```python
from collections import Counter
w = "MISSISSIPPI"
cnt = math.factorial(len(w))
for c in Counter(w).values():
    cnt //= math.factorial(c)
print(cnt, len(set(itertools.permutations("AABB"))), math.factorial(4) // (math.factorial(2) ** 2))
```

```text
34650 6 6
```

"MISSISSIPPI" has 34,650 distinct permutations; "AABB" has six, matching the formula `4!/(2!·2!)`.

## Stars and bars

How many ways to choose non-negative integers `x₁ + x₂ + x₃ = 5`? Lay out 5 "stars" and 2 bars: choose the places for the bars — `C(5 + 3 − 1, 3 − 1)`.

```python
sol = sum(1 for t in itertools.product(range(6), repeat=3) if sum(t) == 5)
print(sol, math.comb(5 + 3 - 1, 3 - 1))
```

```text
21 21
```

In general: the number of solutions of `x₁ + … + x_m = n` in non-negative integers is `C(n + m − 1, m − 1)`.

## Inclusion–exclusion

The size of a union: `|A ∪ B ∪ C| = Σ|A| − Σ|A ∩ B| + |A ∩ B ∩ C|`. How many numbers from 1 to 100 are divisible by 2, 3 or 5?

```python
print(sum(1 for n in range(1, 101) if n % 2 == 0 or n % 3 == 0 or n % 5 == 0), 50 + 33 + 20 - 16 - 10 - 6 + 3)
```

```text
74 74
```

A **derangement** is a permutation without fixed points. Their number is `D(n) = Σ (−1)ᵏ n!/k!`:

```python
def der(n):
    return sum((-1) ** k * math.factorial(n) // math.factorial(k) for k in range(n + 1))

print([der(n) for n in range(0, 8)], sum(1 for p in itertools.permutations(range(5)) if all(p[i] != i for i in range(5))))
print(float(F(der(10), math.factorial(10))), 1 / math.e)
```

```text
[1, 0, 1, 2, 9, 44, 265, 1854] 44
0.3678794642857143 0.36787944117144233
```

For `n = 5` the formula gives 44 and enumeration confirms it. The share of derangements quickly approaches `1/e ≈ 0.3679`.

## The generalized pigeonhole principle

If `n` items lie in `m` boxes, some box has at least `⌈n/m⌉` items: 367 people and 366 possible birthdays — at least `⌈367/366⌉ = 2` in one; 100 people and 12 months — at least `⌈100/12⌉ = 9` were born in the same month.

## Bayes' formula

`P(A|B) = P(B|A)·P(A) / P(B)`, where `P(B) = P(B|A)P(A) + P(B|¬A)P(¬A)`. A rare disease (1%), the test detects the sick in 95% of cases and wrongly fires for the healthy in 5%:

```python
prev = F(1, 100); sens = F(95, 100); fp = F(5, 100)
post = sens * prev / (sens * prev + fp * (1 - prev))
print(post, float(post))
```

```text
19/118 0.16101694915254236
```

After a positive test the probability of the disease is only about 16%, because there are far more healthy people. A typical mistake is to confuse `P(test+ | sick)` and `P(sick | test+)`.

## The Monty Hall problem

Three doors, a prize behind one. You picked a door, the host (who knows where the prize is) opened another door with no prize. Should you switch? An exact count over all outcomes:

```python
def monty(switch):
    win = 0
    for car in range(3):
        for pick in range(3):
            opts = [d for d in range(3) if d != pick and d != car]
            for host in opts:
                w = F(1, 3) * F(1, 3) * F(1, len(opts))
                final = pick if not switch else next(d for d in range(3) if d not in (pick, host))
                if final == car:
                    win += w
    return win

print(monty(False), monty(True))
```

```text
1/3 2/3
```

Switching wins in `2/3` of cases: the host adds information by opening an empty door.

## Linearity of expectation

`E[X + Y] = E[X] + E[Y]` **always**, even if `X` and `Y` are dependent. Example: how many fixed points does a random permutation have on average? Each position is fixed with probability `1/n`, so in total `n · 1/n = 1`:

```python
perms = list(itertools.permutations(range(6)))
print(F(sum(sum(1 for i in range(6) if p[i] == i) for p in perms), len(perms)))
```

```text
1
```

The average number of fixed points is 1, whatever `n` is.

## Variance

`Var(X) = E[(X − E[X])²]` is a measure of spread. For a die:

```python
E = F(7, 2)
V = sum(F((k - E) ** 2, 6) for k in range(1, 7))
print(V, float(V))
```

```text
35/12 2.9166666666666665
```

## The birthday paradox

The probability of at least one match among `n` people: `1 − (365/365)(364/365)…((365−n+1)/365)`.

```python
def birthday(n, d=365):
    p = F(1)
    for i in range(n):
        p *= F(d - i, d)
    return 1 - p

print([(n, round(float(birthday(n)), 4)) for n in (10, 22, 23, 30, 50, 70)])
print(next(n for n in range(1, 400) if birthday(n) > F(1, 2)))
```

```text
[(10, 0.1169), (22, 0.4757), (23, 0.5073), (30, 0.7063), (50, 0.9704), (70, 0.9992)]
23
```

Already with 23 people the probability is above 1/2. For hashes with `d` possible values a collision is expected at `n ≈ √(2·d·ln 2)` values.

## Waiting times

The number of coin flips until the first head: `E = Σ k/2ᵏ = 2`. The coupon collector: to collect all 6 different ones you need on average `6·(1 + 1/2 + … + 1/6) = 14.7` purchases.

```python
print(float(sum(F(k, 2 ** k) for k in range(1, 60))))
print(float(6 * sum(F(1, k) for k in range(1, 7))))
```

```text
2.0
14.7
```

## Catalan and Bell numbers

Catalan numbers `C(2n, n)/(n+1)` count balanced bracket sequences and binary trees; Bell numbers count partitions of a set.

```python
print([math.comb(2 * n, n) // (n + 1) for n in range(8)])
def partitions(s):
    if not s:
        yield []; return
    f, *rest = s
    for p in partitions(rest):
        yield [[f]] + p
        for i in range(len(p)):
            yield p[:i] + [[f] + p[i]] + p[i + 1:]
print([sum(1 for _ in partitions(list(range(n)))) for n in range(0, 7)])
```

```text
[1, 1, 2, 5, 14, 42, 132, 429]
[1, 1, 2, 5, 15, 52, 203]
```

## Best practices

- ✅ Check a formula by enumeration for a small `n`.
- ✅ For probabilities use `Fraction` while the numbers are small.
- ✅ State the sample space clearly before counting.
- ✅ For an average use linearity of expectation: it does not require independence.

## Common mistakes

- ❌ Applying the formula for distinguishable items to identical ones → ✅ divide by `k!` for repeats.
- ❌ Confusing `P(A|B)` and `P(B|A)` → ✅ Bayes' formula.
- ❌ Assuming independence where there is none → ✅ check `P(A∩B) = P(A)P(B)`.
- ❌ Adding expectations only for independent variables → ✅ linearity always works, while variance adds for independent ones.

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [Algorithms: probabilistic structures](../../../algorithms/modules/15-probabilistic-structures/overview.en.md) — Bloom filters and collisions; [04 · Graph theory](../04-graph-theory/overview.en.md) — trees and Catalan numbers.

## Sources

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Wikipedia: Birthday problem](https://en.wikipedia.org/wiki/Birthday_problem), [Monty Hall problem](https://en.wikipedia.org/wiki/Monty_Hall_problem), [Derangement](https://en.wikipedia.org/wiki/Derangement)
