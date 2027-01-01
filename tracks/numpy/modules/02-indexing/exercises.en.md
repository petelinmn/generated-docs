---
title: "Exercises: 02 · Indexing and slicing"
lang: en
track: numpy
kind: module
doc: exercises
slug: 02-indexing
part: 1
tags: [numpy, indexing, slicing, boolean-mask, views]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Exercises: 02 · Indexing and slicing

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Parts of a table

**Task:** from a 3×7 table (products × days) get the working days (the first five columns) and the sales of the last product in reverse order.

<details>
<summary>Hint</summary>


A slice along the second axis; a negative position and the step −1.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

sales = np.arange(21).reshape(3, 7)
print(sales[:, :5])        # working days
print(sales[-1, ::-1])     # the last product, from the end
```

```text
[[ 0  1  2  3  4]
 [ 7  8  9 10 11]
 [14 15 16 17 18]]
[20 19 18 17 16 15 14]
```


</details>

## 2. Products in stock

**Task:** print the names of products cheaper than 300 that are in stock. Then set the price of the missing ones to zero.

<details>
<summary>Hint</summary>


Two masks joined by `&`; assignment by a mask.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

price = np.array([250, 90, 400, 120])
stock = np.array([3, 0, 8, 1])
names = np.array(["tea", "cup", "pot", "spoon"])

print(names[(stock > 0) & (price < 300)])
price[stock == 0] = 0
print(price)
```

```text
['tea' 'spoon']
[250   0 400 120]
```


</details>

## 3. The rating

**Task:** order the names and the sales by descending sales and print the two best products.

<details>
<summary>Hint</summary>


`argsort` returns positions; one array of positions is applied to both arrays.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

names = np.array(["tea", "cup", "pot", "spoon"])
sold = np.array([30, 12, 7, 45])
order = np.argsort(-sold)
print(names[order], sold[order])
print(names[order[:2]])
```

```text
['spoon' 'tea' 'cup' 'pot'] [45 30 12  7]
['spoon' 'tea']
```

The minus makes the order descending. This does not work for unsigned types: take `np.argsort(sold)[::-1]`.


</details>

## 4. Safe cleaning

**Task:** write `clean(values, limit)`: values above the limit are replaced with the limit, the input does not change.

<details>
<summary>Hint</summary>


`np.array` copies by default, `np.asarray` does not.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

def clean(values, limit):
    result = np.array(values)      # always a copy
    result[result > limit] = limit
    return result

raw = np.array([3, 500, 7])
print(clean(raw, 100), raw)
```

```text
[  3 100   7] [  3 500   7]
```

Shorter: `np.minimum(values, limit)` returns a new array at once.


</details>
