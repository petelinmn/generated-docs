---
title: "07 · Random numbers and statistics: advanced"
lang: en
track: numpy
kind: module
doc: advanced
slug: 07-random-and-statistics
part: 2
tags: [numpy, random, generator, sorting, quantiles]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 07 · Random numbers and statistics: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Simulation: how much to keep in stock

The demand of a day is a number of independent purchases, and it is described by the **Poisson distribution** with a single parameter, the mean.

```python
import numpy as np

rng = np.random.default_rng(seed=42)
days, runs = 7, 20_000
demand = rng.poisson(lam=5, size=(runs, days)).sum(axis=1)

for stock in (35, 40, 45, 50):
    short = (demand > stock).mean()
    left = np.maximum(stock - demand, 0).mean()
    print(f"stock {stock}: runs out in {short:.1%} of weeks, left on average {left:.1f}")
```

```text
stock 35: runs out in 45.4% of weeks, left on average 2.3
stock 40: runs out in 17.6% of weeks, left on average 5.7
stock 45: runs out in 4.2% of weeks, left on average 10.1
stock 50: runs out in 0.7% of weeks, left on average 15.0
```

The axis of runs and the axis of days are created at once, without a loop. The table shows the price of the decision: a larger stock runs out less often but lies unsold more often. This technique is called the **Monte Carlo method**. Its accuracy grows as the square root of the number of runs: ten times more accurate means a hundred times longer.

## How reliable the median is: the bootstrap

The median was computed from 200 receipts. How much would it change on another two hundred? The **bootstrap** takes many samples with replacement from the available data and looks at the spread of the result:

```python
import numpy as np

rng = np.random.default_rng(seed=5)
receipts = rng.lognormal(mean=6, sigma=0.6, size=200)

samples = rng.choice(receipts, size=(5000, receipts.size), replace=True)
medians = np.median(samples, axis=1)
low, high = np.quantile(medians, [0.025, 0.975])
print(f"median {np.median(receipts):.0f}, 95% interval {low:.0f} .. {high:.0f}")
```

```text
median 379, 95% interval 332 .. 411
```

The interval shows the uncertainty of the estimate. The array of samples has the size 5000 × 200; for large data it is computed in parts.

## A histogram, unique values, counting by groups

```python
import numpy as np

receipts = np.array([120, 130, 90, 110, 100, 480, 310, 250])
counts, edges = np.histogram(receipts, bins=[0, 100, 200, 300, 500])
print(counts, edges)
print(np.digitize(receipts, [100, 200, 300]))

products = np.array(["tea", "cup", "tea", "pot", "tea", "cup"])
names, index, number = np.unique(products, return_inverse=True, return_counts=True)
print(names, number, index)
revenue = np.array([250, 90, 250, 400, 250, 90])
print(np.bincount(index, weights=revenue))
```

```text
[1 4 1 2] [  0 100 200 300 500]
[1 1 0 1 1 3 3 2]
['cup' 'pot' 'tea'] [2 1 3] [2 0 2 1 2 0]
[180. 400. 750.]
```

- `histogram` counts hits in intervals: the left boundary is included, the right one is not, except for the last interval.
- `digitize` returns the number of the interval for every value.
- `unique(return_inverse=True)` replaces names with group numbers, `bincount(weights=…)` adds up the revenue by them. This is `groupby` for one key without pandas.

## The relation of two quantities

```python
import numpy as np

discount = np.array([0, 5, 10, 15, 20])
sold = np.array([10, 12, 17, 18, 25])
print(np.corrcoef(discount, sold).round(3))
slope, intercept = np.polyfit(discount, sold, deg=1)
print(f"each 1% of discount adds {slope:.2f} sales")
```

```text
[[1.    0.972]
 [0.972 1.   ]]
each 1% of discount adds 0.72 sales
```

`corrcoef` returns a matrix: ones on the diagonal, the correlation outside it. `polyfit` fits a line. A correlation does not prove a cause and notices only a linear relation.

## Sorting by several keys and searching

```python
import numpy as np

category = np.array([2, 1, 2, 1])
sold = np.array([7, 30, 12, 30])
print(np.lexsort((-sold, category)))                # by category, then by sold descending
print(np.sort(np.array([3.0, np.nan, 1.0])))
print(np.searchsorted([100, 200, 300], [50, 200, 999], side="right"))
```

```text
[1 3 2 0]
[ 1.  3. nan]
[0 2 3]
```

- In `lexsort` the main key goes **last**.
- `nan` goes to the end in sorting.
- `searchsorted` finds a place in an ordered array by binary search.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| a generator with the same `seed` in every process | identical "random" data | `spawn`, see the [expert part](expert.en.md) |
| `choice` without `replace=False` for prizes | repetitions | `replace=False` |
| a dozen runs | a random answer | thousands and an estimate of the spread |
| conclusions from a correlation over five points | a coincidence | more data, `scipy.stats` |

## Related materials

- [03 · Operations and aggregates](../03-ufuncs-and-aggregation/overview.en.md)
- [The minimum of math for machine learning](../../../machine-learning/modules/02-math-minimum/overview.en.md)
- [Sorting](../../../algorithms/modules/05-sorting/overview.en.md)

## Sources

- [numpy.quantile](https://numpy.org/doc/stable/reference/generated/numpy.quantile.html)
- [numpy.unique](https://numpy.org/doc/stable/reference/generated/numpy.unique.html)
- [numpy.histogram](https://numpy.org/doc/stable/reference/generated/numpy.histogram.html)
- [Generator.choice](https://numpy.org/doc/stable/reference/random/generated/numpy.random.Generator.choice.html)
