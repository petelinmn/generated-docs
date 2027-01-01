---
title: "11 · Performance: expert"
lang: en
track: numpy
kind: module
doc: expert
slug: 11-performance
part: 3
tags: [numpy, performance, vectorization, profiling, numba]
versions: "NumPy 2.6; Numba 0.68 (NumPy 2.5); Python 3.13"
status: draft
updated: 2027-01-01
---

# 11 · Performance: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1.5 h

## Where the time goes

```python
import cProfile
import pstats

import numpy as np

def load():
    return np.random.default_rng(1).random(2_000_000)

def slow_part(values):
    return sum(v for v in values if v > 0.5)

def report():
    return slow_part(load())

profile = cProfile.Profile()
profile.runcall(report)
stats = pstats.Stats(profile).get_stats_profile().func_profiles
share = stats["slow_part"].cumtime / stats["report"].cumtime
print("share of slow_part is above 80%:", share > 0.8)
```

```text
share of slow_part is above 80%: True
```

`cProfile` shows functions, `line_profiler` shows lines, `tracemalloc` and `memray` show memory, `py-spy` attaches to a running process. The order of work: a profile → one change → a measurement → a check of the answer.

What the time of a NumPy operation consists of: the constant part of the call (hundreds of nanoseconds), the pass over memory, the calculation itself. For simple operations on large arrays the limit is the speed of memory, so a second core helps little, and reducing the number of passes helps noticeably.

## Numba: a compiled loop

In exponential smoothing every step uses the previous result, and it cannot be expressed by an array operation.

```python
from time import perf_counter

import numpy as np
from numba import njit

def smooth(values, weight):
    result = np.empty_like(values)
    result[0] = values[0]
    for i in range(1, len(values)):                # each step needs the previous result
        result[i] = weight * values[i] + (1 - weight) * result[i - 1]
    return result

fast = njit(smooth)
values = np.random.default_rng(1).random(1_000_000)
times = {}
for name, function in [("python", smooth), ("first call", fast), ("second call", fast)]:
    start = perf_counter()
    result = function(values, 0.1)
    times[name] = perf_counter() - start
print("faster at least 20 times:", times["python"] > 20 * times["second call"])
print("the first call includes compilation:", times["first call"] > 5 * times["second call"])
print(np.allclose(smooth(values[:1000], 0.1), fast(values[:1000], 0.1)))
```

```text
faster at least 20 times: True
the first call includes compilation: True
True
```

`njit` translates a Python function into machine code at the first call, for the types of the arguments. Then the compiled version works; `cache=True` saves it to disk. Numbers, arrays and a part of NumPy functions are supported, but not pandas and not arbitrary objects. Numba lags behind NumPy: 0.68 works with NumPy no newer than 2.5, so the example was run in a separate environment.

```python
import numpy as np
from numba import njit, prange

@njit(parallel=True)
def row_norms(table):
    result = np.empty(len(table))
    for i in prange(len(table)):                   # rows are independent
        total = 0.0
        for value in table[i]:
            total += value * value
        result[i] = np.sqrt(total)
    return result

table = np.random.default_rng(1).random((1000, 50))
print(np.allclose(row_norms(table), np.linalg.norm(table, axis=1)))
```

```text
True
```

`prange` hands independent steps out to threads. If the steps depend on each other, the result will be wrong without a warning.

| Tool | When |
|---|---|
| `numexpr` | long formulas over large arrays |
| Numba | loops with dependencies, many conditions |
| Cython, pybind11, Rust (PyO3) | a library for others, your own data structures |
| `scipy.signal`, `scipy.ndimage` | ready filters: smoothing already exists in `lfilter` |
| CuPy, JAX, PyTorch | a GPU, automatic derivatives |

## Threads

```python
from concurrent.futures import ThreadPoolExecutor

import numpy as np

data = np.random.default_rng(1).random(4_000_000)
parts = np.array_split(data, 4)
with ThreadPoolExecutor(4) as pool:
    total = sum(pool.map(lambda part: np.sqrt(part).sum(), parts))
print(np.isclose(total, np.sqrt(data).sum()))
```

```text
True
```

During long operations NumPy releases the GIL, so threads really work in parallel and do not copy the data. There is a gain where the processor computes (`sqrt`, `exp`, the random generator), and it is small where memory is the limit. Matrix products are already [multithreaded](../08-linear-algebra/overview.en.md): threads on top of them only interfere.

## Gotchas

```python
from timeit import repeat

import numpy as np

x = np.random.default_rng(1).random(1_000_000)
def best(function):
    return min(repeat(function, number=1, repeat=7))

print("x**3 is slower than x*x*x:", best(lambda: x**3) > best(lambda: x * x * x))
vectorized = np.vectorize(lambda v: v * 2)
print("vectorize is slower at least 20 times:", best(lambda: vectorized(x)) > 20 * best(lambda: x * 2))
print("builtin sum is slower at least 20 times:", best(lambda: sum(x)) > 20 * best(lambda: x.sum()))

counts = np.zeros(3, dtype=np.int64)
counts[[0, 0, 2]] += 1                             # a repeated index is counted once
print(counts, np.bincount([0, 0, 2], minlength=3))
```

```text
x**3 is slower than x*x*x: True
vectorize is slower at least 20 times: True
builtin sum is slower at least 20 times: True
[1 0 1] [2 0 1]
```

- NumPy reduces the power 2 to a multiplication, and the power 3 is already the general `pow`.
- `np.vectorize` calls a Python function for every element.
- A repeated index in `+=` works once.

## Code review examples

### Revenue by product

```python
import numpy as np

def revenue_by_product(product, count, price):
    result = np.array([])
    for p in np.unique(product):
        total = 0
        for i in range(len(product)):
            if product[i] == p:
                total = total + count[i] * price[i]
        result = np.append(result, total)
    return result

product = np.array([10, 20, 10, 30])
print(revenue_by_product(product, np.array([1, 2, 3, 4]), np.array([5.0, 6.0, 7.0, 8.0])))
```

```text
[26. 12. 32.]
```

The reviewer's comments:

- **Important.** All the sales are walked again for every product: with 1000 products and a million rows this is a billion Python steps.
- **Important.** `np.append` copies the array at every step.
- **Medium.** Sums are returned without the product ids: the caller has to guess the order.

```python
import numpy as np

def revenue_by_product(product, count, price):
    """Return the product ids and the revenue of each."""
    ids, position = np.unique(product, return_inverse=True)
    return ids, np.bincount(position, weights=count * price)

product = np.array([10, 20, 10, 30])
print(revenue_by_product(product, np.array([1, 2, 3, 4]), np.array([5.0, 6.0, 7.0, 8.0])))
```

```text
(array([10, 20, 30]), array([26., 12., 32.]))
```

`return_inverse` turns the ids into positions 0…k−1, and `bincount` adds up in one pass.

### Normalizing a table

```python
import numpy as np

def normalize(table):
    for j in range(table.shape[1]):
        table[:, j] -= table[:, j].mean()
        table[:, j] /= table[:, j].std()
    return table

sales = np.array([[1.0, 5.0], [3.0, 5.0]])
with np.errstate(invalid="ignore"):
    print(normalize(sales).tolist())
print(sales.tolist())
```

```text
[[-1.0, nan], [1.0, nan]]
[[-1.0, nan], [1.0, nan]]
```

The reviewer's comments:

- **Critical.** The function changes the table of the calling code: the second line of the output is no longer the original sales.
- **Critical.** A constant column is divided by zero and turns into `nan`.
- **Important.** For an integer array `-=` with a fractional mean gives `UFuncTypeError`.
- **Minor.** The loop over columns is not needed: there is `axis=0`.

```python
import numpy as np

def normalize(table):
    """Return a new table: zero mean and unit deviation in each column."""
    table = np.asarray(table, dtype=np.float64)
    centered = table - table.mean(axis=0)
    spread = table.std(axis=0)
    spread[spread == 0] = 1.0                      # a constant column becomes zeros
    return centered / spread

sales = np.array([[1, 5], [3, 5]])
print(normalize(sales).tolist(), sales.tolist())
```

```text
[[-1.0, 0.0], [1.0, 0.0]] [[1, 5], [3, 5]]
```

## Interview questions

<details>
<summary>Why are NumPy operations faster than a Python loop?</summary>


One call for the whole array, a compiled loop, the numbers lie in a row, vector instructions of the processor are used.


</details>

<details>
<summary>Why is a loop over an array slower than a loop over a list?</summary>


Every access `a[i]` creates a NumPy scalar object.


</details>

<details>
<summary>Does `np.vectorize` speed things up?</summary>


No, it is a convenient wrapper over a Python loop.


</details>

<details>
<summary>How to reduce memory when computing a long formula?</summary>


In-place operations, `out=`, processing in blocks, `numexpr`, a narrow type.


</details>

<details>
<summary>When is NumPy slower than pure Python?</summary>


On very small arrays: the constant cost of a call exceeds the work itself.


</details>

<details>
<summary>What to do with a loop where a step depends on the previous one?</summary>


Check whether there is a ready accumulating function (`cumsum`, `lfilter`), otherwise Numba or Cython.


</details>

<details>
<summary>Do threads help to speed NumPy up?</summary>


Yes, for computationally heavy ufuncs: the GIL is released. For simple operations the limit is memory.


</details>

<details>
<summary>How to group and sum without pandas?</summary>


`np.unique(..., return_inverse=True)` and `np.bincount(..., weights=...)`.


</details>

<details>
<summary>Why is the first call of a Numba function slow?</summary>


It includes compilation. In measurements the first call is discarded.


</details>

<details>
<summary>Why is processing in chunks sometimes faster than the whole?</summary>


The intermediate block fits in the cache, and there is no allocation of giant memory.


</details>

## Code review checklist

- There is a measurement or a profile confirming that the place is hot.
- There are no loops over elements, `np.append` in a loop or `np.vectorize` in hot code.
- The size of intermediate arrays is estimated for the working data.
- The optimization is checked by a test against the simple version.
- Functions with in-place operations do not spoil the arguments.
- `prange` is used only for independent steps.
- A complicated technique is explained by a comment.

## Related materials

- [03 · Functions and aggregates](../03-ufuncs-and-aggregation/overview.en.md)
- [10 · How an array is built](../10-memory-model/overview.en.md)
- [pandas performance](../../../pandas/modules/10-performance-and-memory/overview.en.md)
- [Python performance](../../../python/modules/18-performance/overview.en.md)

## Sources

- [Numba: A 5 minute guide](https://numba.readthedocs.io/en/stable/user/5minguide.html)
- [Numba: Automatic parallelization](https://numba.readthedocs.io/en/stable/user/parallel.html)
- [NumPy: Thread safety](https://numpy.org/doc/stable/reference/thread_safety.html)
- [The Python profilers](https://docs.python.org/3/library/profile.html)
