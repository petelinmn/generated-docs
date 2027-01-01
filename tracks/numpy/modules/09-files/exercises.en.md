---
title: "Exercises: 09 · Files"
lang: en
track: numpy
kind: module
doc: exercises
slug: 09-files
part: 2
tags: [numpy, file-formats, npy, memory-mapping, csv]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Exercises: 09 · Files

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A week in an archive

**Task:** save a sales table and the product names into one `.npz`, read it and print the total of every product as a dictionary.

<details>
<summary>Hint</summary>


Strings are stored in an array too; `tolist()` gives ordinary Python values.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

np.savez("week.npz", sold=np.array([[3, 5], [1, 0]]), names=np.array(["tea", "cup"]))
with np.load("week.npz") as week:
    total = week["sold"].sum(axis=0)
    print(dict(zip(week["names"].tolist(), total.tolist())))
```

```text
{'tea': 4, 'cup': 5}
```


</details>

## 2. A comma instead of a point

**Task:** in the file the separator is `;`, and the fractional part is separated by a comma. Find the total revenue.

<details>
<summary>Hint</summary>


Replace the comma with a point before parsing.


</details>

<details>
<summary>Solution</summary>


```python
from io import StringIO

import numpy as np

text = "shop;revenue\n1;100,5\n2;200,0\n"
table = np.loadtxt(StringIO(text.replace(",", ".")), delimiter=";", skiprows=1)
print(table[:, 1].sum())
```

```text
300.5
```

The replacement is safe because the comma does not separate columns here.


</details>

## 3. The mean of a large file

**Task:** compute the means of the columns of an `.npy` file, keeping at most `chunk` rows in memory.

<details>
<summary>Hint</summary>


`mmap_mode="r"`, slices and accumulating the sum in `float64`.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

def mean_by_chunks(path, chunk):
    data = np.load(path, mmap_mode="r")
    total = np.zeros(data.shape[1])
    for start in range(0, len(data), chunk):
        total += data[start:start + chunk].sum(axis=0, dtype=np.float64)
    return total / len(data)

rng = np.random.default_rng(3)
big = rng.random((100_000, 3), dtype=np.float32)
np.save("big.npy", big)
print(np.allclose(mean_by_chunks("big.npy", 8192), big.mean(axis=0, dtype=np.float64)))
```

```text
True
```


</details>

## 4. Instrument records

**Task:** a cash register writes records in a row: a number (4 bytes unsigned), a price (float32), a quantity (2 bytes unsigned), the order is little-endian. Read the file and find the revenue.

<details>
<summary>Hint</summary>


A structured `dtype` and `fromfile`.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

record = np.dtype([("id", "<u4"), ("price", "<f4"), ("count", "<u2")])
np.array([(1, 2.5, 3), (2, 9.0, 1)], dtype=record).tofile("sales.bin")

sales = np.fromfile("sales.bin", dtype=record)
print(record.itemsize, sales["id"], (sales["price"] * sales["count"]).sum())
```

```text
10 [1 2] 16.5
```

A record takes 10 bytes: there is no padding without `align=True`, just as in the file of the cash register.


</details>
