---
title: "11 · Performance"
lang: en
track: numpy
kind: module
doc: overview
slug: 11-performance
part: 3
levels: [1, 2, 3, 4]
tags: [numpy, performance, vectorization, profiling, numba]
versions: "NumPy 2.6; Numba 0.68 (NumPy 2.5); Python 3.13"
status: draft
updated: 2027-01-01
---

# 11 · Performance

🌐 [Русский](overview.ru.md) · **English**

> Fast NumPy code is few calls for many numbers. First a measurement, then a change.

## In brief

The module is about finding a slow place and speeding it up: remove a Python loop, do not breed temporary arrays, process in chunks, and compile an unavoidable loop.

## Key ideas

- A loop over the elements of an array is slower than a loop over a list and much slower than an array operation.
- Time is measured, not guessed.
- Every action in a formula creates a temporary array.
- A large intermediate table is split into chunks.
- If a step depends on the previous one, Numba helps.

## Minimal example

```python
import numpy as np

count = np.array([3, 5, 2])
price = np.array([250.0, 90.0, 400.0])

total = 0.0
for i in range(len(count)):                        # slow: a Python step per element
    total += count[i] * price[i]
print(total, count @ price)                        # fast: one call for the whole array
```

```text
2000.0 2000.0
```

## When to use it and when not

| Situation | What to do |
|---|---|
| the calculation takes milliseconds and is called rarely | nothing |
| a loop over a million elements | an array operation |
| a loop that depends on the previous step | Numba, Cython |
| memory runs out | processing in chunks |
| hours of matrix calculations | a GPU: CuPy, PyTorch, JAX |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | measuring, loops and array operations, choosing a function |
| [2. Advanced](advanced.en.md) | temporary arrays, `out=`, processing in chunks, techniques without loops |
| [3. Expert](expert.en.md) | Numba, profiling, threads, code review examples, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn numpy 11-performance level 5` |
| 6. Tests | not created yet — `/learn numpy 11-performance level 6` |

## Related materials

- [03 · Functions and aggregates](../03-ufuncs-and-aggregation/overview.en.md)
- [10 · How an array is built](../10-memory-model/overview.en.md)
- [pandas performance](../../../pandas/modules/10-performance-and-memory/overview.en.md)
- [Python performance](../../../python/modules/18-performance/overview.en.md)
