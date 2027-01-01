---
title: "09 · Files: expert"
lang: en
track: numpy
kind: module
doc: expert
slug: 09-files
part: 2
tags: [numpy, file-formats, npy, memory-mapping, csv]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 09 · Files: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## The structure of `.npy`

```python
import numpy as np

np.save("a.npy", np.arange(6, dtype=np.int16).reshape(2, 3))
with open("a.npy", "rb") as file:
    print(np.lib.format.read_magic(file))
    print(np.lib.format.read_array_header_1_0(file))
    print(file.tell(), len(file.read()))
```

```text
(1, 0)
((2, 3), False, dtype('int16'))
128 12
```

The file starts with the signature `\x93NUMPY` and the format version, then come the length of the header and the header itself: the text of a Python dictionary with the fields `descr`, `fortran_order`, `shape`. It is padded with spaces so that the data starts at a position that is a multiple of 64: this is convenient for memory mapping. After 128 bytes of the header come 12 bytes of data: 6 numbers of 2 bytes.

`.npz` is an ordinary ZIP with files `name.npy` inside, any archiver opens it.

## Reference

| Function | Purpose | Important parameters |
|---|---|---|
| `save`, `load` | one array | `allow_pickle`, `mmap_mode` |
| `savez`, `savez_compressed` | an archive | the names are keyword arguments |
| `loadtxt` | even text | `dtype`, `delimiter`, `skiprows`, `usecols`, `max_rows`, `converters`, `quotechar`, `ndmin`, `unpack` |
| `genfromtxt` | text with gaps | `names`, `missing_values`, `filling_values`, `skip_header`, `skip_footer` |
| `savetxt` | writing text | `fmt`, `delimiter`, `header`, `footer`, `comments` |
| `fromfile`, `tofile` | raw bytes | `dtype`, `count`, `offset` |
| `frombuffer`, `tobytes` | bytes in memory | `dtype`, `count`, `offset` |
| `memmap`, `lib.format.open_memmap` | mapping a file | `mode`, `shape`, `offset` |
| `fromregex` | parsing by a regular expression | `regexp`, `dtype` |
| `array2string`, `set_printoptions` | the look when printed | `precision`, `suppress`, `threshold` |

## Safety: pickle

```python
import numpy as np

mixed = np.array([{"name": "tea"}, None], dtype=object)
np.save("mixed.npy", mixed)
try:
    np.load("mixed.npy")
except ValueError as error:
    print(error)
try:
    np.save("safe.npy", mixed, allow_pickle=False)
except ValueError as error:
    print(error)
```

```text
Object arrays cannot be loaded when allow_pickle=False
Object arrays cannot be saved when allow_pickle=False
```

An array of objects is stored through `pickle`, and on reading it can execute arbitrary code. This is why `load` refuses by default. `allow_pickle=True` is acceptable only for your own files. On writing it is useful to set `allow_pickle=False`: the error appears at once and not at the reader's side.

## Reliable writing

```python
import os
from pathlib import Path

import numpy as np

def save_atomic(path, array):
    path = Path(path)
    temporary = path.with_suffix(".tmp")
    with open(temporary, "wb") as file:            # a file object: no extension is added
        np.save(file, array)
        file.flush()
        os.fsync(file.fileno())
    os.replace(temporary, path)                    # the reader sees the old or the new file

save_atomic("stock.npy", np.array([5, 0, 7]))
print(np.load("stock.npy"), Path("stock.tmp").exists())
```

```text
[5 0 7] False
```

If the program fails in the middle, the previous file remains. The temporary file must be on the same disk, otherwise the replacement is not atomic.

## Gotchas

```python
from io import StringIO
from pathlib import Path

import numpy as np

np.save("report", np.arange(3))                    # the extension is added
print(Path("report.npy").exists(), Path("report").exists())

print(np.loadtxt(StringIO("1 2 3")).shape, np.loadtxt(StringIO("1 2 3"), ndmin=2).shape)
print(np.loadtxt(StringIO("9007199254740993")).astype(np.int64))
print(np.loadtxt(StringIO("9007199254740993"), dtype=np.int64))

np.savez("two.npz", np.arange(2), np.arange(3))
with np.load("two.npz") as archive:
    print(archive.files)
```

```text
True False
(3,) (1, 3)
9007199254740992
9007199254740993
['arr_0', 'arr_1']
```

- `save` adds `.npy` to a name without an extension.
- One line of text gives a one-dimensional array and not a table: code that expects two axes breaks on a file of one record. `ndmin=2` helps.
- Without `dtype` large identifiers pass through `float64` and lose the last digit.
- Unnamed arrays get the names `arr_0`, `arr_1`.

## Interview questions

<details>
<summary>Why is `.npy` better than CSV?</summary>


It keeps the type and the shape, is exact, more compact, is read without parsing text and can be memory-mapped.


</details>

<details>
<summary>How does `.npz` differ from `.npy`?</summary>


It is a ZIP archive of several `.npy` files. It is read lazily, by name; memory mapping is not supported.


</details>

<details>
<summary>Why is `allow_pickle=True` dangerous?</summary>


Reading a pickle can execute someone else's code.


</details>

<details>
<summary>How to process a 200 GB file on a machine with 16 GB of memory?</summary>


Open it with `mmap_mode="r"` and go through it in parts, accumulating the result. Or Dask, Zarr.


</details>

<details>
<summary>`loadtxt` or `genfromtxt`?</summary>


`loadtxt` is faster and stricter, `genfromtxt` fills the gaps. For large tables take pandas.


</details>

<details>
<summary>Why do the numbers read from a file look like garbage?</summary>


A wrong `dtype` or byte order in `fromfile`: a raw file has no description.


</details>

<details>
<summary>Why can an array from `frombuffer` not be changed?</summary>


It looks at immutable `bytes`. A `.copy()` or a `bytearray` is needed.


</details>

<details>
<summary>When does `memmap` not help?</summary>


When all the data is needed many times anyway, the access is random or the disk is slow.


</details>

<details>
<summary>Will `np.save` store the slice `a[:, ::2]` correctly?</summary>


Yes: only the elements of the slice are written in a row, the original array does not get into the file.


</details>

<details>
<summary>How to keep metadata: units, the date, axis labels?</summary>


In the `.npz` as a separate array of strings, or as JSON next to it. If there is a lot of metadata, take HDF5, Zarr, NetCDF.


</details>

## Code review checklist

- There is no `allow_pickle=True` for external files.
- Archives are opened with `with`.
- A `dtype` is set for identifiers in text.
- `loadtxt` for a possible single line has `ndmin=2`.
- Raw formats are read with an explicit byte order: `"<i2"`.
- Important files are written through a temporary one and `os.replace`.

## Related materials

- [06 · Data types](../06-dtypes/overview.en.md)
- [pandas](../../../pandas/overview.en.md)

## Sources

- [numpy.lib.format](https://numpy.org/doc/stable/reference/generated/numpy.lib.format.html)
- [numpy.load](https://numpy.org/doc/stable/reference/generated/numpy.load.html)
- [numpy.loadtxt](https://numpy.org/doc/stable/reference/generated/numpy.loadtxt.html)
- [pickle: the security warning](https://docs.python.org/3/library/pickle.html)
