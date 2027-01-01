---
title: "12 · Working with other tools: expert"
lang: en
track: numpy
kind: module
doc: expert
slug: 12-interop
part: 3
tags: [numpy, interoperability, pandas, apache-arrow, array-api]
versions: "NumPy 2.6; pandas 3.1; PyArrow 27; SciPy 1.18; Python 3.13"
status: draft
updated: 2027-01-01
---

# 12 · Working with other tools: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## Protocols

| Protocol | Who implements it | Purpose |
|---|---|---|
| the buffer (PEP 3118) | `bytes`, `memoryview`, `array` | shared memory on the processor |
| `__array_interface__` | C extensions | the address, the shape, the strides as a dictionary |
| `__array__(dtype, copy)` | pandas, user classes | conversion, a copy is possible |
| `__array_ufunc__` | pandas, units of measurement, Dask | your own behavior of ufuncs |
| `__array_function__` | Dask, CuPy | your own behavior of other `np` functions |
| DLPack (`__dlpack__`) | PyTorch, JAX, CuPy, Arrow | exchange of memory, including on a GPU |
| `__array_namespace__` | libraries of the Array API standard | a common set of functions |

## Array API: one code for different libraries

```python
import numpy as np

def standardize(x):
    xp = x.__array_namespace__()                   # the library that owns x
    return (x - xp.mean(x)) / xp.std(x)

print(np.array([1.0]).__array_namespace__().__name__)
print(standardize(np.array([1.0, 2.0, 3.0])).round(3))
```

```text
numpy
[-1.225  0.     1.225]
```

The function does not mention `np`, so the same code works with a CuPy array on a GPU. The standard describes the common part of the functions and their strict behavior. NumPy 2 supports it; for libraries with deviations there is the `array-api-compat` package. SciPy and scikit-learn are gradually accepting such arrays.

## DLPack

```python
import numpy as np
import pyarrow as pa

column = pa.array([1.0, 2.0, 3.0])
view = np.from_dlpack(column)
print(view, view.flags.writeable)
print(np.shares_memory(view, column.to_numpy()))
```

```text
[1. 2. 3.] False
True
```

Only the description of the memory is passed. A PyTorch tensor on the processor and a NumPy array can also share data: `torch.from_numpy(a)` and `tensor.numpy()`; a change of one is visible in the other.

## Your own data type: `__array_ufunc__`

```python
import numpy as np

class Money:
    """An array with a currency: only the same currency can be added."""

    def __init__(self, amount, currency):
        self.amount, self.currency = np.asarray(amount, dtype=float), currency

    def __array_ufunc__(self, ufunc, method, *inputs, **kwargs):
        if method != "__call__" or ufunc not in (np.add, np.subtract):
            return NotImplemented
        if not all(isinstance(x, Money) and x.currency == self.currency for x in inputs):
            raise TypeError("different currencies")
        return Money(ufunc(*(x.amount for x in inputs), **kwargs), self.currency)

    def __repr__(self):
        return f"{self.amount} {self.currency}"

usd = Money([5, 7], "USD")
print(np.add(usd, usd))
for action in (lambda: np.add(usd, Money([1, 1], "EUR")), lambda: np.multiply(usd, usd)):
    try:
        action()
    except TypeError as error:
        print(str(error)[:60])
```

```text
[10. 14.] USD
different currencies
operand type(s) all returned NotImplemented from __array_ufu
```

NumPy passes the call to the object, and it decides what to do. `NotImplemented` from all participants turns into a `TypeError`. This is simpler and more reliable than inheriting from `ndarray`, where attributes are lost without `__array_finalize__`.

## Calling C

```python
import ctypes

import numpy as np

source = np.arange(10, dtype=np.float64)[::2]      # not contiguous
ready = np.ascontiguousarray(source)
target = np.empty(5)
ctypes.memmove(target.ctypes.data, ready.ctypes.data, ready.nbytes)
print(target)

wrong = np.empty(5)
ctypes.memmove(wrong.ctypes.data, source.ctypes.data, source.nbytes)
print(wrong, "strides were ignored")
```

```text
[0. 2. 4. 6. 8.]
[0. 1. 2. 3. 4.] strides were ignored
```

A C function sees only the address: the strides, the type and the length have to be ensured and passed by you. `np.ctypeslib.ndpointer` checks the type and contiguity in `argtypes`. For serious extensions take Cython, pybind11, nanobind or PyO3 (the `numpy` crate for Rust).

## Moving to NumPy 2

```python
import numpy as np

print(np.float32(3) + 3.0, (np.float32(3) + 3.0).dtype)    # NumPy 1: float64
try:
    np.uint8(1) + 300
except OverflowError as error:
    print(error)
print(repr(np.float64(1.5)))                               # NumPy 1: 1.5
try:
    np.array(range(3), copy=False)
except ValueError as error:
    print(str(error).split(".")[0])
print(hasattr(np, "float_"), hasattr(np, "in1d"), np.trapezoid([1, 2, 3]))
```

```text
6.0 float32
Python integer 300 out of bounds for uint8
np.float64(1.5)
Unable to avoid copy while creating an array as requested
False False 4.0
```

| What changed | Consequence |
|---|---|
| promotion of scalars (NEP 50) | the type is determined by the array, not by the value; `uint8 + 300` is an error |
| the default `int` on Windows | `int64` instead of `int32` |
| `copy=False` in `np.array` | an error if a copy is unavoidable; the former behavior is `asarray` |
| `np.float_`, `np.in1d`, `np.trapz` and others were removed | `float64`, `isin`, `trapezoid` |
| the look of scalars when printed | `np.float64(1.5)`; breaks tests that compare text |
| the binary interface | packages built for NumPy 1 have to be updated |

The linter rule `NPY201` in Ruff finds and fixes most of the old names.

## Gotchas

```python
import numpy as np
import pandas as pd

a = pd.Series([1, 2, 3], index=[0, 1, 2])
b = pd.Series([10, 20, 30], index=[2, 1, 0])
print(np.add(a, b).tolist(), (a.to_numpy() + b.to_numpy()).tolist())

values = [1.0, 2.0, 4.0]
print(np.std(values).round(3), pd.Series(values).std().round(3))
print(np.mean([1.0, np.nan]), pd.Series([1.0, np.nan]).mean())

source = np.array([1, 2, 3])
series = pd.Series(source)
source[0] = 99
print(series.tolist())
```

```text
[31, 22, 13] [11, 22, 33]
1.247 1.528
nan 1.0
[1, 2, 3]
```

- pandas adds by labels, arrays add by positions.
- `std`: `ddof=0` in NumPy, `ddof=1` in pandas.
- pandas skips `nan`, NumPy does not.
- In pandas 3 a column created from an array is a copy: editing the array does not change it.

## Interview questions

<details>
<summary>How does `np.array(x)` differ from `np.asarray(x)`?</summary>


`array` copies by default, `asarray` returns the same array if the type suits.


</details>

<details>
<summary>`df.values` or `df.to_numpy()`?</summary>


`to_numpy()`: it lets you set the type, the copying and the replacement of gaps.


</details>

<details>
<summary>Why did `to_numpy()` return `object`?</summary>


The table has columns without a common numeric type: text, dates together with numbers.


</details>

<details>
<summary>When is the passage Arrow → NumPy without a copy?</summary>


A numeric column in one chunk without gaps. For `bool` a copy is always needed: in Arrow these are bits.


</details>

<details>
<summary>Why is the mean different in NumPy and pandas?</summary>


There is `nan` in the data: pandas skips it. For the deviation `ddof` differs.


</details>

<details>
<summary>What is zero-copy and why is it dangerous?</summary>


Two libraries look at one memory. The dangers are hidden changes and the lifetime: the memory must live while it is used.


</details>

<details>
<summary>How to make a function work on a GPU too?</summary>


Write by the Array API standard through `__array_namespace__` or `array-api-compat`, do not call `np.*` directly.


</details>

<details>
<summary>What are `__array_priority__` or `__array_ufunc__ = None` for?</summary>


So that in the expression `array * object` control goes to the object and not to the element-wise conversion of NumPy.


</details>

<details>
<summary>What breaks when moving to NumPy 2?</summary>


Removed names, promotion of scalars, `copy=False`, tests on text, extensions built for the old version.


</details>

<details>
<summary>Why is the result wrong when a slice is passed to C?</summary>


A slice has a stride, and the function expects numbers in a row. `np.ascontiguousarray` is needed.


</details>

## Code review checklist

- The passage between libraries is at the borders, not inside a loop.
- The order of rows is guaranteed where the labels are dropped.
- The type of the `to_numpy` result is set or checked.
- The differences of `ddof` and `nan` are taken into account.
- NumPy scalars do not go outside.
- Memory passed to C is alive and contiguous.
- The supported NumPy versions are given in the dependencies.

## Related materials

- [10 · How an array is built](../10-memory-model/overview.en.md)
- [Series and DataFrame](../../../pandas/modules/02-series-and-dataframe/overview.en.md)
- [Polars](../../../pandas/modules/11-polars/overview.en.md)
- [Data preparation](../../../machine-learning/modules/03-data-preparation/overview.en.md)

## Sources

- [Interoperability with NumPy](https://numpy.org/doc/stable/user/basics.interoperability.html)
- [Python array API standard](https://data-apis.org/array-api/latest/)
- [NumPy 2.0 migration guide](https://numpy.org/doc/stable/numpy_2_0_migration_guide.html)
- [torch.from_numpy](https://docs.pytorch.org/docs/stable/generated/torch.from_numpy.html)
- [numpy.ctypeslib](https://numpy.org/doc/stable/reference/routines.ctypeslib.html)
