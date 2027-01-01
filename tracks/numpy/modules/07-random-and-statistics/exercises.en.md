---
title: "Exercises: 07 · Random numbers and statistics"
lang: en
track: numpy
kind: module
doc: exercises
slug: 07-random-and-statistics
part: 2
tags: [numpy, random, generator, sorting, quantiles]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Exercises: 07 · Random numbers and statistics

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. The lottery

**Task:** choose 6 different numbers from 1 to 49 and print them in ascending order.

<details>
<summary>Hint</summary>


`choice` without replacement.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

rng = np.random.default_rng(seed=10)
numbers = np.sort(rng.choice(np.arange(1, 50), size=6, replace=False))
print(numbers, np.unique(numbers).size)
```

```text
[10 13 35 39 41 44] 6
```


</details>

## 2. Outliers

**Task:** mark the values farther than one and a half interquartile ranges from the quartiles and compute the mean without them.

<details>
<summary>Hint</summary>


The interquartile range is the difference of the quantiles 0.75 and 0.25.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

def outliers(values):
    q1, q3 = np.quantile(values, [0.25, 0.75])
    spread = q3 - q1
    return (values < q1 - 1.5 * spread) | (values > q3 + 1.5 * spread)

receipts = np.array([120, 130, 90, 110, 100, 5000])
print(receipts[outliers(receipts)], receipts[~outliers(receipts)].mean())
```

```text
[5000] 110.0
```


</details>

## 3. The training and test parts

**Task:** split the numbers 0…n−1 randomly into two parts without intersection; the test share is an argument, the generator is passed from outside.

<details>
<summary>Hint</summary>


A permutation and two slices.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

def split(n, test_share, rng):
    order = rng.permutation(n)
    border = round(n * test_share)
    return order[border:], order[:border]

train, test = split(10, 0.2, np.random.default_rng(seed=1))
print(train, test, np.intersect1d(train, test).size)
```

```text
[7 0 1 2 5 9 6 3] [8 4] 0
```


</details>

## 4. Does the new shop window work

**Task:** receipts before and after are given. Estimate whether the difference of means could appear by chance: shuffle all the receipts many times, split them into two groups and see how often the difference is not less than the observed one.

<details>
<summary>Hint</summary>


`np.tile` creates a table of runs, `rng.permuted(axis=1)` shuffles every row.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

def permutation_test(a, b, rng, runs=10_000):
    observed = b.mean() - a.mean()
    both = np.concatenate([a, b])
    mixed = rng.permuted(np.tile(both, (runs, 1)), axis=1)
    difference = mixed[:, a.size:].mean(axis=1) - mixed[:, :a.size].mean(axis=1)
    return observed, (np.abs(difference) >= abs(observed)).mean()

rng = np.random.default_rng(seed=4)
old, new = rng.normal(100, 20, 50), rng.normal(115, 20, 50)
observed, p = permutation_test(old, new, rng)
print(f"difference {observed:.1f}, p < 0.01: {p < 0.01}")
```

```text
difference 16.2, p < 0.01: True
```

This is a permutation test: the share of such runs is an estimate of the p-value.


</details>
