---
title: "12 · Working with other tools: advanced"
lang: en
track: numpy
kind: module
doc: advanced
slug: 12-interop
part: 3
tags: [numpy, interoperability, pandas, apache-arrow, array-api]
versions: "NumPy 2.6; pandas 3.1; PyArrow 27; SciPy 1.18; Python 3.13"
status: draft
updated: 2027-01-01
---

# 12 · Working with other tools: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Apache Arrow

Arrow is a common in-memory format of columns for different languages. The numbers lie in a row, as in NumPy, and gaps are marked in a separate bitmap.

```python
import numpy as np
import pyarrow as pa

column = pa.array([3, 5, 2])
view = column.to_numpy()                           # zero_copy_only=True by default
print(view, view.flags.writeable)

gaps = pa.array([3, None, 2])
try:
    gaps.to_numpy()
except pa.ArrowInvalid as error:
    print(str(error).split(",")[0][:70])
print(gaps.to_numpy(zero_copy_only=False))

numbers = np.array([1.5, 2.5])
print(pa.array(numbers).type, pa.array(np.array([1.0, np.nan]), from_pandas=True).null_count)
```

```text
[3 5 2] False
Needed to copy 1 chunks with 1 nulls
[ 3. nan  2.]
double 1
```

- Without gaps a column is given without a copy and read-only: Arrow data is immutable.
- With gaps there is no zero copy: integers become `float64` with `nan`.
- On the way back `from_pandas=True` treats `nan` as a gap, otherwise it is an ordinary number.

## SciPy and sparse matrices

```python
import numpy as np
from scipy import optimize, sparse

orders = np.zeros((1000, 1000))
orders[[1, 5, 7], [2, 2, 9]] = 1
packed = sparse.csr_array(orders)
size = packed.data.nbytes + packed.indices.nbytes + packed.indptr.nbytes
print(orders.nbytes, size, packed.nnz)
print(np.array_equal(packed @ np.ones(1000), orders @ np.ones(1000)))

profit = optimize.minimize_scalar(lambda price: -(price - 100) * (500 - price))
print(round(profit.x))                             # the price with the largest profit
```

```text
8000000 4040 3
True
300
```

SciPy accepts NumPy arrays in all functions. A table that is almost all zeros takes thousands of bytes in the CSR format instead of 8 MB. Not all NumPy functions work with sparse matrices: use the methods of the object itself and `@`.

Optimization, integration, statistical tests, signal processing and [special decompositions](../08-linear-algebra/overview.en.md) are there too.

## The buffer protocol

```python
import array

import numpy as np

numbers = array.array("d", [1.0, 2.0, 3.0])        # a standard library array
shared = np.asarray(numbers)
shared[0] = 10
print(numbers[0], np.shares_memory(shared, np.asarray(numbers)))

image = memoryview(bytes(range(12))).cast("B", (2, 2, 3))
print(np.asarray(image).shape, np.asarray(image)[1, 1])
```

```text
10.0 True
(2, 2, 3) [ 9 10 11]
```

Objects with the buffer protocol (`bytes`, `bytearray`, `array.array`, `memoryview`, image frames) turn into an array without a copy. The changes are visible to both owners.

## A function that accepts everything

```python
import numpy as np
import pandas as pd

def revenue(count, price):
    """Accept lists, arrays and Series; return a float."""
    count = np.asarray(count)
    price = np.asarray(price, dtype=np.float64)
    if count.shape != price.shape:
        raise ValueError(f"shapes differ: {count.shape} and {price.shape}")
    return float(count @ price)

print(revenue([3, 5], (250, 90)))
print(revenue(pd.Series([3, 5]), np.array([250, 90])))
```

```text
1200.0
1200.0
```

- `np.asarray` does not copy a ready array, and converts lists and columns.
- The shapes are checked explicitly: otherwise broadcasting silently gives the wrong thing.
- An ordinary `float` is returned, which any code accepts.

For type hints there is `numpy.typing`: `ArrayLike` is everything suitable as input, `NDArray[np.float64]` is an array on output.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| a chain pandas → NumPy → pandas in a loop | copies at every step | one passage at the start and at the end |
| `np.array(x)` instead of `asarray` | an extra copy | `np.asarray` |
| a dense table almost of zeros | memory runs out | `scipy.sparse` |
| Arrow with gaps in integers | a fractional type, loss of large numbers | handle the gaps separately |

## Related materials

- [10 · How an array is built](../10-memory-model/overview.en.md)
- [Series and DataFrame](../../../pandas/modules/02-series-and-dataframe/overview.en.md)
- [Polars](../../../pandas/modules/11-polars/overview.en.md)
- [Data preparation](../../../machine-learning/modules/03-data-preparation/overview.en.md)

## Sources

- [PyArrow: NumPy integration](https://arrow.apache.org/docs/python/numpy.html)
- [scipy.sparse](https://docs.scipy.org/doc/scipy/reference/sparse.html)
- [numpy.typing](https://numpy.org/doc/stable/reference/typing.html)
