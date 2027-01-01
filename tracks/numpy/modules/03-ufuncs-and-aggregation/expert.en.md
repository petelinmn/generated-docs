---
title: "03 · Operations and aggregates: expert"
lang: en
track: numpy
kind: module
doc: expert
slug: 03-ufuncs-and-aggregation
part: 1
tags: [numpy, ufunc, aggregation, axis, nan]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 03 · Operations and aggregates: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## What a ufunc is

A universal function is an `np.ufunc` object: a set of compiled loops, one per combination of types. On a call NumPy combines the shapes, chooses the loop by the types and goes through the memory.

```python
import numpy as np

a = np.array([2, 3, 4])
print(np.add.reduce(a), np.multiply.reduce(a))
print(np.multiply.accumulate(a))
print(np.multiply.outer(a, [1, 10]))

sold = np.array([3, 5, 0, 2, 4, 9, 7])
print(np.add.reduceat(sold, [0, 5]))      # [0:5] and [5:]
print(np.add.nin, np.add.nout, len(np.add.types))
```

```text
9 24
[ 2  6 24]
[[ 2 20]
 [ 3 30]
 [ 4 40]]
[14 16]
2 1 22
```

| Method | Action |
|---|---|
| `reduce` | fold an axis: `add.reduce` is `sum` |
| `accumulate` | intermediate results: `cumsum` |
| `reduceat` | fold the segments between boundaries |
| `outer` | each with each |
| `at` | in place by positions, counting repetitions |

Common ufunc parameters: `out`, `where`, `casting`, `dtype`, `order`, `subok`.

## Reference

| Group | Functions |
|---|---|
| arithmetic | `add`, `subtract`, `multiply`, `divide`, `floor_divide`, `remainder`, `fmod`, `power`, `negative`, `divmod` |
| rounding | `round`, `floor`, `ceil`, `trunc`, `rint` |
| powers and logarithms | `sqrt`, `square`, `cbrt`, `exp`, `expm1`, `log`, `log1p`, `log2`, `log10` |
| comparison | `maximum`, `minimum`, `fmax`, `fmin` (skip `nan`), `isclose` |
| checks | `isnan`, `isinf`, `isfinite`, `signbit` |
| bits and logic | `bitwise_and`, `logical_and`, `bitwise_count`, `left_shift` |
| aggregates | `sum`, `prod`, `mean`, `std`, `var`, `min`, `max`, `ptp`, `median`, `quantile`, `count_nonzero` |
| positions | `argmin`, `argmax`, `nanargmin`, `nanargmax` |
| accumulation | `cumsum`, `cumprod`, `diff`, `ediff1d`, `cumulative_sum` |
| ignoring `nan` | `nansum`, `nanmean`, `nanstd`, `nanmin`, `nanmax`, `nanmedian`, `nanquantile` |

## Accuracy of a sum

```python
import math
import numpy as np

a = np.full(1_000_000, 0.1)
loop = 0.0
for x in a.tolist():
    loop += x
print(loop)
print(a.sum())
print(math.fsum(a))

small = np.full(1_000_000, 0.1, dtype=np.float32)
print(small.sum(), small.sum(dtype=np.float64), np.add.accumulate(small)[-1])
```

```text
100000.00000133288
100000.00000000003
100000.0
100000.01 100000.00149011612 100958.34
```

Sequential addition accumulates the error: in the loop it is visible already in the twelfth digit. `sum` adds in pairs (pairwise summation) and loses much less. `math.fsum` is exact but slow. `float32` has only 7 digits: the `accumulate` result, without pairwise addition, went far from 100,000. The type of the accumulator is set by the `dtype` parameter.

Pairwise addition is used along the fast axis of memory; a sum along another axis is less accurate.

## Gotcha: `ddof`

```python
import statistics
import numpy as np

sample = np.array([3.0, 5.0, 4.0, 8.0])
print(sample.std().round(4), sample.std(ddof=1).round(4))
print(round(statistics.pstdev(sample.tolist()), 4), round(statistics.stdev(sample.tolist()), 4))
```

```text
1.8708 2.1602
1.8708 2.1602
```

`std` divides by n, that is, it computes the deviation of the whole population. To estimate from a sample, divide by n − 1: `ddof=1`. In pandas the default is `ddof=1`, so `series.std()` and `array.std()` differ.

## Gotcha: computation errors

```python
import numpy as np

with np.errstate(divide="raise"):
    try:
        np.array([1.0]) / np.array([0.0])
    except FloatingPointError as error:
        print(error)

with np.errstate(all="ignore"):
    print(np.array([1, 2]) // np.array([0, 1]))
print(np.geterr())
```

```text
divide by zero encountered in divide
[0 2]
{'divide': 'warn', 'over': 'warn', 'under': 'ignore', 'invalid': 'warn'}
```

- The reaction to division by zero, overflow and an invalid operation is set by `np.errstate`: `ignore`, `warn`, `raise`, `call`, `print`, `log`.
- Integer division by zero returns 0. A missed warning turns an error into a plausible number.
- In tests `np.errstate(all="raise")` is useful.

## Gotcha: empty arrays and `nan` in `argmax`

```python
import warnings
import numpy as np

empty = np.array([])
print(empty.sum(), empty.prod())
try:
    empty.max()
except ValueError as error:
    print(error)
print(empty.max(initial=0))
with warnings.catch_warnings(record=True) as caught:
    warnings.simplefilter("always")
    print(empty.mean())
    print([str(w.message) for w in caught][0])
print(np.array([3.0, np.nan, 1.0]).argmax(), np.nanargmax(np.array([3.0, np.nan, 1.0])))
```

```text
0.0 1.0
zero-size array to reduction operation maximum which has no identity
0.0
nan
Mean of empty slice
1 0
```

- `sum` and `prod` have a neutral element (0 and 1), `max` has none, hence the error unless `initial` is given.
- `mean` of an empty array is `nan` with a warning.
- `argmax` treats `nan` as the largest and returns its position.

## Interview questions

<details>
<summary>What is a ufunc?</summary>


A function that applies element-wise, supports broadcasting and type conversion and has the methods `reduce`, `accumulate`, `outer`, `at`, `reduceat`.


</details>

<details>
<summary>What does `axis=0` mean for a matrix?</summary>


The first axis, the rows, is folded; one number per column remains.


</details>

<details>
<summary>How does `np.max` differ from `np.maximum`?</summary>


The first is an aggregate of one array, the second an element-wise maximum of two.


</details>

<details>
<summary>Why does `a += 0.5` fail for an integer array while `a = a + 0.5` does not?</summary>


The first writes to `int64` memory, and the conversion `float64 → int64` is unsafe. The second creates a new fractional array.


</details>

<details>
<summary>Does `np.vectorize` speed things up?</summary>


No, it is a Python loop with convenient broadcasting.


</details>

<details>
<summary>Why is `a.sum()` more accurate than a loop?</summary>


The addition goes in pairs, and the error grows as log n rather than n.


</details>

<details>
<summary>Why do `std` of NumPy and pandas differ?</summary>


A different default `ddof`: 0 and 1.


</details>

<details>
<summary>How to compute the mean of positive values only?</summary>


`a.mean(where=a > 0)` or `a[a > 0].mean()`. The first works along axes too.


</details>

<details>
<summary>How to add up values by a group number?</summary>


`np.bincount(group, weights=values)` or `np.add.at`. For sorted groups use `np.add.reduceat`.


</details>

<details>
<summary>How does `np.fmax` differ from `np.maximum`?</summary>


`maximum` returns `nan` if the pair has one, `fmax` returns the other value.


</details>

<details>
<summary>What does `np.array([5, 7]) // 0` return?</summary>


Zeros with a warning: integers have no `inf` and `nan`.


</details>

## Code review checklist

- `axis` is explicit for multidimensional data.
- The use of `nan…` functions is justified, the number of gaps is known.
- `where` in a ufunc always goes together with `out`.
- `ddof` is chosen deliberately.
- Long `float32` sums are accumulated in `float64`.
- Warnings are not turned off for the whole program.

## Related materials

- [02 · Indexing and slicing](../02-indexing/overview.en.md)
- [Grouping in pandas](../../../pandas/modules/06-groupby/overview.en.md)
- [Data representation, IEEE 754](../../../computer-architecture/modules/01-data-representation/overview.en.md)

## Sources

- [Universal functions (ufunc)](https://numpy.org/doc/stable/reference/ufuncs.html)
- [Mathematical functions](https://numpy.org/doc/stable/reference/routines.math.html)
- [numpy.errstate](https://numpy.org/doc/stable/reference/generated/numpy.errstate.html)
- [numpy.sum: notes on precision](https://numpy.org/doc/stable/reference/generated/numpy.sum.html)
- [numpy.std](https://numpy.org/doc/stable/reference/generated/numpy.std.html)
