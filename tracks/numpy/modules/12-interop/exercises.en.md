---
title: "Exercises: 12 · Working with other tools"
lang: en
track: numpy
kind: module
doc: exercises
slug: 12-interop
part: 3
tags: [numpy, interoperability, pandas, apache-arrow, array-api]
versions: "NumPy 2.6; pandas 3.1; PyArrow 27; SciPy 1.18; Python 3.13"
status: draft
updated: 2027-01-01
---

# Exercises: 12 · Working with other tools

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. JSON with NumPy numbers

**Task:** write an encoder so that `json.dumps` accepts NumPy arrays and scalars.

<details>
<summary>Hint</summary>


Inherit `json.JSONEncoder`; the common ancestor of scalars is `np.generic`.


</details>

<details>
<summary>Solution</summary>


```python
import json

import numpy as np

class NumpyEncoder(json.JSONEncoder):
    def default(self, value):
        if isinstance(value, np.ndarray):
            return value.tolist()
        if isinstance(value, np.generic):
            return value.item()
        return super().default(value)

report = {"total": np.int64(5), "mean": np.float64(2.5), "days": np.array([1, 2])}
print(json.dumps(report, cls=NumpyEncoder))
```

```text
{"total": 5, "mean": 2.5, "days": [1, 2]}
```


</details>

## 2. Normalization in a table

**Task:** bring the numeric columns of a table to mean 0 and deviation 1 without touching the text one.

<details>
<summary>Hint</summary>


`select_dtypes("number")`, a calculation in NumPy, an assignment by the list of columns.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np
import pandas as pd

sales = pd.DataFrame({"city": ["A", "B", "C"], "tea": [1.0, 2.0, 3.0], "cup": [10.0, 20.0, 60.0]})
numeric = sales.select_dtypes("number")
values = numeric.to_numpy()
sales[numeric.columns] = (values - values.mean(axis=0)) / values.std(axis=0)
print(sales.round(2))
```

```text
  city   tea   cup
0    A -1.22 -0.93
1    B  0.00 -0.46
2    C  1.22  1.39
```


</details>

## 3. Is the memory shared?

**Task:** check whether an Arrow column shares memory with the original array: for an ordinary one, for a slice with a step and for `bool`.

<details>
<summary>Hint</summary>


Arrow keeps numbers only in a row, and logical values as bits.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np
import pyarrow as pa

def shares(array):
    """Is the memory of an Arrow column shared with the NumPy source?"""
    column = pa.array(array)
    return np.shares_memory(array, column.to_numpy(zero_copy_only=False))

print(shares(np.arange(5)), shares(np.arange(10)[::2]), shares(np.array([True, False])))
```

```text
True False False
```

It is shared only for a contiguous numeric array.


</details>

## 4. Your own container

**Task:** write a class with the `__array__` method and check when NumPy calls it.

<details>
<summary>Hint</summary>


In NumPy 2 the method accepts `dtype` and `copy`.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

class Loud:
    def __init__(self, data):
        self.data = data

    def __array__(self, dtype=None, copy=None):
        print("converted")
        return np.array(self.data, dtype=dtype, copy=copy)

box = Loud([1, 2, 3])
print(np.asarray(box) + 1)
print(np.mean(box))
```

```text
converted
[2 3 4]
converted
2.0
```

The conversion happens at every use, so a heavy conversion is done once.


</details>
