---
title: "01 · Arrays: expert"
lang: en
track: numpy
kind: module
doc: expert
slug: 01-arrays
part: 1
tags: [numpy, arrays, dtype, shape, vectorization]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 01 · Arrays: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## Reference: creation

| Function | What it creates | Default type |
|---|---|---|
| `array(obj)` | a copy of the data | by the content |
| `asarray(obj)` | an array; without a copy if possible | by the content |
| `zeros`, `ones` | zeros, ones | `float64` |
| `empty` | uninitialized memory | `float64` |
| `full(shape, v)` | equal values | the type of `v` |
| `arange([start,] stop[, step])` | the step is given | by the arguments |
| `linspace(a, b, num=50)` | the number of points is given | `float64` |
| `logspace`, `geomspace` | points on a logarithmic scale | `float64` |
| `eye(n, m, k)`, `identity(n)` | an identity matrix, `k` shifts the diagonal | `float64` |
| `diag(v)` | a diagonal matrix or the diagonal | as `v` has |
| `tri`, `tril`, `triu` | triangular matrices | `float64` / as the input has |
| `fromiter`, `fromfunction` | from an iterator, from a function of indices | is given |
| `frombuffer(buf, dtype)` | a view of someone else's memory | `float64` |
| `*_like(a)` | by the shape and type of the sample | as `a` has |
| `meshgrid`, `indices` | coordinate grids | by the arguments |

## Reference: attributes

| Attribute | Meaning |
|---|---|
| `shape`, `ndim`, `size` | sizes, number of axes, number of elements |
| `dtype`, `itemsize`, `nbytes` | type, bytes per element, bytes in total |
| `T`, `mT` | transposition of all axes; of the last two only |
| `flat` | an iterator over all elements in a row |
| `real`, `imag` | the parts of complex numbers |
| `base`, `flags`, `strides`, `data` | the memory layout, [module 10](../10-memory-model/overview.en.md) |

Methods for output to Python: `tolist()` gives nested lists, `item()` one value, `tobytes()` bytes, `astype(dtype)` a new array of another type.

## `array`, `asarray` and the `copy` parameter

```python
import numpy as np

a = np.array([1, 2, 3])
print(np.asarray(a) is a, np.array(a) is a)
print(np.shares_memory(np.array(a, copy=None), a))

try:
    np.array([1, 2, 3], copy=False)
except ValueError as error:
    print(str(error).splitlines()[0])

def total(values):
    values = np.asarray(values, dtype=np.float64)
    return values.sum()

print(total([1, 2, 3]), total(a), total((0.5, 1)))
```

```text
True False
True
Unable to avoid copy while creating an array as requested.
6.0 6.0 1.5
```

- `np.array` always copies by default, `np.asarray` only when there is no other way.
- In NumPy 2 the `copy` parameter has three values: `True` means copy, `None` if needed, `False` **never**: if a copy is unavoidable, `ValueError` is raised. In NumPy 1 `copy=False` meant "if needed".
- A function that accepts something "array-like" starts with `np.asarray`: it works both with a list and with an array. If the function changes the data, an explicit copy is needed.

## NumPy scalars and `0-d` arrays

```python
import numpy as np

a = np.array([3, 5])
x = a[0]
print(type(x), repr(x), x.item(), type(x.item()))
print(np.array(7).shape, np.array(7).ndim, np.array([7]).shape)
print(isinstance(x, int), isinstance(np.float64(1.5), float))

import json
try:
    json.dumps({"sold": x})
except TypeError as error:
    print(error)
print(json.dumps({"sold": x.item(), "days": a.tolist()}))
```

```text
<class 'numpy.int64'> np.int64(3) 3 <class 'int'>
() 0 (1,)
False True
Object of type int64 is not JSON serializable
{"sold": 3, "days": [3, 5]}
```

- A single element is a NumPy scalar (`np.int64`), not an `int`. It behaves like a number but is not an `int`.
- `np.float64` inherits from `float`, so with fractions the incompatibility is noticed less often.
- The standard `json` does not know `np.int64`. Values are converted with `item()`, an array with `tolist()`.
- `np.array(7)` has the shape `()`: zero axes, one element. It is not the same as `np.array([7])` with the shape `(1,)`.

## Gotcha: rows of different length

```python
import numpy as np

try:
    np.array([[1, 2, 3], [4, 5]])
except ValueError as error:
    print(error)

ragged = np.array([[1, 2, 3], [4, 5]], dtype=object)
print(ragged.shape, ragged.dtype, ragged * 2)
```

```text
setting an array element with a sequence. The requested array has an inhomogeneous shape after 1 dimensions. The detected shape was (2,) + inhomogeneous part.
(2,) object [list([1, 2, 3, 1, 2, 3]) list([4, 5, 4, 5])]
```

Ragged data is an error since NumPy 1.24. With `dtype=object` there will be an array, but it stores references to lists: multiplying by 2 repeated the lists, and there is neither speed nor element-wise arithmetic. Such data is padded to a rectangle or stored as one array with row boundaries.

## Gotcha: `empty`, truth, an empty array

```python
import numpy as np

a = np.empty(3)
print(a.shape, a.dtype)
a[:] = [1, 2, 3]
print(a)
try:
    bool(np.array([1, 2]))
except ValueError as error:
    print(error)
print(np.array([]).sum(), np.array([]).dtype)
```

```text
(3,) float64
[1. 2. 3.]
The truth value of an array with more than one element is ambiguous. Use a.any() or a.all()
0.0 float64
```

- `empty` does not zero the memory: before writing it contains anything, sometimes zeros, which hides the error in tests.
- An array has no common true or false: `any()` or `all()` is needed.
- The sum of an empty array is zero, its type is `float64`. But `max` of an empty array raises an error.

## Interview questions

<details>
<summary>Why is NumPy faster than a loop over a list?</summary>


Values of one type lie in a row without separate objects. The loop runs in compiled code: there is no type check and no object creation at every step, and the processor cache and SIMD instructions work.


</details>

<details>
<summary>Is an array always faster than a list?</summary>


No. Every NumPy call has a constant overhead, so on a few elements a list is no worse. Reading an array one element at a time in a Python loop is slower than reading a list: a scalar is created every time.


</details>

<details>
<summary>How does `np.array` differ from `np.asarray`?</summary>


The first copies by default, the second returns the same object if the type fits.


</details>

<details>
<summary>What changed in `copy=False` in NumPy 2?</summary>


It used to mean "copy if needed", now it means "never copy", otherwise `ValueError`. The previous behavior is `copy=None` or `asarray`.


</details>

<details>
<summary>How does `arange` differ from `linspace`?</summary>


In the first the step is given and the right boundary is excluded, in the second the number of points is given and the boundary is included. For fractions `linspace` is more reliable.


</details>

<details>
<summary>`shape` is `(5,)` and `(5, 1)`: what is the difference?</summary>


The first array is one-dimensional, the second is a table of five rows and one column. They combine with other arrays differently: that is the topic of broadcasting.


</details>

<details>
<summary>What is `dtype=object`?</summary>


An array of references to Python objects. Operations call the methods of the objects one by one: the speed and the memory are those of a list.


</details>

<details>
<summary>Why does `json.dumps` fail on a value from an array?</summary>


`np.int64` does not inherit from `int`. `item()` and `tolist()` help.


</details>

<details>
<summary>How to collect an array of unknown length efficiently?</summary>


Accumulate a list, or a list of pieces, and call `np.array` or `np.concatenate` once.


</details>

<details>
<summary>When is `np.empty` appropriate?</summary>


When the whole array is overwritten at once and the time of zeroing is noticeable. Otherwise use `zeros`.


</details>

## Code review checklist

- There is no `np.append` or `np.concatenate` inside a loop.
- Fractional scales are built with `linspace`.
- The type is explicit where the data comes from outside.
- `empty` is filled completely before it is read.
- Public functions start with `asarray` and do not change the input without a warning.
- On the boundary with JSON and a database values are converted with `item()` or `tolist()`.

## Related materials

- [NumPy in one module (pandas)](../../../pandas/modules/01-numpy-arrays/overview.en.md)
- [Python types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- [Arrays and linked lists](../../../algorithms/modules/02-arrays-and-linked-lists/overview.en.md)
- [Memory hierarchy and caches](../../../computer-architecture/modules/05-memory-hierarchy/overview.en.md)

## Sources

- [Array creation routines](https://numpy.org/doc/stable/reference/routines.array-creation.html)
- [The N-dimensional array](https://numpy.org/doc/stable/reference/arrays.ndarray.html)
- [Scalars](https://numpy.org/doc/stable/reference/arrays.scalars.html)
- [NumPy 2.0 migration guide](https://numpy.org/doc/stable/numpy_2_0_migration_guide.html)
