---
title: "03 · Operations and aggregates: basics"
lang: en
track: numpy
kind: module
doc: basics
slug: 03-ufuncs-and-aggregation
part: 1
tags: [numpy, ufunc, aggregation, axis, nan]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 03 · Operations and aggregates: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [arrays](../01-arrays/overview.en.md), [indexing](../02-indexing/overview.en.md) · **Time:** ~1 h

## What this module is about

The sales table is created, and the needed parts are taken out of it. Now it is used for computations: the deviation from the plan, the weekly revenue, the average by day, the best product. After the module the reader can:

- perform element-wise computations on one and two arrays;
- get totals for the whole table, by rows and by columns;
- not lose the result because of gaps and division by zero.

## The model: two kinds of computation

An **element-wise computation** is like a formula stretched over a whole spreadsheet column: as many cells as there were, so many remain. Functions that work this way are called **universal functions** (ufunc): `np.sqrt`, `np.abs`, and also the signs `+`, `*`, `>`.

An **aggregate** is like the "Total" line: many numbers fold into one.

```mermaid
flowchart LR
  A["[3 5 0 2]"] -->|"ufunc: × 250"| B["[750 1250 0 500]"]
  B -->|"aggregate: sum"| C["2500"]
```

## Element-wise operations

The plan and the fact of sales of four products:

```python
import numpy as np

plan = np.array([4, 5, 2, 8])
fact = np.array([3, 5, 4, 2])

print(fact - plan, fact / plan)
print(fact > plan)
print(np.maximum(plan, fact), np.abs(fact - plan))
print(np.sqrt(np.array([1, 4, 9])), np.round(np.array([2.345, 7.891]), 1))
```

```text
[-1  0  2 -6] [0.75 1.   2.   0.25]
[False False  True False]
[4 5 4 8] [1 0 2 6]
[1. 2. 3.] [2.3 7.9]
```

- `fact - plan` subtracts in pairs: the first from the first, the second from the second.
- `/` always gives fractional numbers, even if everything divides evenly.
- `np.maximum(a, b)` chooses the larger one **in every pair**. Do not confuse it with `np.max(a)`, the largest number of one array.

## Totals over the whole array

```python
import numpy as np

sold = np.array([3, 5, 0, 2, 4, 9, 7])
print(sold.sum(), sold.mean().round(2), sold.min(), sold.max())
print(sold.argmax(), np.median(sold), sold.std().round(2))
print((sold == 0).any(), (sold >= 0).all())
```

```text
30 4.29 0 9
5 4.0 2.81
True True
```

- `mean` is the average, `median` is the value in the middle of the sorted row: one unusually good day hardly affects it.
- `std` is the standard deviation: how much the days differ from the average.
- `argmax` returned 5, the number of the day with the maximum 9.
- `any` and `all` answer "at least one" and "all".

## Totals along axes

For a table one often needs not a single total but one for every day or product. The axis is given by the `axis` parameter:

```python
import numpy as np

sales = np.array([
    [3, 5, 0, 2],
    [1, 0, 4, 6],
    [7, 2, 2, 1],
])
print("axis=0:", sales.sum(axis=0))    # down the products: one number per day
print("axis=1:", sales.sum(axis=1))    # along the days: one number per product
print("best day of each product:", sales.argmax(axis=1))
```

```text
axis=0: [11  7  6  9]
axis=1: [10 11 12]
best day of each product: [1 3 0]
```

The way to remember it: `axis` names the axis that **disappears**. The table has the shape `(3, 4)`: 3 products, 4 days.

| Call | What disappears | Shape of the total | Meaning |
|---|---|---|---|
| `sum(axis=0)` | products | `(4,)` | sales of every day |
| `sum(axis=1)` | days | `(3,)` | sales of every product |
| `sum()` | both axes | a number | everything together |

## Gaps

A sensor did not send its reading: in a fractional array this place holds `np.nan` (not a number). Any computation with it gives `nan`:

```python
import numpy as np

temperature = np.array([21.5, np.nan, 19.0, 22.5])
print(temperature.mean(), np.nanmean(temperature))
print(np.isnan(temperature), np.isnan(temperature).sum())
print(np.nan == np.nan)
print(temperature[~np.isnan(temperature)])
```

```text
nan 21.0
[False  True False False] 1
False
[21.5 19.  22.5]
```

- The ordinary mean became `nan`. This is useful: the gap did not go unnoticed.
- `nanmean` computes the mean over the known values. There are also `nansum`, `nanmax`, `nanmedian`.
- `nan` is not equal even to itself, so gaps are found with the `np.isnan` function, not by comparison.

`nan` cannot be stored in an integer array: only fractional types have the "not a number" value.

## Division by zero

The average receipt is the revenue per order. On a day without orders there is nothing to divide by:

```python
import numpy as np

revenue = np.array([500.0, 0.0, 900.0])
orders = np.array([2, 0, 3])

average = np.divide(revenue, orders, out=np.zeros_like(revenue), where=orders > 0)
print(average)
with np.errstate(divide="ignore", invalid="ignore"):
    print(revenue / orders, np.array([1.0]) / np.array([0]))
```

```text
[250.   0. 300.]
[250.  nan 300.] [inf]
```

`np.divide` with the `where` parameter computes only where the condition is true, and the other places keep what was in `out`, the zeros. Plain division would give `nan` for 0/0 and `inf` (infinity) for 1/0, and a warning as well; here `np.errstate` turned it off.

## When to use it

**Suitable:** totals of numeric tables, normalization, comparing the plan with the fact, processing signals and images.

**Not suitable, take something else:**

- totals by a category name → [pandas groupby](../../../pandas/modules/06-groupby/overview.en.md);
- money exact to the cent → integer cents or `Decimal`: fractional numbers store `0.1` approximately;
- totals over data in a database → `SUM … GROUP BY` in [SQL](../../../sql/overview.en.md), so as not to transfer the rows.

| | A Python loop | NumPy | pandas | SQL |
|---|---|---|---|---|
| Total of a column | slow | `sum(axis=0)` | `df.sum()` | `SUM(x)` |
| Total by a category | a dictionary | positions and `bincount` | `groupby` | `GROUP BY` |
| Gaps | by hand | `nan…` functions | skipped automatically | skipped automatically |

## Try it yourself

<details>
<summary>On which days are the average sales of a product above 3? How much does the best day of every product differ from the worst?</summary>


```python
import numpy as np

sales = np.array([[3, 5, 0, 2], [1, 0, 4, 6], [7, 2, 2, 1]])
print(sales.mean(axis=0) > 3)
print(sales.max(axis=1) - sales.min(axis=1))
```

```text
[ True False False False]
[5 6 6]
```

An aggregate returns an array, so the computation can go on at once: compare, subtract.


</details>

<details>
<summary>In the axes example replace `axis=1` with `axis=2`. What happens?</summary>


The error `AxisError: axis 2 is out of bounds for array of dimension 2`: a table has only the axes 0 and 1.


</details>

<details>
<summary>What does `np.array([1, np.nan, 3]).max()` return?</summary>


`nan`. To get `3.0`, use `np.nanmax`.


</details>

## Beginner mistakes

- ❌ `sum(array)` for a table → ✅ `array.sum()`: the built-in Python function adds rows and works slowly.
- ❌ `np.max(a, b)` → ✅ `np.maximum(a, b)`: the second argument of `max` is the axis.
- ❌ `x == np.nan` → ✅ `np.isnan(x)`.
- ❌ `argmax` as the largest value → ✅ it is a position; the value is `a[a.argmax()]` or `a.max()`.
- ❌ Ignoring `RuntimeWarning: divide by zero` → ✅ decide what division by zero means in the task.

## Summary

- Universal functions compute every element, aggregates fold.
- `axis` is the axis that disappears.
- `nan` spreads to the result; the `nan…` functions skip it.
- Division by zero gives `inf` or `nan`, not an exception.

**Next:** in the first example a 3×4 table was multiplied by a 3×1 column although the sizes differ. Why this worked and when it will not is explained in [module 04](../04-broadcasting/overview.en.md).

## Related materials

- [02 · Indexing and slicing](../02-indexing/overview.en.md)
- [Grouping in pandas](../../../pandas/modules/06-groupby/overview.en.md)
- [Data representation, IEEE 754](../../../computer-architecture/modules/01-data-representation/overview.en.md)

## Sources

- [Universal functions basics](https://numpy.org/doc/stable/user/basics.ufuncs.html)
- [Statistics](https://numpy.org/doc/stable/reference/routines.statistics.html)
- [numpy.sum](https://numpy.org/doc/stable/reference/generated/numpy.sum.html)
