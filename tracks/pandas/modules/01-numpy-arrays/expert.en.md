---
title: "01 · NumPy arrays: expert"
lang: en
track: pandas
kind: module
doc: expert
slug: 01-numpy-arrays
part: 1
tags: [numpy, arrays, vectorization, broadcasting, dtype]
versions: "NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 01 · NumPy arrays: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## How an array is built

An array is a byte buffer plus a description: `dtype`, `shape` and **strides** — how many bytes to move to reach the next element along each axis. Transposing, slicing and `reshape` often change only the description.

```python
import numpy as np

a = np.arange(12, dtype=np.int32).reshape(3, 4)
print(a.strides, a.T.strides)
print(a.T.base is not None, a.flags["C_CONTIGUOUS"], a.T.flags["C_CONTIGUOUS"])
r = a.ravel()
f = a.flatten()
r[0] = 99
print(a[0, 0], f[0])
```

```text
(16, 4) (4, 16)
True True False
99 0
```

- `int32` takes 4 bytes: the step between rows is 16, between columns 4.
- `ravel` returns a view where possible, `flatten` always a copy.
- Walking a contiguous (C-order) array by rows uses the processor cache better.

## Gotcha: fixed-width types

```python
import numpy as np

small = np.array([100, 120], dtype=np.int8)
print(small + small)          # wraps around silently
print(small.astype(np.int16) * 2)
print((np.array([1, 2]) / 2).dtype, (np.array([1, 2]) // 2).dtype)
ints = np.array([1, 2, 3])
ints[0] = 7.9                 # truncated to the array dtype
print(ints)
print((np.float32(1.5) + 2.5).dtype)
print((np.array([100], dtype=np.int8) + 100), (np.array([1], dtype=np.int8) + 1).dtype)
```

```text
[-56 -16]
[200 240]
float64 int64
[7 2 3]
float32
[-56] int8
```

NumPy integers overflow silently, unlike Python `int`. Assigning a fraction to an integer array drops the fraction. Since NumPy 2 a Python number takes the array's type instead of widening it.

## Gotcha: floats and NaN

```python
import numpy as np

x = np.array([0.1, 0.2, 0.3])
print(x.sum() == 0.6, np.isclose(x.sum(), 0.6))
data = np.array([1.0, np.nan, 3.0])
print(data.mean(), np.nanmean(data))
print(np.nan == np.nan, np.isnan(data))
```

```text
False True
nan 2.0
False [False  True False]
```

`NaN` is not equal even to itself; ordinary aggregates get "infected" by it, and there are `nan` versions.

## Reference

| Group | Functions |
|---|---|
| creation | `array`, `zeros`, `ones`, `full`, `arange`, `linspace`, `eye` |
| shape | `reshape`, `ravel`, `transpose`, `concatenate`, `stack`, `split` |
| aggregates | `sum`, `mean`, `std`, `min`, `max`, `argmax`, `cumsum`, `median`, `percentile` |
| logic | `where`, `select`, `any`, `all`, `isin`, `isclose` |
| linear algebra | `@`, `dot`, `linalg.solve`, `linalg.inv`, `linalg.norm` |
| input and output | `save`, `load`, `loadtxt`, `savetxt` |

## Interview questions

<details>
<summary>Why is NumPy faster than lists?</summary>


Values of one type lie next to each other, the loop runs in compiled code without type checks per element, SIMD instructions are possible.


</details>

<details>
<summary>What is broadcasting?</summary>


A rule for combining arrays of different shapes without copying data.


</details>

<details>
<summary>View or copy for `a[1:3]` and `a[[1, 2]]`?</summary>


The first is a view, the second a copy.


</details>

<details>
<summary>What are strides?</summary>


Byte steps along each axis used to compute an element's address.


</details>

<details>
<summary>What happens on `int8` overflow?</summary>


The value wraps around without an error.


</details>

<details>
<summary>How to compare float arrays?</summary>


`np.isclose` or `np.allclose`.


</details>

<details>
<summary>What does `axis=0` mean?</summary>


Collapse the first dimension: for a matrix, a result per column.


</details>

<details>
<summary>`ravel` and `flatten`?</summary>


The first tries to return a view, the second copies.


</details>

<details>
<summary>What is `dtype=object`?</summary>


An array of references to Python objects: no speed advantage.


</details>

<details>
<summary>How to get reproducible random numbers?</summary>


`np.random.default_rng(seed)`.


</details>

## Code review checklist

- No Python loops where a vector operation exists.
- The type is set where overflow or loss of a fraction is possible.
- Changing slices is intentional.
- Floats are not compared with `==`.
- Randomness uses a generator and a `seed`.

## Related materials

- [Data analysis in Python](../../../python/modules/21-data-analysis/overview.en.md)
- [Python performance](../../../python/modules/18-performance/overview.en.md)
- [Machine learning](../../../machine-learning/overview.en.md)

## Sources

- [The N-dimensional array](https://numpy.org/doc/stable/reference/arrays.ndarray.html)
- [NumPy 2 type promotion](https://numpy.org/doc/stable/reference/arrays.promotion.html)
- [Internal organization of NumPy arrays](https://numpy.org/doc/stable/dev/internals.html)
