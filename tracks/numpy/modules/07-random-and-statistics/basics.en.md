---
title: "07 · Random numbers and statistics: basics"
lang: en
track: numpy
kind: module
doc: basics
slug: 07-random-and-statistics
part: 2
tags: [numpy, random, generator, sorting, quantiles]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 07 · Random numbers and statistics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [operations and aggregates](../03-ufuncs-and-aggregation/overview.en.md), [indexing](../02-indexing/overview.en.md) · **Time:** ~1 h

## What this module is about

The shop sells five teapots a day on average. How many to bring for a week? Thirty-five is the average, but in almost half of the weeks it will not be enough. The answer needs two skills: describing the spread of numbers and creating plausible random data. After the module the reader can:

- get random numbers that can be repeated;
- take samples and shuffle;
- sort and find the best ones;
- describe data with the median and quantiles.

## The model: a numbered deck

A **random number generator** is like a huge deck of cards shuffled in advance. The **seed** is the number of the deck. Taking the deck with the same number, one gets the same cards in the same order. For a spectator they are random, and the result can be repeated and checked.

```mermaid
flowchart LR
  S["seed = 1"] --> G["a generator"] --> N1["0.512"] --> N2["0.95"] --> N3["…"]
  S2["seed = 1"] --> G2["another generator"] --> M1["0.512"] --> M2["0.95"] --> M3["…"]
```

## Random numbers

```python
import numpy as np

rng = np.random.default_rng(seed=1)
print(rng.random(3).round(3))                     # fractions from 0 to 1
print(rng.integers(1, 7, size=5))                 # a die: 1..6
print(rng.normal(loc=100, scale=15, size=3).round(1))

again = np.random.default_rng(seed=1)
print(again.random(3).round(3))                   # the same seed, the same numbers
```

```text
[0.512 0.95  0.144]
[5 6 2 2 6]
[ 91.9 108.7 105.5]
[0.512 0.95  0.144]
```

- `random` gives fractions from 0 (inclusive) to 1 (exclusive).
- `integers(1, 7)` gives integers; the right boundary is excluded, as in `range`.
- `normal(loc, scale)` is the **normal distribution**: most values are near the center `loc`, and `scale` sets the spread.
- The second generator with the same `seed` repeated the same fractions.

Without a `seed` the numbers are new every time. For examples, tests and research the `seed` is given.

## Sampling and shuffling

```python
import numpy as np

rng = np.random.default_rng(seed=3)
clients = np.array(["Ann", "Bob", "Cat", "Dan", "Eve"])
print(rng.choice(clients, size=3, replace=False))           # a prize for three
print(rng.choice(["tea", "cup"], size=10, p=[0.7, 0.3]))     # with probabilities
print(rng.permutation(5))                                   # a random order
```

```text
['Ann' 'Eve' 'Cat']
['tea' 'tea' 'tea' 'tea' 'tea' 'cup' 'tea' 'tea' 'tea' 'tea']
[4 0 3 2 1]
```

- `replace=False` means without returning: one client does not get two prizes.
- `p` sets the probabilities; their sum is 1.
- `permutation(5)` gives the numbers 0…4 in a random order.

## Sorting and rating

```python
import numpy as np

names = np.array(["tea", "cup", "pot", "spoon"])
sold = np.array([30, 12, 7, 45])
print(np.sort(sold), sold)
order = np.argsort(sold)[::-1]
print(names[order])
print("best two:", names[order[:2]])
```

```text
[ 7 12 30 45] [30 12  7 45]
['spoon' 'tea' 'cup' 'pot']
best two: ['spoon' 'tea']
```

`np.sort` returns a new ordered array, the original does not change. `np.argsort` returns not the values but the **positions** in ascending order. They rearrange any related array: the names lined up by sales.

## The mean deceives

Five ordinary receipts and one wholesale receipt:

```python
import numpy as np

receipts = np.array([120, 130, 90, 110, 100, 5000])
print("mean:  ", receipts.mean().round(1))
print("median:", np.median(receipts))
print("quartiles:", np.quantile(receipts, [0.25, 0.5, 0.75]))
print("std:   ", receipts.std().round(1))
```

```text
mean:   925.0
median: 115.0
quartiles: [102.5 115.  127.5]
std:    1822.4
```

- The mean 925 is like none of the receipts: an outlier pulled it away.
- The **median** is the middle of the ordered row; one large purchase hardly moved it.
- The **quantile** 0.25 is the value below which a quarter of the data lies. The middle half of the receipts is between the quantiles 0.25 and 0.75.

Back to the stock. The overview example created a thousand possible weeks, and `quantile(week, 0.95)` answered how many are needed to have enough in 95% of them. The number came not from a formula but from observing the model.

## When to use it

**Suitable:** simulating demand and queues, random splits for machine learning, test data, describing observations.

**Not suitable, take something else:**

- passwords and tokens → the `secrets` module: the NumPy sequence can be predicted;
- hypothesis tests and exact distributions → `scipy.stats`;
- one random number in an ordinary program → the standard `random`.

| | `random` | `numpy.random` | `secrets` |
|---|---|---|---|
| A million numbers | slow | fast | not for this |
| Repeatability | `seed` | `seed` | no, on purpose |
| Distributions | the main ones | dozens | no |
| Security | no | no | yes |

## Try it yourself

<details>
<summary>Throw two dice 100,000 times. How often does 7 come up, and how often 2?</summary>


```python
import numpy as np

rng = np.random.default_rng(seed=0)
dice = rng.integers(1, 7, size=(100_000, 2)).sum(axis=1)
print((dice == 7).mean().round(2), (dice == 2).mean().round(2))
```

```text
0.17 0.03
```

By the formula 6/36 ≈ 0.17 and 1/36 ≈ 0.03. The mean of a mask is the share of true values.


</details>

<details>
<summary>Remove the `seed` and run the example with `default_rng()` twice. What changes?</summary>


The numbers differ on every run: the seed is taken from the operating system.


</details>

<details>
<summary>What does `np.median([1, 2, 3, 100])` return?</summary>


`2.5`: with an even count the mean of the two middle values is taken.


</details>

## Beginner mistakes

- ❌ `np.random.seed(0)` and `np.random.rand()` → ✅ `rng = np.random.default_rng(0)`: the old way changes the shared state of the program.
- ❌ Creating a generator with a constant `seed` inside a function → ✅ pass `rng` as an argument.
- ❌ `rng.integers(1, 6)` for a die → ✅ `rng.integers(1, 7)`.
- ❌ Describing salaries and receipts with the mean alone → ✅ add the median and quantiles.

## Summary

- `default_rng(seed)` is reproducible randomness.
- `choice` and `permutation` take samples and shuffle.
- `argsort` gives the order for related arrays.
- The median and quantiles are resistant to outliers.

**Next:** the relation of several quantities is the business of matrices: [module 08](../08-linear-algebra/overview.en.md).

## Related materials

- [03 · Operations and aggregates](../03-ufuncs-and-aggregation/overview.en.md)
- [The minimum of math for machine learning](../../../machine-learning/modules/02-math-minimum/overview.en.md)
- [Sorting](../../../algorithms/modules/05-sorting/overview.en.md)

## Sources

- [Random sampling](https://numpy.org/doc/stable/reference/random/index.html)
- [Random Generator](https://numpy.org/doc/stable/reference/random/generator.html)
- [Sorting, searching, and counting](https://numpy.org/doc/stable/reference/routines.sort.html)
