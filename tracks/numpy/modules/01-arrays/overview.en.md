---
title: "01 · Arrays"
lang: en
track: numpy
kind: module
doc: overview
slug: 01-arrays
part: 1
levels: [1, 2, 3, 4]
tags: [numpy, arrays, dtype, shape, vectorization]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 01 · Arrays

🌐 [Русский](overview.ru.md) · **English**

> A NumPy array is a grid of values of one type. Instead of a loop over the elements you write one operation on the whole array.

## In brief

The module introduces `ndarray`: how to create an array, what its shape and type mean, how it differs from a Python list and when it wins.

## Key ideas

- All elements of an array have one type (`dtype`), and the sizes (`shape`) are set at creation.
- Operations apply to every element: `sold * 250` multiplies all the sales at once.
- An array takes less memory than a list and computes faster.
- An array does not grow: `append` creates a new one every time.
- Assignment converts the value to the type of the array: the fraction is lost in an integer array.

## Minimal example

```python
import numpy as np

sold = np.array([3, 5, 0, 2, 4, 9, 7])
price = 250

revenue = sold * price
print(revenue)
print("total:", revenue.sum(), "best day:", revenue.argmax())
```

```text
[ 750 1250    0  500 1000 2250 1750]
total: 7500 best day: 5
```

## When to use it and when not

| Task | Tool |
|---|---|
| many numbers of one type, computations over all of them | NumPy |
| a table with different column types and labels | [pandas](../../../pandas/modules/02-series-and-dataframe/overview.en.md) |
| a collection that grows and changes | a Python list |
| a dozen numbers without computations | a Python list |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | what an array is, creation, shape and type, difference from a list |
| [2. Advanced](advanced.en.md) | choosing a creation function, `arange` and `linspace`, memory, printing |
| [3. Expert](expert.en.md) | reference of creation and attributes, `asarray` and `copy`, scalars, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn numpy 01-arrays level 5` |
| 6. Tests | not created yet — `/learn numpy 01-arrays level 6` |

## Related materials

- [NumPy in one module (pandas)](../../../pandas/modules/01-numpy-arrays/overview.en.md)
- [Python types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- [Arrays and linked lists](../../../algorithms/modules/02-arrays-and-linked-lists/overview.en.md)
- [Memory hierarchy and caches](../../../computer-architecture/modules/05-memory-hierarchy/overview.en.md)
