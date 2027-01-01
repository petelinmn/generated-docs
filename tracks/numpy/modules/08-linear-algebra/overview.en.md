---
title: "08 · Linear algebra"
lang: en
track: numpy
kind: module
doc: overview
slug: 08-linear-algebra
part: 2
levels: [1, 2, 3, 4]
tags: [numpy, linear-algebra, matrix-multiplication, einsum]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 08 · Linear algebra

🌐 [Русский](overview.ru.md) · **English**

> The `@` sign multiplies matrices: a row by a column, a sum of products. `solve` finds the unknowns from a system of equations.

## In brief

The module is about matrices in practice: weighted sums in one operation, restoring unknown prices, fitting a line, similarity of customers.

## Key ideas

- `*` multiplies element by element, `@` by the rules of matrices.
- For `a @ b` the last size of `a` equals the second-to-last size of `b`.
- A system of equations is solved by `np.linalg.solve`, not by the inverse matrix.
- If there are more equations than unknowns, take least squares: `lstsq`.
- `einsum` describes any sum of products with letters of axes.

## Minimal example

```python
import numpy as np

sales = np.array([[3, 5, 0], [1, 0, 4]])           # 2 shops x 3 products
price = np.array([250, 90, 400])                   # 3 products
print(sales @ price)                               # revenue of each shop
```

```text
[1200 1850]
```

## When to use it and when not

| Task | Tool |
|---|---|
| weighted sums, projections, similarity | `@` |
| a system of equations | `np.linalg.solve` |
| sparse matrices, special structures | `scipy.sparse`, `scipy.linalg` |
| training large models on a GPU | PyTorch |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | matrix multiplication `@`, systems of equations, norm |
| [2. Advanced](advanced.en.md) | least squares, stacks of matrices, `einsum`, similarity |
| [3. Expert](expert.en.md) | decompositions, conditioning, order of multiplication, BLAS, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn numpy 08-linear-algebra level 5` |
| 6. Tests | not created yet — `/learn numpy 08-linear-algebra level 6` |

## Related materials

- [04 · Broadcasting](../04-broadcasting/overview.en.md)
- [Linear models](../../../machine-learning/modules/04-linear-models/overview.en.md)
- [The minimum of math for machine learning](../../../machine-learning/modules/02-math-minimum/overview.en.md)
