---
title: "06 · Data types: advanced"
lang: en
track: numpy
kind: module
doc: advanced
slug: 06-dtypes
part: 2
tags: [numpy, dtype, overflow, floating-point, datetime64]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 06 · Data types: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## The type of the result

If the types differ, NumPy chooses a common one. The rules of NumPy 2 (NEP 50) depend only on the types, not on the values:

```python
import numpy as np

def show(a, b):
    print(f"{str(getattr(a, 'dtype', type(a).__name__)):8} + {str(getattr(b, 'dtype', type(b).__name__)):8} -> {(a + b).dtype}")

i8, i32, u64 = (np.ones(2, dtype=t) for t in (np.int8, np.int32, np.uint64))
f32, f64 = (np.ones(2, dtype=t) for t in (np.float32, np.float64))
show(i8, i32)
show(i32, f32)
show(f32, f64)
show(u64, i32)
show(f32, 1.5)                  # a Python number adapts to the array
show(f32, np.float64(1.5))      # a NumPy scalar does not
show(i8, 1)
print(np.result_type(np.int32, np.float32), np.can_cast(np.float64, np.float32, "same_kind"), np.can_cast(np.float64, np.int64, "same_kind"))
```

```text
int8     + int32    -> int32
int32    + float32  -> float64
float32  + float64  -> float64
uint64   + int32    -> float64
float32  + float    -> float32
float32  + float64  -> float64
int8     + int      -> int8
float64 True False
```

- Of two integers the wider one is taken. An integer with a fraction gives a fraction sufficient for the integer: `int32 + float32 → float64`.
- `uint64` with a signed integer gives `float64`: there is no common integer type, and large identifiers lose precision.
- A **Python number** (`1.5`) adapts to the array: `float32` stays `float32`.
- A **NumPy scalar** (`np.float64(1.5)`) has its own type and widens the result. One such number silently turns a `float32` computation into `float64`.

Conversion on writing in place is controlled by `casting`: the default `same_kind` allows `float64 → float32` but not `float64 → int64`.

## Dates and intervals

```python
import numpy as np

day = np.datetime64("2026-02-27")
print(day + np.arange(4))
print(np.datetime64("2026-03-10") - day)

orders = np.array(["2026-01-15T10:30", "2026-01-31T18:00", "2026-02-01T09:15"], dtype="datetime64[m]")
print(np.diff(orders), np.diff(orders) / np.timedelta64(1, "h"))
months = orders.astype("datetime64[M]")
print(np.unique(months, return_counts=True))
print(np.isnat(np.array(["2026-01-01", "NaT"], dtype="datetime64[D]")))
print(np.busday_count("2026-01-05", "2026-01-12"), np.is_busday(day))
```

```text
['2026-02-27' '2026-02-28' '2026-03-01' '2026-03-02']
11 days
[23490   915] [391.5   15.25]
(array(['2026-01', '2026-02'], dtype='datetime64[M]'), array([2, 1]))
[False  True]
5 True
```

- `datetime64` has a unit: `D`, `h`, `m`, `s`, `M`… The difference of dates is `timedelta64`.
- Division by `np.timedelta64(1, "h")` turns an interval into a number of hours.
- Conversion to `datetime64[M]` drops the day: a ready key for grouping by month.
- `NaT` is "not a time", the counterpart of `nan`; the check is `np.isnat`.
- `busday_count` and `is_busday` take weekends into account, holidays are passed in the `holidays` parameter.

`datetime64` has no time zones. For them take [pandas](../../../pandas/modules/08-time-series/overview.en.md) or `datetime`.

## Strings

```python
import numpy as np

names = np.array(["tea", "cup"])
names[0] = "teapot"
print(names, names.dtype)

names = np.array(["tea", "cup"], dtype=np.dtypes.StringDType())
names[0] = "teapot"
print(names, names.dtype)
print(np.strings.upper(names), np.strings.str_len(names), np.strings.startswith(names, "te"))
```

```text
['tea' 'cup'] <U3
['teapot' 'cup'] StringDType()
['TEAPOT' 'CUP'] [6 3] [ True False]
```

The type `<U3` allocates exactly three characters, and a long word is **cut silently**. `StringDType` (NumPy 2.0+) stores strings of any length. Functions over strings are collected in `np.strings`.

## Comparing fractions

```python
import numpy as np

plan = np.array([100.0, 0.0, 1e9])
fact = np.array([100.0 + 1e-7, 1e-9, 1e9 + 1])
print(plan == fact)
print(np.isclose(plan, fact), np.allclose(plan, fact))
print(np.isclose(1e-9, 2e-9), np.isclose(1e-9, 2e-9, atol=0))
np.testing.assert_allclose(plan, fact, rtol=1e-6, atol=1e-6)
```

```text
[False False False]
[ True  True  True] True
True False
```

`isclose` checks `|a − b| <= atol + rtol * |b|`. There are two gotchas: the tolerance `atol=1e-8` is large for tiny numbers, so `1e-9` and `2e-9` are "close"; a comparison with zero rests on `atol` only. In tests `np.testing.assert_allclose` is handy: it prints the differences, and its `atol` is zero by default.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `float32` + a scalar from `mean()` | the type and the memory grew | `dtype=np.float32` in the aggregate or a Python number |
| a string longer than the type | cut without an error | `StringDType` or a spare width |
| `isclose` for numbers about 1e-9 | everything is "equal" | set `atol` |
| `uint64` identifiers together with `int64` | `float64` and lost digits | one integer type |

## Related materials

- [03 · Operations and aggregates](../03-ufuncs-and-aggregation/overview.en.md)
- [Data representation](../../../computer-architecture/modules/01-data-representation/overview.en.md)
- [Time series in pandas](../../../pandas/modules/08-time-series/overview.en.md)
- [Dates and time in Python](../../../python/modules/11b-dates-and-time/overview.en.md)

## Sources

- [Data type promotion in NumPy](https://numpy.org/doc/stable/reference/arrays.promotion.html)
- [Datetimes and timedeltas](https://numpy.org/doc/stable/reference/arrays.datetime.html)
- [Working with arrays of strings](https://numpy.org/doc/stable/user/basics.strings.html)
- [numpy.testing.assert_allclose](https://numpy.org/doc/stable/reference/generated/numpy.testing.assert_allclose.html)
