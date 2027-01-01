---
title: "07 · Random numbers and statistics: expert"
lang: en
track: numpy
kind: module
doc: expert
slug: 07-random-and-statistics
part: 2
tags: [numpy, random, generator, sorting, quantiles]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 07 · Random numbers and statistics: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## The structure of a generator and independent streams

A `Generator` consists of two parts. The **BitGenerator** (PCG64 by default) produces random bits, and the `Generator` turns them into distributions. The seed first goes through a `SeedSequence`, which mixes even similar numbers 1, 2, 3.

```python
import numpy as np

root = np.random.default_rng(seed=7)
first, second = root.spawn(2)                       # independent generators for workers
print(first.integers(0, 100, 4), second.integers(0, 100, 4))

seeds = np.random.SeedSequence(7).spawn(2)
print(np.random.default_rng(seeds[0]).integers(0, 100, 4))
print(type(root.bit_generator).__name__)
state = root.bit_generator.state
a = root.random()
root.bit_generator.state = state
print(a == root.random())
```

```text
[30 79 20  5] [68 48 39  5]
[30 79 20  5]
PCG64
True
```

- `spawn` creates independent generators for processes and threads. Taking `seed + i` is less reliable.
- `SeedSequence(7).spawn(2)` gives the same streams as `default_rng(7).spawn(2)`: the result does not depend on the order in which the processes work.
- The state can be saved and restored.
- One generator shared by threads gives no repeatability: the order of calls is random.

The sequence for one `seed` may change between NumPy versions: `Generator` has no guarantee of bitwise repetition (the NEP 19 policy). If the numbers themselves matter, save the data, not the seed.

## Reference

| Group | `Generator` methods |
|---|---|
| main | `random`, `integers`, `choice`, `bytes` |
| permutations | `shuffle` (in place), `permutation` (a copy), `permuted` (every row separately) |
| continuous | `uniform`, `normal`, `standard_normal`, `exponential`, `gamma`, `beta`, `lognormal`, `chisquare`, `standard_t`, `pareto`, `weibull`, `triangular` |
| discrete | `poisson`, `binomial`, `geometric`, `negative_binomial`, `hypergeometric`, `zipf` |
| multidimensional | `multivariate_normal`, `multinomial`, `dirichlet`, `multivariate_hypergeometric` |

| Group | Functions |
|---|---|
| sorting | `sort`, `argsort`, `lexsort`, `partition`, `argpartition` |
| search | `searchsorted`, `argmax`, `isin`, `intersect1d`, `union1d`, `setdiff1d` |
| order and spread | `median`, `quantile`, `percentile`, `ptp`, `var`, `std` |
| relation | `corrcoef`, `cov`, `polyfit` |
| counting | `unique`, `unique_counts`, `bincount`, `histogram`, `histogram2d`, `digitize` |

## The best k without full sorting

```python
import numpy as np

rng = np.random.default_rng(seed=2)
sold = rng.integers(0, 1_000_000, size=100_000)
top = np.argpartition(sold, -3)[-3:]                # three largest, in any order
top = top[np.argsort(sold[top])[::-1]]
print(sold[top])
print(np.array_equal(np.sort(sold)[::-1][:3], sold[top]))
```

```text
[999976 999960 999958]
True
```

`argpartition` puts the k-th element in its place in linear time: larger ones are on the right, smaller ones on the left, and there is no order inside the parts. Only k values remain to be sorted.

## A quantile: thirteen definitions

```python
import numpy as np

a = np.array([1, 2, 3, 4])
for method in ("linear", "lower", "higher", "median_unbiased"):
    print(f"{method:16}", np.quantile(a, 0.4, method=method).round(3))
print(np.quantile([10, 20, 30], 0.5, weights=[1, 1, 5], method="inverted_cdf"))
```

```text
linear           2.2
lower            2
higher           3
median_unbiased  2.067
30
```

When the needed point falls between values, it is computed in different ways: the `method` parameter chooses one of 13. The default is linear interpolation. In SQL and other programs the definition may differ, and the reports will not match. Weights are supported only by `method="inverted_cdf"`.

## Gotcha: a new generator on every call and the old API

```python
import numpy as np

def noise(n):
    return np.random.default_rng(0).normal(size=n)     # a new generator on every call

print(np.array_equal(noise(3), noise(3)))

np.random.seed(0)                                      # the old global state
before = np.random.rand()
np.random.seed(0)
print(before == np.random.rand(), before == np.random.default_rng(0).random())
```

```text
True
True False
```

- A function with a hard-coded `seed` returns the same "noise".
- The old API (`np.random.seed`, `rand`, `randn`) uses a shared state: someone else's library can shift it. It is kept for compatibility and gives other numbers.

## Gotcha: sorting

```python
import numpy as np

a = np.array([2, 1, 2, 1])
print(np.argsort(a, kind="stable"))
words = np.array(["b", "a", "C"])
print(np.sort(words), np.argsort(-np.array([1, 2], dtype=np.uint8)))

rng = np.random.default_rng(0)
table = np.arange(6).reshape(3, 2)
rng.shuffle(table)                                  # rows move as a whole
print(table.tolist())
print(rng.permuted(np.arange(6).reshape(2, 3), axis=1).tolist())
```

```text
[1 3 0 2]
['C' 'a' 'b'] [1 0]
[[4, 5], [0, 1], [2, 3]]
[[2, 1, 0], [5, 3, 4]]
```

- Only `kind="stable"` guarantees the order of equal elements.
- Strings are sorted by character codes: capitals go before lowercase letters.
- The minus for a descending order breaks on unsigned numbers: −1 turns into 255.
- `shuffle` and `permutation` move whole rows, `permuted` moves elements inside the rows.

## Interview questions

<details>
<summary>What is a `seed` for?</summary>


To repeat the result: tests, debugging, research. It does not make the numbers less random statistically.


</details>

<details>
<summary>Why is `default_rng` better than `np.random.seed`?</summary>


A generator is a separate object without shared state, the algorithm is faster and better, it can be passed as an argument and multiplied with `spawn`.


</details>

<details>
<summary>Is `numpy.random` suitable for tokens?</summary>


No: the state can be restored from the output. `secrets` is needed.


</details>

<details>
<summary>How to give every process its own random numbers?</summary>


`rng.spawn(n)` or `SeedSequence(seed).spawn(n)`.


</details>

<details>
<summary>How to take the 10 best out of a million?</summary>


`argpartition(a, -10)[-10:]`, then sort the ten values. This is O(n) instead of O(n log n).


</details>

<details>
<summary>How is the median better than the mean and how is it worse?</summary>


It is resistant to outliers, but it does not add up: the median of the whole cannot be obtained from the medians of the parts.


</details>

<details>
<summary>What is the bootstrap?</summary>


An estimate of the uncertainty of a statistic by many samples with replacement from the original data.


</details>

<details>
<summary>How to count every value?</summary>


`np.unique(a, return_counts=True)`; for small non-negative integers `np.bincount` is faster.


</details>

<details>
<summary>How to shuffle features and answers consistently?</summary>


One permutation for both arrays: `order = rng.permutation(n)`, then `X[order], y[order]`.


</details>

<details>
<summary>Will the numbers repeat with the same `seed` on another NumPy version?</summary>


Usually yes, but it is not guaranteed for `Generator`.


</details>

## Code review checklist

- The generator is passed as an argument, there is no global `np.random.*`.
- The seed is set in tests and recorded in research results.
- Parallel tasks get generators through `spawn`.
- `secrets` is used for secrets.
- Related arrays are rearranged by one order.
- Means are accompanied by the median or quantiles where outliers are possible.

## Related materials

- [03 · Operations and aggregates](../03-ufuncs-and-aggregation/overview.en.md)
- [The minimum of math for machine learning](../../../machine-learning/modules/02-math-minimum/overview.en.md)
- [Sorting](../../../algorithms/modules/05-sorting/overview.en.md)

## Sources

- [Parallel random number generation](https://numpy.org/doc/stable/reference/random/parallel.html)
- [Compatibility policy](https://numpy.org/doc/stable/reference/random/compatibility.html)
- [numpy.argpartition](https://numpy.org/doc/stable/reference/generated/numpy.argpartition.html)
- [numpy.quantile](https://numpy.org/doc/stable/reference/generated/numpy.quantile.html)
