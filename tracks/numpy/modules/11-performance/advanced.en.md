---
title: "11 · Performance: advanced"
lang: en
track: numpy
kind: module
doc: advanced
slug: 11-performance
part: 3
tags: [numpy, performance, vectorization, profiling, numba]
versions: "NumPy 2.6; Numba 0.68 (NumPy 2.5); Python 3.13"
status: draft
updated: 2027-01-01
---

# 11 · Performance: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Temporary arrays

The formula `2 * x + 3 * x * x + 1` is computed step by step, and every step creates an array of the same size.

```python
import tracemalloc

import numpy as np

x = np.random.default_rng(1).random(1_000_000)     # 8 MB

def simple():
    return 2 * x + 3 * x * x + 1

def reuse():
    result = 3 * x
    result += 2
    result *= x
    result += 1
    return result

for function in (simple, reuse):
    tracemalloc.start()
    function()
    print(f"{function.__name__:7} peak {tracemalloc.get_traced_memory()[1] / 1e6:.0f} MB")
    tracemalloc.stop()
print(np.allclose(simple(), reuse()))
```

```text
simple  peak 24 MB
reuse   peak 8 MB
True
```

Actions with assignment (`+=`, `*=`) write to already allocated memory. Here the formula is also rewritten by Horner's scheme: `(3x + 2)·x + 1`. The gain is noticeable on arrays larger than the processor cache; on small ones readability is more important. The `numexpr` library does the same automatically, walking over the data in blocks.

## `out=`: a ready buffer

```python
import numpy as np

frames = np.random.default_rng(1).random((100, 50_000))
buffer = np.empty(50_000)
total = np.zeros(50_000)
for frame in frames:
    np.multiply(frame, 0.5, out=buffer)            # no new array at every step
    total += buffer
print(np.allclose(total, frames.sum(axis=0) * 0.5))
```

```text
True
```

The buffer is allocated once and serves all the steps of the loop. Ufuncs and most aggregates have the `out` parameter.

## Processing in chunks

Broadcasting "each with each" easily creates an intermediate array larger than memory.

```python
import tracemalloc

import numpy as np

clients = np.random.default_rng(1).random((4000, 20))
shops = np.random.default_rng(2).random((500, 20))

def nearest_all():
    return ((clients[:, None, :] - shops[None, :, :]) ** 2).sum(axis=-1).argmin(axis=1)

def nearest_chunks(size=250):
    result = np.empty(len(clients), dtype=np.int64)
    for start in range(0, len(clients), size):
        part = clients[start:start + size, None, :] - shops[None, :, :]
        result[start:start + size] = (part ** 2).sum(axis=-1).argmin(axis=1)
    return result

for function in (nearest_all, nearest_chunks):
    tracemalloc.start()
    answer = function()
    print(f"{function.__name__:14} peak {tracemalloc.get_traced_memory()[1] / 1e6:4.0f} MB")
    tracemalloc.stop()
print(np.array_equal(nearest_all(), nearest_chunks()))
```

```text
nearest_all    peak  640 MB
nearest_chunks peak   41 MB
True
```

The answer is the same, the memory is about ten times smaller, and it is often faster too: a block fits in the cache. The block size is chosen so that the intermediate array takes units or tens of megabytes. For nearest neighbors in large data there is `scipy.spatial.KDTree`.

## Techniques without loops

```python
import numpy as np

product = np.array([2, 0, 2, 1, 0, 2])
amount = np.array([5.0, 1.0, 3.0, 7.0, 2.0, 2.0])
print(np.bincount(product, weights=amount))        # the sum by group

stock = np.array([7, 3, 9])
print(stock[product])                              # a join by an index table

starts = np.array([0, 2, 5])
print(np.add.reduceat(amount, starts))             # sums of segments

moves = np.array([5, -2, -4, 6])
print(10 + np.cumsum(moves))                       # a running balance
run = np.array([4, 4, 7, 7, 7, 2])
print(np.flatnonzero(np.diff(run)))                # after these positions the value changes
```

```text
[ 3.  7. 10.]
[9 7 9 3 7 9]
[ 6. 12.  2.]
[15 13  9 15]
[1 4]
```

| Task | Technique |
|---|---|
| a sum or a count by groups | `np.bincount(group, weights=…)` |
| substitution from a reference table | `table[indices]` |
| segments of different lengths | `np.add.reduceat` |
| accumulation | `cumsum`, `maximum.accumulate` |
| changes and bounds of runs | `diff`, `flatnonzero` |
| a search in sorted data | `searchsorted` |

## The type and the order

`float32` is half the size and on many operations about twice as fast as `float64`, but the [precision](../06-dtypes/overview.en.md) is about seven digits. The traversal must go [along the memory](../10-memory-model/overview.en.md).

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `out=` and `+=` everywhere | unreadable code without a gain | only in hot places |
| `counts[indices] += 1` | repetitions are counted once | `np.bincount`, `np.add.at` |
| a huge intermediate array | `MemoryError`, swapping to disk | processing in chunks |
| a loop over table columns | frequent cache misses | `axis` |

## Related materials

- [03 · Functions and aggregates](../03-ufuncs-and-aggregation/overview.en.md)
- [10 · How an array is built](../10-memory-model/overview.en.md)
- [pandas performance](../../../pandas/modules/10-performance-and-memory/overview.en.md)
- [Python performance](../../../python/modules/18-performance/overview.en.md)

## Sources

- [Universal functions: the out parameter](https://numpy.org/doc/stable/reference/ufuncs.html)
- [numpy.bincount](https://numpy.org/doc/stable/reference/generated/numpy.bincount.html)
- [numpy.ufunc.reduceat](https://numpy.org/doc/stable/reference/generated/numpy.ufunc.reduceat.html)
