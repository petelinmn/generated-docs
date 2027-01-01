---
title: "Exercises: 04 · Broadcasting"
lang: en
track: numpy
kind: module
doc: exercises
slug: 04-broadcasting
part: 1
tags: [numpy, broadcasting, shape, newaxis]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Exercises: 04 · Broadcasting

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Shares

**Task:** for a products × days table compute the share of every day in the sales of a product and the share of every product in the sales of a day. On one of the days there were no sales at all.

<details>
<summary>Hint</summary>


Rows need `keepdims=True`, columns do not. Replace a zero denominator with one.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

sales = np.array([[3, 5, 0, 2], [1, 4, 0, 5], [7, 2, 0, 1]])
by_product = sales / sales.sum(axis=1, keepdims=True)
by_day = sales / np.maximum(sales.sum(axis=0), 1)
print(by_product)
print(by_day.round(2))
```

```text
[[0.3 0.5 0.  0.2]
 [0.1 0.4 0.  0.5]
 [0.7 0.2 0.  0.1]]
[[0.27 0.45 0.   0.25]
 [0.09 0.36 0.   0.62]
 [0.64 0.18 0.   0.12]]
```

`np.maximum(..., 1)` is safe because with a zero sum the numerator is zero too.


</details>

## 2. A multiplication table

**Task:** get a 5×5 multiplication table without loops.

<details>
<summary>Hint</summary>


A column by a row.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

product, day = np.arange(1, 6), np.arange(1, 6)
print(product[:, None] * day)
```

```text
[[ 1  2  3  4  5]
 [ 2  4  6  8 10]
 [ 3  6  9 12 15]
 [ 4  8 12 16 20]
 [ 5 10 15 20 25]]
```


</details>

## 3. Protection from a mixed-up shape

**Task:** write a function that multiplies the rows of a table by values and rejects everything except the shape "one number per row", even if NumPy could combine it.

<details>
<summary>Hint</summary>


Compare `column.shape` with `(table.shape[0],)`.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

def check_column(table, column):
    table, column = np.asarray(table), np.asarray(column)
    if column.shape != (table.shape[0],):
        raise ValueError(f"expected one value per row: {(table.shape[0],)}, got {column.shape}")
    return table * column[:, None]

sales = np.ones((3, 3), dtype=np.int64)
print(check_column(sales, [1, 2, 3]))
try:
    check_column(sales, [[1], [2], [3]])
except ValueError as error:
    print(error)
```

```text
[[1 1 1]
 [2 2 2]
 [3 3 3]]
expected one value per row: (3,), got (3, 1)
```


</details>

## 4. A color image

**Task:** an image is a "height × width × 3 channels" array. Amplify the channels by 1.1, 1.0 and 0.5, but only where the "height × width" mask is true.

<details>
<summary>Hint</summary>


The mask lacks the last axis: `mask[..., None]`.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

image = np.array([[[200, 100, 50], [10, 20, 30]]], dtype=np.float64)   # height x width x channels
gain = np.array([1.1, 1.0, 0.5])
mask = np.array([[True, False]])
result = np.where(mask[..., None], image * gain, image)
print(result.round(1))
```

```text
[[[220. 100.  25.]
  [ 10.  20.  30.]]]
```


</details>
