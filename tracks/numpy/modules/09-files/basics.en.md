---
title: "09 · Files: basics"
lang: en
track: numpy
kind: module
doc: basics
slug: 09-files
part: 2
tags: [numpy, file-formats, npy, memory-mapping, csv]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 09 · Files: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [arrays](../01-arrays/overview.en.md), [types](../06-dtypes/overview.en.md) · **Time:** ~45 min

## What this module is about

The sales calculation takes a minute and is needed every day. It is worth saving the result, and the initial numbers have to be read from a file sent by the shop. After the module the reader can:

- save one and several arrays;
- read and write CSV tables;
- choose a format for the task.

## The model: a box with a label

In memory an array is numbers and a description: the type and the shape. An `.npy` file keeps both: a box with a label. On opening it, NumPy knows exactly what is inside. A text file is the same numbers copied by hand: anyone can read it, but the type and the shape have to be guessed.

```mermaid
flowchart LR
  A["an array<br/>int64, 2×3"] -->|np.save| B[".npy<br/>a label + bytes"]
  A -->|np.savetxt| C[".csv<br/>text only"]
  B -->|np.load| D["the same array"]
  C -->|np.loadtxt| E["float64 unless<br/>the type is given"]
```

## One array and several

`np.save("sales.npy", sales)` and `np.load("sales.npy")` are the pair for one array. For several there is an archive:

```python
import numpy as np

sales = np.array([[3, 5, 0], [1, 0, 4]])
price = np.array([250.0, 90.0, 400.0])
np.savez("shop.npz", sales=sales, price=price)

with np.load("shop.npz") as shop:
    print(shop.files)
    print(shop["sales"] @ shop["price"])
```

```text
['sales', 'price']
[1200. 1850.]
```

- The argument names `sales=` and `price=` became the names inside the archive; the list of names is in `files`.
- An array is read from the disk at the moment of the access `shop["sales"]`.
- `with` closes the file. On Windows an archive that is not closed cannot be deleted or overwritten.

## A CSV table

```python
from pathlib import Path

import numpy as np

Path("sales.csv").write_text("day,tea,cup\n1,3,5\n2,1,0\n3,4,2\n", encoding="utf-8")

table = np.loadtxt("sales.csv", delimiter=",", skiprows=1, dtype=np.int64)
print(table)
tea = np.loadtxt("sales.csv", delimiter=",", skiprows=1, usecols=1)
print(tea)

np.savetxt("total.csv", table[:, 1:].sum(axis=1), fmt="%d", header="total", comments="")
print(Path("total.csv").read_text().split())
```

```text
[[1 3 5]
 [2 1 0]
 [3 4 2]]
[3. 1. 4.]
['total', '8', '1', '6']
```

- `skiprows=1` skips the header: `loadtxt` expects numbers only.
- The type is given explicitly. Without `dtype` the result is `float64`, as for `tea`.
- `usecols` reads the needed columns.
- On writing, `fmt="%d"` sets the look of a number, `comments=""` removes the `#` sign before the header.

## When to use it

**Suitable:** intermediate results, training sets, numeric tables without gaps, instrument readings.

**Not suitable, take something else:**

- the table has text, dates, gaps → [pandas](../../../pandas/overview.en.md);
- the file is read by programs in other languages → Parquet or CSV;
- the data often changes in parts → a database.

| Format | Type and shape | Size | Read by other programs |
|---|---|---|---|
| `.npy` | kept | as in memory | rarely |
| `.npz` | kept | as in memory or compressed | rarely |
| CSV | lost | usually larger | almost all |
| Parquet | column types are kept | compressed | many |

## Try it yourself

<details>
<summary>Which is larger: `.npy` or text? Is precision lost in text?</summary>


```python
from pathlib import Path

import numpy as np

numbers = np.random.default_rng(1).random(100_000)
np.save("numbers.npy", numbers)
np.savetxt("numbers.txt", numbers)
np.savetxt("short.txt", numbers, fmt="%.3f")
for name in ("numbers.npy", "numbers.txt", "short.txt"):
    print(name, Path(name).stat().st_size)
print(np.array_equal(np.loadtxt("numbers.txt"), numbers))
print(np.array_equal(np.loadtxt("short.txt"), numbers))
```

```text
numbers.npy 800128
numbers.txt 2600000
short.txt 700000
True
False
```

A fractional number takes 8 bytes in `.npy` and about 25 characters in text with the default format `%.18e`. This format keeps the precision, and `%.3f` does not.


</details>

<details>
<summary>What happens if `sales.npy` is saved a second time?</summary>


The file is silently overwritten. There is no warning, so a date is often added to the name.


</details>

<details>
<summary>Remove `skiprows=1` in the CSV example. What happens?</summary>


`ValueError`: the word `day` does not turn into a number.


</details>

## Beginner mistakes

- ❌ Keeping an intermediate calculation in CSV → ✅ `np.save`.
- ❌ `np.loadtxt` on a file with gaps → ✅ `genfromtxt` or pandas.
- ❌ Forgetting `delimiter=","` → ✅ the default separator is whitespace.
- ❌ Not closing an `.npz` → ✅ `with np.load(...)`.

## Summary

- `.npy` and `.npz` keep the type and the shape, text does not.
- `loadtxt` reads even numeric tables.
- For tables with text and gaps take pandas.

**Next:** what actually lies in memory and why transposing is instant, in [module 10](../10-memory-model/overview.en.md).

## Related materials

- [06 · Data types](../06-dtypes/overview.en.md)
- [pandas](../../../pandas/overview.en.md)

## Sources

- [Input and output](https://numpy.org/doc/stable/reference/routines.io.html)
- [numpy.savez](https://numpy.org/doc/stable/reference/generated/numpy.savez.html)
- [numpy.loadtxt](https://numpy.org/doc/stable/reference/generated/numpy.loadtxt.html)
