---
title: "12 · Working with other tools: basics"
lang: en
track: numpy
kind: module
doc: basics
slug: 12-interop
part: 3
tags: [numpy, interoperability, pandas, apache-arrow, array-api]
versions: "NumPy 2.6; pandas 3.1; PyArrow 27; SciPy 1.18; Python 3.13"
status: draft
updated: 2027-01-01
---

# 12 · Working with other tools: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [types](../06-dtypes/overview.en.md), [how an array is built](../10-memory-model/overview.en.md), the basics of [pandas](../../../pandas/modules/02-series-and-dataframe/overview.en.md) · **Time:** ~45 min

## What this module is about

The sales table lives in pandas, the formula is written in NumPy, the result goes to JSON for the site. At every border the data may be copied, change its type or stop being changeable. After the module the reader can:

- take numbers from pandas and return them;
- give results to ordinary Python;
- foresee copying and a change of type.

## The model: a common warehouse and different showcases

pandas, SciPy, scikit-learn and Matplotlib work with one warehouse, a block of numbers in memory. Every library adds its own showcase: labels, plots, algorithms. If the format of the numbers suits, libraries hand over the key to the warehouse (without a copy). If not, they move the goods to a new place (a copy).

```mermaid
flowchart TB
  M["numbers in memory"]
  P["pandas: labels, dates"] --- M
  S["SciPy, scikit-learn: algorithms"] --- M
  G["Matplotlib: plots"] --- M
  A["Arrow: exchange"] --- M
  J["JSON, Python lists"] -. "always a copy" .- M
```

## pandas → NumPy → pandas

```python
import numpy as np
import pandas as pd

sales = pd.DataFrame({"count": [3, 5, 2], "price": [250.0, 90.0, 400.0]})
table = sales.to_numpy()
print(table.dtype, table.shape)                    # one common type for all columns

count = sales["count"].to_numpy()
print(np.shares_memory(count, sales["count"]), count.flags.writeable)
editable = sales["count"].to_numpy(copy=True)
editable[0] = 100
print(sales["count"].tolist())

result = pd.DataFrame(table * 2, columns=sales.columns)
print(result)
```

```text
float64 (3, 2)
True False
[3, 5, 2]
   count  price
0    6.0  500.0
1   10.0  180.0
2    4.0  800.0
```

- A table with integer and fractional columns gave `float64`, the common type for all.
- One column is given without a copy but **read-only**: pandas 3 protects the table from hidden changes. To change it, `copy=True` is needed.
- The array is turned back into a table with the same column names.

The names of rows and columns do not get into the array. If the order of rows changes, the link to the labels is lost.

## Mixed types and gaps

```python
import pandas as pd

sales = pd.DataFrame({"product": ["tea", "cup"], "count": [3, 5]})
print(sales.to_numpy().dtype)                      # references to Python objects
gaps = pd.Series([3, None, 5], dtype="Int64")
print(gaps.to_numpy(dtype="float64", na_value=float("nan")))
```

```text
object
[ 3. nan  5.]
```

Text and numbers together give `object`, an array of references on which NumPy is slow and cannot do much. Numeric columns are selected first. Integers with gaps are converted to `float64`, where a gap is `nan`.

## Ordinary Python and JSON

```python
import json

import numpy as np

stock = np.array([7, 3, 9])
try:
    json.dumps({"stock": stock})
except TypeError as error:
    print(error)
print(json.dumps({"stock": stock.tolist(), "total": int(stock.sum())}))
print(type(stock[0]).__name__, type(stock.tolist()[0]).__name__, type(stock[0].item()).__name__)
```

```text
Object of type ndarray is not JSON serializable
{"stock": [7, 3, 9], "total": 19}
int64 int int
```

`json`, database drivers and many libraries do not know NumPy numbers. `tolist()` turns an array into a list, `item()` one number.

## When to use it

**Suitable:** a heavy formula over several columns, an algorithm from SciPy, passing features to a model.

**Not suitable, take something else:**

- the operation already exists in pandas and works on a column → stay in pandas: the labels are kept;
- the data goes to another program → Parquet or Arrow.

| Passage | Copy | What is lost |
|---|---|---|
| a numeric column → `to_numpy()` | usually no | row labels |
| a table of different types → `to_numpy()` | yes | column types |
| an array → `DataFrame` | yes, by default in pandas 3 | — |
| an array → a list | yes | the type, speed |

## Try it yourself

<details>
<summary>Apply `np.sqrt` directly to a pandas column. What is returned?</summary>


```python
import numpy as np
import pandas as pd

series = pd.Series([1.0, 4.0, 9.0], index=["tea", "cup", "pot"])
print(np.sqrt(series))
print(type(np.sqrt(series)).__name__, type(np.sqrt(series.to_numpy())).__name__)
```

```text
tea    1.0
cup    2.0
pot    3.0
dtype: float64
Series ndarray
```

pandas handles NumPy functions itself and keeps the labels. `to_numpy()` is needed only if the labels interfere or speed matters.


</details>

<details>
<summary>Try to change `count[0] = 100` without `copy=True`.</summary>


`ValueError: assignment destination is read-only`.


</details>

## Beginner mistakes

- ❌ `df.to_numpy()` for a table with text → ✅ `df.select_dtypes("number").to_numpy()`.
- ❌ `df.values` → ✅ `to_numpy()`: the intention and the copying are explicit.
- ❌ Adding arrays of two tables with a different order of rows → ✅ join by a key first.
- ❌ Putting `np.int64` into JSON → ✅ `int(...)` or `tolist()`.

## Summary

- At the border of libraries three things are checked: a copy, the type, the labels.
- Numbers are given without a copy, mixed tables are not.
- Ordinary Python types go outside, to JSON and databases.

**Next:** the NumPy track is complete. Tables are in the [pandas](../../../pandas/overview.en.md) track, models in the [machine learning](../../../machine-learning/overview.en.md) track.

## Related materials

- [10 · How an array is built](../10-memory-model/overview.en.md)
- [Series and DataFrame](../../../pandas/modules/02-series-and-dataframe/overview.en.md)
- [Polars](../../../pandas/modules/11-polars/overview.en.md)
- [Data preparation](../../../machine-learning/modules/03-data-preparation/overview.en.md)

## Sources

- [DataFrame.to_numpy](https://pandas.pydata.org/docs/reference/api/pandas.DataFrame.to_numpy.html)
- [pandas: Copy-on-Write](https://pandas.pydata.org/docs/user_guide/copy_on_write.html)
- [Interoperability with NumPy](https://numpy.org/doc/stable/user/basics.interoperability.html)
