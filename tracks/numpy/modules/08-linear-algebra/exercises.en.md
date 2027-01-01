---
title: "Exercises: 08 · Linear algebra"
lang: en
track: numpy
kind: module
doc: exercises
slug: 08-linear-algebra
part: 2
tags: [numpy, linear-algebra, matrix-multiplication, einsum]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Exercises: 08 · Linear algebra

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Buying ingredients

**Task:** the consumption of flour and sugar for three kinds of pastry and an order for them are known. How much of every ingredient is needed?

<details>
<summary>Hint</summary>


The quantity (3,) on the left, the recipes (3, 2) on the right.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

recipe = np.array([[200, 50], [100, 0], [0, 30]])      # product x (flour, sugar), grams
order = np.array([3, 5, 2])                            # how many of each product
print(order @ recipe)
```

```text
[1100  210]
```


</details>

## 2. Ticket prices

**Task:** for three evenings the numbers of adult, child and student tickets sold and the revenue 5850, 6600 and 8300 are known. Find the prices.

<details>
<summary>Hint</summary>


Three equations, three unknowns.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

# adults, children and students: three evenings of a cinema
tickets = np.array([[10, 5, 2], [4, 8, 10], [20, 0, 1]])
revenue = np.array([5850, 6600, 8300])
price = np.linalg.solve(tickets, revenue)
print(price)
```

```text
[400. 250. 300.]
```


</details>

## 3. A curve

**Task:** write `fit(x, y, degree)`, which fits a polynomial by least squares.

<details>
<summary>Hint</summary>


The columns of the matrix are the powers of x: `np.vander(..., increasing=True)`.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

def fit(x, y, degree):
    design = np.vander(x, degree + 1, increasing=True)
    return np.linalg.lstsq(design, y)[0]

x = np.array([0.0, 1, 2, 3, 4])
y = 2 + 3 * x - 0.5 * x**2
print(fit(x, y, 2).round(6))
```

```text
[ 2.   3.  -0.5]
```

The coefficients of the original curve are restored: 2, 3 and −0.5.


</details>

## 4. `einsum` expressions

**Task:** write with `einsum` a matrix multiplication, a sum by columns, the sum of squares of all elements and an outer product; check them with ordinary functions.

<details>
<summary>Hint</summary>


A letter missing after the arrow is summed over; an empty right part is the sum of everything.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

a = np.arange(6).reshape(2, 3)
b = np.arange(12).reshape(3, 4)
checks = [
    (np.einsum("ij,jk->ik", a, b), a @ b),
    (np.einsum("ij->j", a), a.sum(axis=0)),
    (np.einsum("ij,ij->", a, a), (a * a).sum()),
    (np.einsum("i,j->ij", a[0], b[0]), np.outer(a[0], b[0])),
]
print(all(np.array_equal(left, right) for left, right in checks))
```

```text
True
```


</details>
