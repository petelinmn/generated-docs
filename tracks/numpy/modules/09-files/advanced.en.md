---
title: "09 · Files: advanced"
lang: en
track: numpy
kind: module
doc: advanced
slug: 09-files
part: 2
tags: [numpy, file-formats, npy, memory-mapping, csv]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 09 · Files: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Compression

```python
from pathlib import Path

import numpy as np

rng = np.random.default_rng(1)
data = {"stock": rng.integers(0, 5, size=1_000_000), "noise": rng.random(1_000_000)}
for name, values in data.items():
    np.savez("plain.npz", values)
    np.savez_compressed("packed.npz", values)
    plain, packed = (Path(f).stat().st_size for f in ("plain.npz", "packed.npz"))
    print(f"{name}: {plain / 1e6:.1f} MB -> {packed / 1e6:.1f} MB")
```

```text
stock: 8.0 MB -> 0.6 MB
noise: 8.0 MB -> 7.5 MB
```

The stock made of small numbers shrank many times, the random fractions almost did not. Compression slows writing and reading down. It is often better to choose a narrow [type](../06-dtypes/overview.en.md) first: `int8` reduces the stock eight times at once.

## A file larger than memory: `memmap`

Memory mapping: the operating system loads the pages of the file as they are accessed.

```python
import numpy as np

log = np.lib.format.open_memmap("log.npy", mode="w+", dtype=np.float32, shape=(1_000_000, 4))
log[:, 0] = np.arange(1_000_000)
log[500_000] = [1, 2, 3, 4]
log.flush()
del log

view = np.load("log.npy", mmap_mode="r")
print(type(view).__name__, view.shape, f"{view.nbytes / 1e6:.0f} MB in the file")
print(view[499_999:500_002, 0])
try:
    view[0, 0] = 5
except ValueError as error:
    print(error)
```

```text
memmap (1000000, 4) 16 MB in the file
[4.99999e+05 1.00000e+00 5.00001e+05]
assignment destination is read-only
```

- `open_memmap` creates an `.npy` file of the needed size and lets you write in parts.
- `np.load(..., mmap_mode="r")` opens instantly; only the touched rows are read.
- A slice remains a mapping. A sum over the whole array reads the whole file but does not need as much memory.

| Mode | Action |
|---|---|
| `"r"` | read only |
| `"r+"` | reading and writing to the file |
| `"c"` | the changes stay in memory |
| `"w+"` | create or overwrite (`np.memmap`, `open_memmap`) |

An `.npz` archive cannot be opened this way: `mmap_mode` has no effect on it.

## Gaps in text

```python
from io import StringIO

import numpy as np

text = "day,tea,cup\n1,3,\n2,,7\n"
try:
    np.loadtxt(StringIO(text), delimiter=",", skiprows=1)
except ValueError as error:
    print(str(error)[:60])
table = np.genfromtxt(StringIO(text), delimiter=",", names=True)
print(table.dtype.names, table["tea"], np.nanmean(table["cup"]))
print(np.genfromtxt(StringIO(text), delimiter=",", skip_header=1, filling_values=0))
```

```text
could not convert string '' to float64 at row 0, column 3.
('day', 'tea', 'cup') [ 3. nan] 7.0
[[1. 3. 0.]
 [2. 0. 7.]]
```

`genfromtxt` puts `nan` into an empty place, `names=True` takes the names from the header and returns a structured array. The function is slower than `loadtxt`. For large CSV files the fastest is `pandas.read_csv(...).to_numpy()`.

## Binary data of instruments

```python
import numpy as np

samples = np.array([1, 2, 3, 4], dtype="<i2")
samples.tofile("signal.raw")
print(np.fromfile("signal.raw", dtype="<i2"))
print(np.fromfile("signal.raw", dtype=">i2"))

packet = b"\x01\x00\x02\x00\x03\x00"
numbers = np.frombuffer(packet, dtype="<u2", offset=2)
print(numbers, numbers.flags.writeable)
```

```text
[1 2 3 4]
[ 256  512  768 1024]
[2 3] False
```

A file without a header knows neither the type, nor the shape, nor the byte order: with the wrong order the result was 256, 512… without an error. `frombuffer` does not copy the bytes of the message, so an array over `bytes` is read-only.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `tofile` for storage | no type and shape | `np.save` |
| compressing noise | time without a gain | `savez` |
| `memmap` and random rows on an HDD | very slow | read in order, in parts |
| writing over a working file | half a file after a failure | a temporary file and a replacement |

## Related materials

- [06 · Data types](../06-dtypes/overview.en.md)
- [pandas](../../../pandas/overview.en.md)

## Sources

- [numpy.load](https://numpy.org/doc/stable/reference/generated/numpy.load.html)
- [numpy.memmap](https://numpy.org/doc/stable/reference/generated/numpy.memmap.html)
- [numpy.genfromtxt](https://numpy.org/doc/stable/reference/generated/numpy.genfromtxt.html)
- [numpy.fromfile](https://numpy.org/doc/stable/reference/generated/numpy.fromfile.html)
