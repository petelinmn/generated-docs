---
title: "06 · Data types: basics"
lang: en
track: numpy
kind: module
doc: basics
slug: 06-dtypes
part: 2
tags: [numpy, dtype, overflow, floating-point, datetime64]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 06 · Data types: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [arrays](../01-arrays/overview.en.md), [operations and aggregates](../03-ufuncs-and-aggregation/overview.en.md) · **Time:** ~45 min

## What this module is about

The stock was saved in a compact type, two warehouses were added up, and the quantity became negative. There was no error. In Python integers grow as much as needed, in NumPy every type has a boundary. After the module the reader can:

- choose a type for the data;
- recognize the consequences of overflow and rounding;
- convert one type to another safely.

## The model: an odometer

A mechanical counter of three digits shows 000 after 999: there is no room for the thousand. An integer type in NumPy works the same way, only its "digits" are bits. A fractional type has a similar limit on the number of significant digits: it keeps a large number but loses the small digits.

```mermaid
flowchart LR
  A["int8: 127"] -->|"+ 1"| B["−128"]
  C["float32: 16,777,216"] -->|"+ 1"| D["16,777,216"]
```

## What types there are

```python
import numpy as np

for t in (np.int8, np.int16, np.int32, np.int64, np.uint8):
    info = np.iinfo(t)
    print(f"{t.__name__:6} {info.min} .. {info.max}")
for t in (np.float16, np.float32, np.float64):
    info = np.finfo(t)
    print(f"{t.__name__:8} digits: {info.precision:2}  max: {info.max:.3g}")
```

```text
int8   -128 .. 127
int16  -32768 .. 32767
int32  -2147483648 .. 2147483647
int64  -9223372036854775808 .. 9223372036854775807
uint8  0 .. 255
float16  digits:  3  max: 6.55e+04
float32  digits:  6  max: 3.4e+38
float64  digits: 15  max: 1.8e+308
```

| Type | What it holds | When to take it |
|---|---|---|
| `int64` | integers, the usual choice | quantities, order numbers |
| `uint8` | 0…255 | pixels, bytes |
| `float64` | fractions, the usual choice | computations |
| `float32` | fractions, half the memory | large models, graphics |
| `bool` | `True` and `False` | masks |
| `datetime64` | a date and time | see the [advanced part](advanced.en.md) |

The leading `u` (unsigned) means "without a sign": there are no negative numbers, but the upper boundary is twice as far.

## Overflow

```python
import numpy as np

pixels = np.array([200, 250], dtype=np.uint8)
print(pixels + 10)
print(pixels - np.array([210, 0], dtype=np.uint8))
try:
    pixels + 300
except OverflowError as error:
    print(error)
print(pixels.sum(), pixels.sum().dtype)
print(pixels.mean())
```

```text
[210   4]
[246 250]
Python integer 300 out of bounds for uint8
450 uint64
225.0
```

- 250 + 10 = 260, and in `uint8` this is 260 − 256 = 4. The **overflow** went without a warning.
- 200 − 210 gave 246: an unsigned type has no −10.
- The number 300 itself does not fit into `uint8`, and NumPy notices this at once.
- `sum` and `mean` are safer: the sum of small integers accumulates in a wide type.

The protection is simple: compute in `int64` and use small types for storage only.

## Changing the type

```python
import numpy as np

price = np.array([249.99, 90.5, -3.7])
print(price.astype(np.int64))
print(np.round(price).astype(np.int64))
print(np.array(["12", "7"]).astype(np.int64), np.array([0, 3]).astype(bool))
print(np.array([300, -1]).astype(np.uint8))
```

```text
[249  90  -3]
[250  90  -4]
[12  7] [False  True]
[ 44 255]
```

- `astype` always returns a new array.
- On the way to integers the fraction is **dropped**: `249.99` became 249. If rounding is needed, call `np.round` first.
- Strings with numbers turn into numbers; zero is `False`, the rest is `True`.
- In `uint8` 300 turned into 44 and −1 into 255: `astype` does not check the boundaries.

## Fractional numbers are inexact

```python
import numpy as np

a = np.array([0.1, 0.2, 0.3])
print(a.sum() == 0.6, a[0] + a[1] == a[2])
print(np.isclose(a[0] + a[1], a[2]))
print(np.float32(0.1) == np.float64(0.1), f"{float(np.float32(0.1)):.10f}")
print(np.float32(16_777_216) + np.float32(1))
```

```text
False False
True
False 0.1000000015
1.6777216e+07
```

A computer stores fractions in the binary system, and `0.1` is infinite there, like 1/3 in decimal. Therefore:

- fractions are not compared with `==`, there is `np.isclose` for that;
- `float32` differs from `float64` already in the ninth digit;
- in `float32` one is no longer visible after 16,777,216: it has no next integer.

The details are in the module [on data representation](../../../computer-architecture/modules/01-data-representation/overview.en.md).

## When to use it

**The usual choice:** `int64` and `float64`. They are safe for almost all computations.

**A smaller type is suitable** when the array takes gigabytes or the format is set from outside: pixels, sound, the input of a neural network.

**Not suitable, take something else:**

- money in `float64` → integer cents: the sum stays exact;
- numbers larger than 9·10¹⁸ → a Python `int` or `dtype=object`, but without the speed;
- exact decimal fractions → `decimal.Decimal` outside NumPy.

| | Python `int` | `int64` | `float64` | `Decimal` |
|---|---|---|---|---|
| Limit | memory | ±9.2·10¹⁸ | ±1.8·10³⁰⁸, 15 digits | is set |
| When exceeded | grows | wraps around | `inf` | an error |
| Speed in an array | — | high | high | low |

## Try it yourself

<details>
<summary>A counter in `uint8` was increased 260 times. What does it hold?</summary>


```python
import numpy as np

counts = np.zeros(3, dtype=np.uint8)
for _ in range(260):
    counts += 1
print(counts)
```

```text
[4 4 4]
```

260 − 256 = 4. A visit counter of this type would "reset" every 256 visitors.


</details>

<details>
<summary>What does `np.array([2.5, 3.5]).astype(int)` return? And `np.round` of the same numbers?</summary>


`[2 3]`: the fraction is dropped. `np.round` returns `[2. 4.]`: a half is rounded to the even number.


</details>

<details>
<summary>Why is `np.array([1, 2, 3]) / 2` not an integer array?</summary>


`/` always gives `float64`. Integer division is `//`.


</details>

## Beginner mistakes

- ❌ Saving memory with `int8` and computing in it → ✅ `astype(np.int64)` before the computation.
- ❌ `astype(int)` as rounding → ✅ `np.round(a).astype(int)`.
- ❌ `a == 0.3` → ✅ `np.isclose(a, 0.3)`.
- ❌ Subtracting unsigned numbers → ✅ convert to a signed type first.

## Summary

- The type sets the range and the precision.
- Integers overflow silently, fractions lose the lower digits.
- `astype` drops the fraction and does not check the boundaries.
- Without special reasons take `int64` and `float64`.

**Next:** the types are chosen, and it is time to describe data statistically and to create random data: [module 07](../07-random-and-statistics/overview.en.md).

## Related materials

- [03 · Operations and aggregates](../03-ufuncs-and-aggregation/overview.en.md)
- [Data representation](../../../computer-architecture/modules/01-data-representation/overview.en.md)
- [Time series in pandas](../../../pandas/modules/08-time-series/overview.en.md)
- [Dates and time in Python](../../../python/modules/11b-dates-and-time/overview.en.md)

## Sources

- [Data types](https://numpy.org/doc/stable/user/basics.types.html)
- [numpy.ndarray.astype](https://numpy.org/doc/stable/reference/generated/numpy.ndarray.astype.html)
- [numpy.isclose](https://numpy.org/doc/stable/reference/generated/numpy.isclose.html)
