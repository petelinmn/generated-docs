---
title: "Exercises: 03 · Operations and aggregates"
lang: en
track: numpy
kind: module
doc: exercises
slug: 03-ufuncs-and-aggregation
part: 1
tags: [numpy, ufunc, aggregation, axis, nan]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Exercises: 03 · Operations and aggregates

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. The weekly report

**Task:** for a 3×7 table print the weekly sales of every product, the average sales by day and the number of the best product on every day.

<details>
<summary>Hint</summary>


Ask yourself which axis must disappear.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

sales = np.array([[3, 5, 0, 2, 4, 9, 7], [1, 0, 4, 6, 2, 3, 8], [7, 2, 2, 1, 0, 5, 5]])
print("week by product:", sales.sum(axis=1))
print("average per day:", sales.mean(axis=0).round(1))
print("best product of each day:", sales.argmax(axis=0))
```

```text
week by product: [30 24 22]
average per day: [3.7 2.3 2.  3.  2.  5.7 6.7]
best product of each day: [2 0 1 1 0 0 1]
```


</details>

## 2. A sensor with gaps

**Task:** count the gaps and the mean of the known values, then fill the gaps with this mean.

<details>
<summary>Hint</summary>


`isnan`, `nanmean`, `where`.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

t = np.array([21.5, np.nan, 19.0, np.nan, 22.5])
print(np.isnan(t).sum(), np.nanmean(t))
print(np.where(np.isnan(t), np.nanmean(t), t))
```

```text
2 21.0
[21.5 21.  19.  21.  22.5]
```


</details>

## 3. Conversion

**Task:** write `conversion(orders, visits)`: the share of orders in visits, and `nan` where there were no visits. There must be no warnings.

<details>
<summary>Hint</summary>


`np.divide` with `where` and an `out` filled with `nan`.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

def conversion(orders, visits):
    orders = np.asarray(orders, dtype=np.float64)
    visits = np.asarray(visits, dtype=np.float64)
    result = np.full(np.broadcast_shapes(orders.shape, visits.shape), np.nan)
    return np.divide(orders, visits, out=result, where=visits > 0)

print(conversion([5, 0, 3], [100, 0, 20]))
```

```text
[0.05  nan 0.15]
```

`nan` is more honest than zero: "unknown" does not mix with "nobody bought".


</details>

## 4. The drawdown of a balance

**Task:** for a row of balances find for every day the drop relative to the previous maximum and the day of the largest drop.

<details>
<summary>Hint</summary>


`np.maximum.accumulate`.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

balance = np.array([100, 120, 90, 95, 130, 80])
peak = np.maximum.accumulate(balance)
drop = (peak - balance) / peak
print(peak)
print(drop.round(3), drop.argmax())
```

```text
[100 120 120 120 130 130]
[0.    0.    0.25  0.208 0.    0.385] 5
```


</details>
