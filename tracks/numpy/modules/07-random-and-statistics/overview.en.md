---
title: "07 · Random numbers and statistics"
lang: en
track: numpy
kind: module
doc: overview
slug: 07-random-and-statistics
part: 2
levels: [1, 2, 3, 4]
tags: [numpy, random, generator, sorting, quantiles]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 07 · Random numbers and statistics

🌐 [Русский](overview.ru.md) · **English**

> `default_rng(seed)` creates reproducible randomness, and `sort`, `median` and `quantile` describe a distribution better than the mean alone.

## In brief

The module is about two things usually needed together: how to describe a set of numbers and how to play "what if" on random data.

## Key ideas

- Random numbers are taken from the generator `np.random.default_rng(seed)`; the same `seed` gives the same numbers.
- `integers`, `random`, `normal`, `poisson`, `choice` cover most tasks.
- The median and quantiles are resistant to outliers, the mean is not.
- `argsort` returns the order by which related arrays can be rearranged.
- A thousand random weeks answer the question about the stock without formulas.

## Minimal example

```python
import numpy as np

rng = np.random.default_rng(seed=42)
demand = rng.poisson(lam=5, size=(1000, 7))       # 1000 possible weeks
week = demand.sum(axis=1)
print("average:", week.mean().round(1))
print("95% of weeks need at most:", np.quantile(week, 0.95))
```

```text
average: 35.2
95% of weeks need at most: 45.0
```

## When to use it and when not

| Task | Tool |
|---|---|
| samples, simulation, splitting data | `numpy.random` |
| passwords, tokens | the `secrets` module |
| hypothesis tests, fitting distributions | `scipy.stats` |
| a report on table columns | [`describe` in pandas](../../../pandas/modules/02-series-and-dataframe/overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | the generator, samples, sorting, median and quantiles |
| [2. Advanced](advanced.en.md) | demand simulation, bootstrap, histogram, counting unique values, correlation |
| [3. Expert](expert.en.md) | independent streams, `SeedSequence`, `partition`, quantile methods, reference, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn numpy 07-random-and-statistics level 5` |
| 6. Tests | not created yet — `/learn numpy 07-random-and-statistics level 6` |

## Related materials

- [03 · Operations and aggregates](../03-ufuncs-and-aggregation/overview.en.md)
- [The minimum of math for machine learning](../../../machine-learning/modules/02-math-minimum/overview.en.md)
- [Sorting](../../../algorithms/modules/05-sorting/overview.en.md)
