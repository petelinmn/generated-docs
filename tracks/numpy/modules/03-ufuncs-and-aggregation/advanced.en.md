---
title: "03 · Operations and aggregates: advanced"
lang: en
track: numpy
kind: module
doc: advanced
slug: 03-ufuncs-and-aggregation
part: 1
tags: [numpy, ufunc, aggregation, axis, nan]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 03 · Operations and aggregates: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Where to write the result

Every operation creates a new array. The `out` parameter and the operators `+=`, `*=` write to an existing one:

```python
import numpy as np

a = np.array([1.0, 2.0, 3.0])
buffer = np.empty_like(a)
np.multiply(a, 10, out=buffer)
print(buffer)
a *= 2                          # the same memory
print(a)

counts = np.array([1, 2, 3])
try:
    counts *= 1.5
except TypeError as error:
    print(error)
```

```text
[10. 20. 30.]
[2. 4. 6.]
Cannot cast ufunc 'multiply' output from dtype('float64') to dtype('int64') with casting rule 'same_kind'
```

`counts *= 1.5` is forbidden: a fractional result does not fit an integer array without loss, and the type of an array does not change in place. The solutions: `counts = counts * 1.5` or a fractional array from the start.

## A running total and a moving average

```python
import numpy as np

sold = np.array([3, 5, 0, 2, 4, 9, 7])
print(sold.cumsum())
print(np.diff(sold))
print(np.maximum.accumulate(sold))

total = np.concatenate([[0], sold.cumsum()])
window = 3
print((total[window:] - total[:-window]) / window)
print(np.convolve(sold, np.ones(window) / window, mode="valid").round(2))
```

```text
[ 3  8  8 10 14 23 30]
[ 2 -5  2  2  5 -2]
[3 5 5 5 5 9 9]
[2.66666667 2.33333333 2.         5.         6.66666667]
[2.67 2.33 2.   5.   6.67]
```

- `cumsum` is the running total, `diff` the changes from day to day (one element shorter).
- `np.maximum.accumulate` is the maximum up to the current day.
- The sum of a window is the difference of two running totals, so the time does not depend on the width of the window. `np.convolve` computes the same directly.

On fractional data the running sum accumulates the rounding error: for very long rows with numbers of different scale `convolve` is more reliable.

## Shares and a weighted mean

```python
import numpy as np

sales = np.array([[3, 5, 0, 2], [1, 0, 4, 5], [7, 2, 0, 1]])
share = sales / sales.sum(axis=1, keepdims=True)
print(share)
print(share.sum(axis=1))
print(sales.sum(axis=(0, 1)), sales.sum(axis=-1))

price = np.array([250, 90, 400])
qty = np.array([1, 8, 1])
print(price.mean(), np.average(price, weights=qty))
```

```text
[[0.3 0.5 0.  0.2]
 [0.1 0.  0.4 0.5]
 [0.7 0.2 0.  0.1]]
[1. 1. 1.]
30 [10 10 10]
246.66666666666666 137.0
```

- `keepdims=True` leaves the folded axis with length 1, and the table is divided by the total without reshaping. Without it `(3, 4) / (3,)` would raise an error.
- Several axes are folded with a tuple, the last one is denoted by `-1`.
- The average price of a product and the average price of a **sold item** are different quantities: the second is computed by `np.average` with weights.

## An aggregate with a condition

```python
import numpy as np

sales = np.array([[3, 5, 0, 2], [1, 0, 4, 6]])
print(sales.mean(axis=1))
print(sales.mean(axis=1, where=sales > 0))
print(np.max(sales, axis=1, where=sales < 5, initial=0))
```

```text
[2.5  2.75]
[3.33333333 3.66666667]
[3 4]
```

The mean over the days with sales is computed without copying and without `nan`. `max` and `min` need `initial`: if there are no matching elements, it becomes the result.

## Your own functions

```python
import timeit
import numpy as np

def label(x):
    return "low" if x < 5 else "ok"

stock = np.arange(100_000) % 10
vectorized = np.vectorize(label)
print(vectorized(stock[:6]), np.where(stock[:6] < 5, "low", "ok"))

slow = min(timeit.repeat(lambda: vectorized(stock), number=1, repeat=3))
fast = min(timeit.repeat(lambda: np.where(stock < 5, "low", "ok"), number=1, repeat=3))
print("np.where is faster at least 3 times:", slow / fast > 3)
```

```text
['low' 'low' 'low' 'low' 'low' 'ok'] ['low' 'low' 'low' 'low' 'low' 'ok']
np.where is faster at least 3 times: True
```

`np.vectorize` is a convenient wrapper, not an acceleration: inside it is an ordinary Python loop. Conditions are turned into `where` and `select`, the rest into ready functions; what to do when this is impossible is shown in [module 11](../11-performance/overview.en.md).

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `nanmean` "just in case" | nobody notices the gaps | count `isnan().sum()` first |
| a mean of means | distortion when the counts differ | `average(weights=…)` or the total sum / the total count |
| `divide(where=…)` without `out` | garbage in the skipped places | always pass `out` |
| `np.vectorize` for speed | a Python loop | `where`, `select`, ufuncs |

## Related materials

- [02 · Indexing and slicing](../02-indexing/overview.en.md)
- [Grouping in pandas](../../../pandas/modules/06-groupby/overview.en.md)
- [Data representation, IEEE 754](../../../computer-architecture/modules/01-data-representation/overview.en.md)

## Sources

- [Universal functions](https://numpy.org/doc/stable/reference/ufuncs.html)
- [numpy.average](https://numpy.org/doc/stable/reference/generated/numpy.average.html)
- [numpy.convolve](https://numpy.org/doc/stable/reference/generated/numpy.convolve.html)
- [numpy.vectorize](https://numpy.org/doc/stable/reference/generated/numpy.vectorize.html)
