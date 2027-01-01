---
title: "08 · Linear algebra: basics"
lang: en
track: numpy
kind: module
doc: basics
slug: 08-linear-algebra
part: 2
tags: [numpy, linear-algebra, matrix-multiplication, einsum]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 08 · Linear algebra: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [broadcasting](../04-broadcasting/overview.en.md), [shapes](../05-reshaping/overview.en.md) · **Time:** ~1 h

## What this module is about

Two shops have different sales of the same products. The revenue of each is "quantity × price" for every product and a sum. Such weighted sums occur everywhere, and there is a separate operation for them: matrix multiplication. No prior knowledge of linear algebra is required. After the module the reader can:

- multiply a table by a row and by a table;
- find the unknowns from several equations;
- measure the distance between sets of numbers.

## The model: a receipt

A receipt is pairs of "quantity and price", multiplied and added up. **Matrix multiplication** writes out many receipts at once: every row of the left table is a list of quantities, every column of the right one is a price list. The total of the receipt stands at the intersection of the row and the column.

```mermaid
flowchart LR
  A["a shop row<br/>3 5 0"] --> S["3·250 + 5·90 + 0·400"]
  B["a price column<br/>250 90 400"] --> S
  S --> R["1200"]
```

## Multiplication `@`

```python
import numpy as np

sales = np.array([[3, 5, 0], [1, 0, 4]])           # shops x products
per_item = np.array([[250, 2], [90, 1], [400, 5]]) # products x (price, weight)
print(sales @ per_item)                            # shops x (revenue, weight)
print((sales @ per_item).shape)
print(sales * np.array([250, 90, 400]))            # element-wise, not a matrix product
try:
    per_item @ per_item
except ValueError as error:
    print(str(error)[:75])
```

```text
[[1200   11]
 [1850   22]]
(2, 2)
[[ 750  450    0]
 [ 250    0 1600]]
matmul: Input operand 1 has a mismatch in its core dimension 0, with gufunc
```

- In the left table the rows are shops, the columns are products. In the right one the rows are products, the columns are the price and the weight.
- The products "fold": the shape `(2, 3) @ (3, 2)` gives `(2, 2)`, shops × (revenue, weight).
- `*` is another operation: it leaves every product separate and adds nothing up.
- The inner sizes must match: `(3, 2) @ (3, 2)` is impossible.

The rule to remember: **the inner sizes are equal and disappear, the outer ones remain**.

```text
(2, 3) @ (3, 2)  ->  (2, 2)
    └──┬──┘
    equal
```

The order matters: `a @ b` and `b @ a` are different products, and one of them may not exist at all.

## A system of equations

Two receipts without prices: two teas and a cup cost 590, a tea and three cups cost 520. How much does each product cost?

```python
import numpy as np

# 2 tea + 1 cup = 590;  1 tea + 3 cups = 520
quantity = np.array([[2, 1], [1, 3]])
total = np.array([590, 520])
price = np.linalg.solve(quantity, total)
print(price)
print(np.allclose(quantity @ price, total))
```

```text
[250.  90.]
True
```

The coefficients are collected in a table, the totals in a row, and `np.linalg.solve` found the prices. The second line is a check: quantity × price gives the totals again. Compare with `allclose` because the result is fractional.

There must be as many equations as unknowns, and they must not repeat each other: "two teas for 500" and "four teas for 1000" add nothing.

## Length and distance

```python
import numpy as np

shop = np.array([3.0, 4.0])
print(np.linalg.norm(shop))                        # distance from zero
points = np.array([[3.0, 4.0], [6.0, 8.0], [0.0, 1.0]])
print(np.linalg.norm(points, axis=1))
print(np.linalg.norm(points - points[0], axis=1))  # distance to the first point
```

```text
5.0
[ 5. 10.  1.]
[0.         5.         4.24264069]
```

The **norm** is the length of a vector by the Pythagorean theorem: √(3² + 4²) = 5. The norm of the difference of two sets of numbers is the distance between them. Coordinates are compared this way, and so can be customers by the number of purchases.

## When to use it

**Suitable:** weighted sums over many rows, conversion of units and coordinates, fitting coefficients, the foundation of machine learning.

**Not suitable, take something else:**

- a table that is almost all zeros (a million customers × a million products) → `scipy.sparse`;
- special decompositions and matrices → `scipy.linalg`;
- symbolic equations → SymPy.

| Expression | Action | Shapes |
|---|---|---|
| `a * b` | element by element | equal or compatible |
| `a @ b` | matrix multiplication | the inner sizes are equal |
| `v @ w` | a sum of products, one number | equal lengths |
| `(a * b).sum(axis=1)` | the same as row by row | equal |

## Try it yourself

<details>
<summary>What does multiplication by an identity matrix give? How does `a @ a` differ from `a * a`?</summary>


```python
import numpy as np

a = np.array([[1, 2], [3, 4]])
identity = np.eye(2, dtype=np.int64)
print(a @ identity)
print(a @ a)
print(a * a)
```

```text
[[1 2]
 [3 4]]
[[ 7 10]
 [15 22]]
[[ 1  4]
 [ 9 16]]
```

The identity matrix changes nothing, like multiplying by 1. In `a @ a` the upper left element is 1·1 + 2·3 = 7, in `a * a` it is 1·1.


</details>

<details>
<summary>What is the shape of `(5, 3) @ (3,)`?</summary>


`(5,)`: a row on the right behaves as a column, and the extra axis is removed.


</details>

<details>
<summary>In the example replace the second equation with "4 teas + 2 cups = 1180". What happens?</summary>


`LinAlgError: Singular matrix`: this is the first equation doubled, and the prices cannot be determined from it.


</details>

## Beginner mistakes

- ❌ `a * b` instead of `a @ b` → ✅ check the shape of the result.
- ❌ `np.linalg.inv(a) @ b` → ✅ `np.linalg.solve(a, b)`: faster and more accurate.
- ❌ Fixing a size mismatch with a random `.T` → ✅ label the axes: "shops × products".
- ❌ Comparing the solution with `==` → ✅ `np.allclose`.

## Summary

- `@` is a row by a column with summation; the inner sizes disappear.
- `solve` finds the unknowns when there are as many equations and they are independent.
- The norm of a difference is a distance.

**Next:** it is time to save and read arrays, in [module 09](../09-files/overview.en.md).

## Related materials

- [04 · Broadcasting](../04-broadcasting/overview.en.md)
- [Linear models](../../../machine-learning/modules/04-linear-models/overview.en.md)
- [The minimum of math for machine learning](../../../machine-learning/modules/02-math-minimum/overview.en.md)

## Sources

- [Linear algebra](https://numpy.org/doc/stable/reference/routines.linalg.html)
- [numpy.matmul](https://numpy.org/doc/stable/reference/generated/numpy.matmul.html)
- [numpy.linalg.solve](https://numpy.org/doc/stable/reference/generated/numpy.linalg.solve.html)
