---
title: "05 · Shapes and joining"
lang: en
track: numpy
kind: module
doc: overview
slug: 05-reshaping
part: 2
levels: [1, 2, 3, 4]
tags: [numpy, reshape, transpose, concatenate, split]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 05 · Shapes and joining

🌐 [Русский](overview.ru.md) · **English**

> The same numbers can be read as a row of days or as a table of weeks. `reshape` changes the layout, `transpose` the order of axes, `concatenate` joins.

## In brief

The module is about rebuilding arrays: lay a row out by weeks, swap rows and columns, add totals, split into parts.

## Key ideas

- `reshape` keeps the order of the numbers and their count, only the sizes change.
- `-1` in one of the sizes is computed automatically.
- Transposition rearranges the axes; `reshape` with the same sizes gives something else.
- `concatenate` extends an existing axis, `stack` adds a new one.
- `reshape` and `transpose` usually do not copy the data.

## Minimal example

```python
import numpy as np

log = np.arange(1, 15)               # 14 days in a row
weeks = log.reshape(2, 7)            # 2 weeks x 7 days
print(weeks)
print("by week:", weeks.sum(axis=1), "by weekday:", weeks.sum(axis=0))
```

```text
[[ 1  2  3  4  5  6  7]
 [ 8  9 10 11 12 13 14]]
by week: [28 77] by weekday: [ 9 11 13 15 17 19 21]
```

## When to use it and when not

| Task | Tool |
|---|---|
| a row into a table of periods | `reshape` |
| rows ↔ columns | `.T`, `transpose` |
| join files or weeks | `concatenate`, once |
| a pivot table by keys | [pandas](../../../pandas/modules/07-joins-and-reshaping/overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `reshape`, transposition, joining and splitting |
| [2. Advanced](advanced.en.md) | totals by week, axis order, `stack` versus `concatenate`, sliding windows |
| [3. Expert](expert.en.md) | when `reshape` copies, C and F order, reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn numpy 05-reshaping level 5` |
| 6. Tests | not created yet — `/learn numpy 05-reshaping level 6` |

## Related materials

- [04 · Broadcasting](../04-broadcasting/overview.en.md)
- [Joins and reshaping in pandas](../../../pandas/modules/07-joins-and-reshaping/overview.en.md)
- [Time series in pandas](../../../pandas/modules/08-time-series/overview.en.md)
