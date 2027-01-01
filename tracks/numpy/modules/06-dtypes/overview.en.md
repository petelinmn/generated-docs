---
title: "06 · Data types"
lang: en
track: numpy
kind: module
doc: overview
slug: 06-dtypes
part: 2
levels: [1, 2, 3, 4]
tags: [numpy, dtype, overflow, floating-point, datetime64]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 06 · Data types

🌐 [Русский](overview.ru.md) · **English**

> Every type has a size and hence a limit: integers overflow without an error, fractions keep a limited number of digits.

## In brief

The module is about which numbers, dates and strings fit into an array, what happens when they do not, and how to choose and change the type.

## Key ideas

- The number in the name of a type is its size in bits: `int8` holds from −128 to 127.
- Integer overflow raises no error: the value "wraps around".
- `float64` keeps about 15 digits, `float32` about 6–7; `0.1 + 0.2` is not equal to `0.3`.
- `astype` creates a new array; the fraction is dropped on the way to integers.
- Since NumPy 2 a Python number takes the type of the array.

## Minimal example

```python
import numpy as np

stock = np.array([100, 120, 90], dtype=np.int8)
print(stock + stock)                       # does not fit: wraps around
print(stock.astype(np.int16) + stock)      # fits
```

```text
[-56 -16 -76]
[200 240 180]
```

## When to use it and when not

| Data | Type |
|---|---|
| quantities, identifiers | `int64` |
| measurements, computations | `float64` |
| models and images where the volume matters | `float32`, `uint8` |
| money | integer cents in `int64` |
| dates | `datetime64[D]` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | integer, fractional and boolean types, range, precision, `astype` |
| [2. Advanced](advanced.en.md) | NumPy 2 promotion rules, dates, strings, comparing fractions |
| [3. Expert](expert.en.md) | structured types, `StringDType`, byte order, `float16`, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn numpy 06-dtypes level 5` |
| 6. Tests | not created yet — `/learn numpy 06-dtypes level 6` |

## Related materials

- [03 · Operations and aggregates](../03-ufuncs-and-aggregation/overview.en.md)
- [Data representation](../../../computer-architecture/modules/01-data-representation/overview.en.md)
- [Time series in pandas](../../../pandas/modules/08-time-series/overview.en.md)
- [Dates and time in Python](../../../python/modules/11b-dates-and-time/overview.en.md)
