---
title: "09 · Files"
lang: en
track: numpy
kind: module
doc: overview
slug: 09-files
part: 2
levels: [1, 2, 3, 4]
tags: [numpy, file-formats, npy, memory-mapping, csv]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 09 · Files

🌐 [Русский](overview.ru.md) · **English**

> `np.save` and `np.load` keep an array with its type and shape. Text is needed for exchange with people and other programs.

## In brief

The module is about saving a result and reading someone else's data: the native `.npy` format, the `.npz` archive, CSV tables and files larger than memory.

## Key ideas

- `.npy` is one array, `.npz` is several under names.
- A text file does not remember the type and the shape, it is larger and slower.
- `loadtxt` reads even numeric tables, `genfromtxt` tolerates gaps.
- `mmap_mode="r"` opens a huge file without loading it into memory.
- Files from others are not opened with `allow_pickle=True`.

## Minimal example

```python
import numpy as np

sales = np.array([[3, 5, 0], [1, 0, 4]])
np.save("sales.npy", sales)
print(np.load("sales.npy"))
```

```text
[[3 5 0]
 [1 0 4]]
```

## When to use it and when not

| Task | Tool |
|---|---|
| keep an array between runs | `np.save` |
| a table with dates, text, gaps | pandas |
| exchange with other systems, large tables | Parquet |
| multidimensional data with labels and chunks | HDF5, Zarr |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `save`/`load`, `savez`, reading CSV |
| [2. Advanced](advanced.en.md) | compression, `memmap`, gaps in text, binary files |
| [3. Expert](expert.en.md) | the structure of `.npy`, pickle safety, reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn numpy 09-files level 5` |
| 6. Tests | not created yet — `/learn numpy 09-files level 6` |

## Related materials

- [06 · Data types](../06-dtypes/overview.en.md)
- [pandas](../../../pandas/overview.en.md)
