---
title: "Exercises: 01 · NumPy arrays"
lang: en
track: pandas
kind: module
doc: exercises
slug: 01-numpy-arrays
part: 1
tags: [numpy, arrays, vectorization, broadcasting, dtype]
versions: "NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Exercises: 01 · NumPy arrays

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Revenue

**Task:** prices `[500, 400, 900]`, quantities `[3, 0, 2]`: total revenue and products without sales.

<details>
<summary>Hint</summary>


Elementwise multiplication and the mask `qty == 0`.


</details>

<details>
<summary>Solution</summary>


```python
prices = np.array([500, 400, 900])
qty = np.array([3, 0, 2])
print((prices * qty).sum())        # 3300
print(np.flatnonzero(qty == 0))    # [1]
```


</details>

## 2. Shares and standardisation

**Task:** for a sales matrix compute each week's share within a product and the z-score per column.

<details>
<summary>Hint</summary>


`keepdims=True` keeps the shape for broadcasting.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

sales = np.array([[10, 20, 30], [5, 5, 10]])
share = sales / sales.sum(axis=1, keepdims=True)
print(share.round(2))
z = (sales - sales.mean(axis=0)) / sales.std(axis=0)
print(z)
```

```text
[[0.17 0.33 0.5 ]
 [0.25 0.25 0.5 ]]
[[ 1.  1.  1.]
 [-1. -1. -1.]]
```


</details>

## 3. Stock categories

**Task:** from an array of stock levels get `out`, `low` (below 5), `ok`.

<details>
<summary>Hint</summary>


`np.select`.


</details>

<details>
<summary>Solution</summary>


```python
np.select([stock == 0, stock < 5], ["out", "low"], default="ok")
```

The order of conditions matters: the first true one wins.


</details>

## 4. The top three

**Task:** indices of the three best sellers in descending order.

<details>
<summary>Hint</summary>


`argsort` and a slice from the end.


</details>

<details>
<summary>Solution</summary>


```python
top3 = np.argsort(qty)[::-1][:3]
```


</details>
