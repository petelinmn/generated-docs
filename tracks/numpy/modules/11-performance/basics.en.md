---
title: "11 · Performance: basics"
lang: en
track: numpy
kind: module
doc: basics
slug: 11-performance
part: 3
tags: [numpy, performance, vectorization, profiling, numba]
versions: "NumPy 2.6; Numba 0.68 (NumPy 2.5); Python 3.13"
status: draft
updated: 2027-01-01
---

# 11 · Performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [element-wise functions](../03-ufuncs-and-aggregation/overview.en.md), [how an array is built](../10-memory-model/overview.en.md) · **Time:** ~1 h

## What this module is about

A report on a million sales takes a minute although "everything is in NumPy". The cause is usually the same: there is an array, but it is walked one number at a time. After the module the reader can:

- measure the time of a fragment;
- replace a loop with an array operation;
- understand when speeding up is not needed.

## The model: one trip instead of a million

Every call from Python to NumPy is a trip to a warehouse. The road takes the same time for one box and for a full truck. The loop `for i in range(n)` with `count[i]` is a million trips for one box. The expression `count * price` is one trip, and a fast compiled loop works inside the warehouse.

```mermaid
flowchart LR
  subgraph A["a Python loop"]
    direction LR
    P1["i = 0"] --> N1["NumPy"] --> P2["i = 1"] --> N2["NumPy"] --> P3["…"]
  end
  subgraph B["an array operation"]
    direction LR
    Q["one call"] --> C["a loop inside NumPy<br/>1,000,000 numbers"]
  end
```

Replacing an element-wise loop with an operation on the whole array is called **vectorization**.

## Measure first

```python
from timeit import repeat

import numpy as np

rng = np.random.default_rng(1)
count = rng.integers(1, 5, size=1_000_000)
price = rng.random(1_000_000) * 100

def loop():
    total = 0.0
    for i in range(len(count)):
        total += count[i] * price[i]
    return total

def array():
    return (count * price).sum()

def best(function, runs):
    return min(repeat(function, number=1, repeat=runs)) * 1000

print(f"loop  {best(loop, 3):6.0f} ms")
print(f"array {best(array, 20):6.1f} ms")
print(np.isclose(loop(), array()))
```

```text
loop     374 ms
array    3.8 ms
True
```

- `repeat` runs the function several times. The smallest time is taken: the other measurements are spoiled by other programs.
- The difference is about a hundred times. The exact numbers will differ on another computer, the order of magnitude will remain.
- The last line checks that the fast version computes the same. The order of addition differs, so `isclose` is needed.

In Jupyter the command `%timeit array()` does the same.

## A loop with a condition

A condition inside a loop is also expressed with an array, through `np.where` or a mask.

```python
import numpy as np

count = np.array([3, 12, 7, 25])
price = np.array([250.0, 90.0, 400.0, 10.0])

slow = []
for c, p in zip(count, price):
    slow.append(c * p * 0.9 if c >= 10 else c * p)

discount = np.where(count >= 10, 0.9, 1.0)
print(np.array(slow), count * price * discount)
```

```text
[ 750.  972. 2800.  225.] [ 750.  972. 2800.  225.]
```

A useful technique: first compute a row of multipliers, then apply it. The formula stays readable, and there may be several conditions (`np.select`).

## Small arrays

```python
from timeit import timeit

import numpy as np

numbers = [1.0, 2.0, 3.0]
array = np.array(numbers)
as_list = timeit(lambda: sum(numbers), number=100_000)
as_array = timeit(lambda: array.sum(), number=100_000)
print("for 3 numbers the list is faster:", as_list < as_array)
```

```text
for 3 numbers the list is faster: True
```

For three numbers the road to the warehouse costs more than the work itself. NumPy wins from about hundreds of elements. A function called a million times with a couple of numbers is faster in plain Python.

## When to use it

**Suitable:** the same actions on large sets of numbers, a calculation that is repeated often.

**Not suitable, take something else:**

- the time goes to the network, the disk or the database → those have to be sped up;
- every step depends on the previous one → Numba ([expert](expert.en.md));
- grouping and joining tables → [pandas, Polars](../../../pandas/modules/10-performance-and-memory/overview.en.md).

| Way | Speedup | Price |
|---|---|---|
| an array operation | tens and hundreds of times | almost none |
| Numba | as in C | a dependency, compilation time |
| Cython, C | as in C | a separate build |
| a GPU | depends on the task | hardware, copying data |

## Try it yourself

<details>
<summary>In `loop` replace the arrays with lists (`count.tolist()`). Will it be faster or slower?</summary>


Several times faster: `count[i]` of an array creates a new NumPy object, and a list returns a ready Python object. The array operation is still much faster.


</details>

<details>
<summary>Replace `(count * price).sum()` with `count @ price`. What changes?</summary>


The answer is the same, no temporary array is created, the time is slightly smaller.


</details>

<details>
<summary>What happens if the built-in `sum(array)` is called instead of `array.sum()`?</summary>


The answer is right, but this is a Python loop again, tens of times slower.


</details>

## Beginner mistakes

- ❌ Speeding up at random → ✅ measure first.
- ❌ `for` over the elements of an array → ✅ an array operation.
- ❌ `np.append` in a loop → ✅ a list and one `np.array` at the end, or `np.empty` of the needed size.
- ❌ `np.vectorize` for speed → ✅ it is the same Python loop, only written more conveniently.

## Summary

- It is not the addition that is slow but the passage between Python and NumPy.
- Conditions and sums are expressed by array operations.
- A measurement is made several times, and the answer is checked.

**Next:** how to pass an array to other libraries without losing time, in [module 12](../12-interop/overview.en.md).

## Related materials

- [03 · Functions and aggregates](../03-ufuncs-and-aggregation/overview.en.md)
- [10 · How an array is built](../10-memory-model/overview.en.md)
- [pandas performance](../../../pandas/modules/10-performance-and-memory/overview.en.md)
- [Python performance](../../../python/modules/18-performance/overview.en.md)

## Sources

- [timeit](https://docs.python.org/3/library/timeit.html)
- [What is NumPy? Why is NumPy fast?](https://numpy.org/doc/stable/user/whatisnumpy.html)
- [numpy.vectorize](https://numpy.org/doc/stable/reference/generated/numpy.vectorize.html)
