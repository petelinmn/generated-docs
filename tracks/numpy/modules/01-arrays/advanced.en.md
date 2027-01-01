---
title: "01 · Arrays: advanced"
lang: en
track: numpy
kind: module
doc: advanced
slug: 01-arrays
part: 1
tags: [numpy, arrays, dtype, shape, vectorization]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 01 · Arrays: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## `arange` with a fractional step

`arange` computes the number of elements by dividing the length of the interval by the step. For fractional numbers this division is inexact, and the last element is sometimes there and sometimes not:

```python
import numpy as np

print(len(np.arange(0, 1, 0.1)), np.arange(0, 1, 0.1)[-1])
print(len(np.arange(1, 1.3, 0.1)), np.arange(1, 1.3, 0.1))
print(np.linspace(1, 1.3, 3, endpoint=False))
values, step = np.linspace(0, 100, 5, retstep=True)
print(values, step)
```

```text
10 0.9
4 [1.  1.1 1.2 1.3]
[1.  1.1 1.2]
[  0.  25.  50.  75. 100.] 25.0
```

Three numbers were expected in the second line of the output, but there are four: the right boundary `1.3` got into the result. The rule is simple: `arange` is for integers, `linspace` for fractions. `endpoint=False` excludes the right boundary, `retstep=True` also returns the step.

## How much an array takes

```python
import sys
import numpy as np

n = 1_000_000
numbers = list(range(n))
list_bytes = sys.getsizeof(numbers) + sum(sys.getsizeof(x) for x in numbers)
print("list :", round(list_bytes / 2**20), "MiB")
for dtype in (np.int64, np.int32, np.int16):
    a = np.zeros(n, dtype=dtype)
    print(f"{a.dtype}:", round(a.nbytes / 2**20, 1), "MiB, item", a.itemsize, "bytes")
```

```text
list : 34 MiB
int64: 7.6 MiB, item 8 bytes
int32: 3.8 MiB, item 4 bytes
int16: 1.9 MiB, item 2 bytes
```

A list stores an eight-byte reference and a separate object for every number. An array stores the values only: `nbytes = size * itemsize`. A smaller type reduces the memory but narrows the range: `int16` holds numbers up to 32,767.

## An array after a sample, from a generator, from a function

```python
import numpy as np

plan = np.array([[3.0, 5.0], [1.0, 2.0]], dtype=np.float32)
fact = np.zeros_like(plan)
print(fact.shape, fact.dtype)

days = np.fromiter((d * d for d in range(5)), dtype=np.int64, count=5)
print(days)

grid = np.fromfunction(lambda product, day: product * 10 + day, (3, 4), dtype=np.int64)
print(grid)
```

```text
(2, 2) float32
[ 0  1  4  9 16]
[[ 0  1  2  3]
 [10 11 12 13]
 [20 21 22 23]]
```

- `zeros_like`, `ones_like`, `full_like`, `empty_like` take the shape **and the type** of the sample.
- `fromiter` reads any iterable without creating an intermediate list. If the number of elements is known, `count` avoids reallocations.
- `fromfunction` calls the function once with arrays of indices, not once per cell.

## Why an array does not grow

```python
import timeit
import numpy as np

def append_each(n):
    a = np.array([], dtype=np.int64)
    for i in range(n):
        a = np.append(a, i)      # a new array every time
    return a

def collect(n):
    rows = []
    for i in range(n):
        rows.append(i)
    return np.array(rows, dtype=np.int64)

slow = min(timeit.repeat(lambda: append_each(20_000), number=1, repeat=3))
fast = min(timeit.repeat(lambda: collect(20_000), number=1, repeat=3))
print("same result:", np.array_equal(append_each(100), collect(100)))
print("np.append is slower at least 10 times:", slow / fast > 10)
```

```text
same result: True
np.append is slower at least 10 times: True
```

`np.append` copies all the previous elements to a new array, so collecting n values takes about n² copies. If the size is known, the array is created at once and filled by index; if not, a list is collected.

## Printing

```python
import numpy as np

print(np.arange(2000))
with np.printoptions(precision=2, suppress=True):
    print(np.array([1 / 3, 1e-7, 1234.5678]))
print(np.array([1 / 3, 1e-7, 1234.5678]))
print(repr(np.array([1, 2], dtype=np.int16)))
```

```text
[   0    1    2 ... 1997 1998 1999]
[   0.33    0.   1234.57]
[3.33333333e-01 1.00000000e-07 1.23456780e+03]
array([1, 2], dtype=int16)
```

- An array longer than 1000 elements is shortened with an ellipsis: that is printing only, the data is intact.
- `printoptions` works inside `with`; `set_printoptions` changes the settings for the whole program.
- `print` shows `str`, and `repr` adds the `dtype` if it differs from the usual one.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `arange(0, 1, 0.1)` for a scale | an unstable length | `linspace` |
| `zeros(n)` for counters | fractional numbers in the report | `dtype=np.int64` |
| `zeros_like(integer)` for averages | the fraction is lost | `zeros_like(a, dtype=np.float64)` |
| `np.append` in a loop | quadratic time | a list or a known size |
| reading `empty` before writing | random numbers | `zeros` |

## Related materials

- [NumPy in one module (pandas)](../../../pandas/modules/01-numpy-arrays/overview.en.md)
- [Python types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- [Arrays and linked lists](../../../algorithms/modules/02-arrays-and-linked-lists/overview.en.md)
- [Memory hierarchy and caches](../../../computer-architecture/modules/05-memory-hierarchy/overview.en.md)

## Sources

- [numpy.arange](https://numpy.org/doc/stable/reference/generated/numpy.arange.html)
- [numpy.linspace](https://numpy.org/doc/stable/reference/generated/numpy.linspace.html)
- [numpy.fromiter](https://numpy.org/doc/stable/reference/generated/numpy.fromiter.html)
- [numpy.set_printoptions](https://numpy.org/doc/stable/reference/generated/numpy.set_printoptions.html)
