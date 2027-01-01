---
title: "Exercises: 05 · Shapes and joining"
lang: en
track: numpy
kind: module
doc: exercises
slug: 05-reshaping
part: 2
tags: [numpy, reshape, transpose, concatenate, split]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Exercises: 05 · Shapes and joining

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Hourly data

**Task:** a row of 48 hourly values. Get the sums by day and the means by six-hour intervals.

<details>
<summary>Hint</summary>


Lay it out by 24 and by 6.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

hours = np.arange(48)                # two days of hourly data
day = hours.reshape(-1, 24)
print(day.shape, day.sum(axis=1))
print(hours.reshape(-1, 6).mean(axis=1))
```

```text
(2, 24) [276 852]
[ 2.5  8.5 14.5 20.5 26.5 32.5 38.5 44.5]
```


</details>

## 2. Totals next to the data

**Task:** add to a table of products a row "total by day" and a column "total by product", including the grand total in the corner.

<details>
<summary>Hint</summary>


First the row with `vstack`, then the column over the extended table.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

sales = np.array([[3, 5], [1, 0], [7, 2]])
with_days = np.vstack([sales, sales.sum(axis=0)])
with_total = np.column_stack([with_days, with_days.sum(axis=1)])
print(with_total)
```

```text
[[ 3  5  8]
 [ 1  0  1]
 [ 7  2  9]
 [11  7 18]]
```


</details>

## 3. Shrinking an image

**Task:** replace every `size × size` block with its mean.

<details>
<summary>Hint</summary>


Lay every axis out as two: `(h/size, size, w/size, size)`.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

def blocks_mean(image, size):
    h, w = image.shape
    if h % size or w % size:
        raise ValueError("the size must divide both sides")
    return image.reshape(h // size, size, w // size, size).mean(axis=(1, 3))

image = np.arange(16).reshape(4, 4)
print(image)
print(blocks_mean(image, 2))
```

```text
[[ 0  1  2  3]
 [ 4  5  6  7]
 [ 8  9 10 11]
 [12 13 14 15]]
[[ 2.5  4.5]
 [10.5 12.5]]
```

The mean is taken along the two "inner" axes.


</details>

## 4. Batches

**Task:** split the data into batches of 4 elements; the last one may be shorter.

<details>
<summary>Hint</summary>


`np.split` accepts a list of boundaries.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

def batches(data, size):
    return np.split(data, range(size, len(data), size))

for part in batches(np.arange(10), 4):
    print(part)
```

```text
[0 1 2 3]
[4 5 6 7]
[8 9]
```


</details>
