---
title: "Exercises: 01 · Arrays"
lang: en
track: numpy
kind: module
doc: exercises
slug: 01-arrays
part: 1
tags: [numpy, arrays, dtype, shape, vectorization]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Exercises: 01 · Arrays

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. The warehouse

**Task:** four products, five warehouses, 10 items in each; the third product has run out everywhere. Create the array and print the shape, the number of elements, the type and the amount of data.

<details>
<summary>Hint</summary>


`np.full` and assignment to a whole row.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

stock = np.full((4, 5), 10)
stock[2] = 0
print(stock)
print(stock.shape, stock.size, stock.dtype, stock.nbytes)
```

```text
[[10 10 10 10 10]
 [10 10 10 10 10]
 [ 0  0  0  0  0]
 [10 10 10 10 10]]
(4, 5) 20 int64 160
```

The type is an integer one because the filler `10` is an integer.


</details>

## 2. Numbers from text

**Task:** the strings `["12", "7", "0", "31"]` came from a file. Get an `int32` array and the sum.

<details>
<summary>Hint</summary>


The type can be given at creation.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

raw = ["12", "7", "0", "31"]
sold = np.array(raw, dtype=np.int32)
print(sold, sold.dtype, sold.sum())
```

```text
[12  7  0 31] int32 50
```

A string such as `"12 pcs"` would raise `ValueError`: the data is checked at once.


</details>

## 3. A time scale

**Task:** the shop is open from 9 to 21. Build points every half an hour, including both boundaries.

<details>
<summary>Hint</summary>


There is one more point than intervals.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

hours = np.linspace(9, 21, 25)
print(hours[:4], hours[-1], hours[1] - hours[0])
```

```text
[ 9.   9.5 10.  10.5] 21.0 0.5
```

12 hours are 24 intervals and 25 points.


</details>

## 4. Ragged rows

**Task:** products have different numbers of days with sales: `[[3, 5, 2], [1], [4, 4]]`. Get a rectangular array of width 4 padded with zeros.

<details>
<summary>Hint</summary>


Create zeros of the needed shape and write the rows to the beginning: `result[i, :len(row)]`.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

def to_matrix(rows, width):
    result = np.zeros((len(rows), width), dtype=np.int64)
    for i, row in enumerate(rows):
        result[i, :len(row)] = row
    return result

print(to_matrix([[3, 5, 2], [1], [4, 4]], width=4))
```

```text
[[3 5 2 0]
 [1 0 0 0]
 [4 4 0 0]]
```

If zero is a real value, gaps are marked differently: `np.nan` in a fractional array.


</details>
