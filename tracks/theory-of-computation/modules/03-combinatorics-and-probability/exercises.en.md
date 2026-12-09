---
title: "Exercises: combinatorics and probability"
lang: en
track: theory-of-computation
kind: module
doc: exercises
slug: 03-combinatorics-and-probability
part: 1
tags: [combinatorics, probability, bayes, birthday-paradox, expectation]
status: draft
updated: 2026-12-09
---

# Exercises: combinatorics and probability

🌐 [Русский](exercises.ru.md) · **English**

> Try on your own first; hints and solutions are under spoilers. Setup:

```python
import math, itertools
from fractions import Fraction as F
```

## 1. A poker flush

How many 5-card hands from a 52-card deck are a flush (all cards of one suit, any ranks)? What is the probability?

<details><summary>Hint</summary>

Choose a suit (4 ways) and 5 cards out of 13. See [combinations](basics.en.md#permutations-arrangements-combinations).

</details>

<details><summary>Solution</summary>

```python
flush = 4 * math.comb(13, 5)
print(flush, math.comb(52, 5), F(flush, math.comb(52, 5)), round(float(F(flush, math.comb(52, 5))), 5))
```

```text
5148 2598960 33/16660 0.00198
```

Straight flushes are included here: the condition is only that the suit is the same.

</details>

## 2. Inclusion–exclusion

How many numbers from 1 to 100 are divisible by at least one of 2, 3, 5? Check the formula by enumeration.

<details><summary>Hint</summary>

`50 + 33 + 20 − 16 − 10 − 6 + 3`. See [inclusion–exclusion](advanced.en.md#inclusionexclusion).

</details>

<details><summary>Solution</summary>

```python
print(sum(1 for n in range(1, 101) if n % 2 == 0 or n % 3 == 0 or n % 5 == 0))
print(50 + 33 + 20 - 16 - 10 - 6 + 3)
```

```text
74
74
```

</details>

## 3. Bayes: a spam filter

20% of emails are spam. A word occurs in 60% of spam and in 5% of ordinary emails. What is the probability of spam if the word is present?

<details><summary>Hint</summary>

`P(spam|word) = P(word|spam)P(spam)/P(word)`. See [Bayes' formula](advanced.en.md#bayes-formula).

</details>

<details><summary>Solution</summary>

```python
spam, w_spam, w_ham = F(1, 5), F(3, 5), F(1, 20)
print(spam * w_spam / (spam * w_spam + (1 - spam) * w_ham))
```

```text
3/4
```

</details>

## 4. Collisions in a table of 1000 cells

For what smallest number of keys does the probability of at least one collision in a table of 1000 cells (uniform placement) exceed 1/2?

<details><summary>Hint</summary>

`1 − (d/d)((d−1)/d)…`; compare with `√(2·1000·ln 2) ≈ 37.2`. See [the birthday paradox](advanced.en.md#the-birthday-paradox).

</details>

<details><summary>Solution</summary>

```python
def birthday(n, d):
    p = F(1)
    for i in range(n):
        p *= F(d - i, d)
    return 1 - p

print(next(n for n in range(1, 2000) if birthday(n, 1000) > F(1, 2)))
```

```text
38
```

Already with 38 keys a collision is more likely than not.

</details>

## 5. Linearity of expectation

Find by enumeration the average number of heads in 10 flips and the expected maximum of two dice.

<details><summary>Hint</summary>

Enumerate `itertools.product((0, 1), repeat=10)`; the maximum over 36 pairs. See [linearity](advanced.en.md#linearity-of-expectation).

</details>

<details><summary>Solution</summary>

```python
heads = F(sum(sum(s) for s in itertools.product((0, 1), repeat=10)), 2 ** 10)
print(heads)
print(F(sum(max(a, b) for a in range(1, 7) for b in range(1, 7)), 36))
```

```text
5
161/36
```

On average `10 · 1/2 = 5` heads, as linearity gives. The maximum is not linear: the answer is `161/36 ≈ 4.47`, not a sum of means.

</details>
