---
title: "08 · Linear algebra: advanced"
lang: en
track: numpy
kind: module
doc: advanced
slug: 08-linear-algebra
part: 2
tags: [numpy, linear-algebra, matrix-multiplication, einsum]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 08 · Linear algebra: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## More equations than unknowns

Five observations, two unknowns: the base sales and the addition per percent of discount. There is no exact solution, so one looks for the solution with the smallest sum of squared errors, the **least squares method**.

```python
import numpy as np

discount = np.array([0, 5, 10, 15, 20])
sold = np.array([10, 12, 17, 18, 25])

design = np.column_stack([np.ones(5), discount])   # sold = a + b * discount
coefficients, residual, rank, _ = np.linalg.lstsq(design, sold)
print(coefficients.round(2), rank)
print((design @ coefficients).round(1))
```

```text
[9.2  0.72] 2
[ 9.2 12.8 16.4 20.  23.6]
```

The first column of ones is responsible for the constant part. The second line of the output is the predictions of the model. A `rank` below the number of columns means that the features repeat each other.

## A stack of matrices

```python
import numpy as np

rng = np.random.default_rng(1)
matrices = rng.random((1000, 3, 3)) + np.eye(3)    # a stack of 1000 matrices
right = rng.random((1000, 3, 1))
x = np.linalg.solve(matrices, right)
print(x.shape, np.allclose(matrices @ x, right))

vectors = rng.random((1000, 3))
print((matrices @ vectors[..., None])[..., 0].shape, np.matvec(matrices, vectors).shape)
```

```text
(1000, 3, 1) True
(1000, 3) (1000, 3)
```

The `linalg` functions and `@` work with the two last axes, the others are a stack combined by broadcasting. A thousand systems are solved in one call. "Matrix by vector" in a stack needs the axis `[..., None]` or `np.matvec` (NumPy 2.2+). NumPy 2 treats the right side of `solve` as a vector only if it is one-dimensional, so for a stack it has the shape `(1000, 3, 1)`.

## `einsum`: a sum by letters

Every axis gets a letter. A letter that is absent after the arrow is summed over.

```python
import numpy as np

sales = np.arange(24).reshape(2, 3, 4)             # shop x product x day
price = np.array([250, 90, 400])

print(np.einsum("spd,p->sd", sales, price))        # revenue by shop and day
print(np.einsum("spd,p->s", sales, price))         # revenue by shop
a = np.array([[1, 2], [3, 4]])
print(np.einsum("ii", a), np.einsum("ij->ji", a).tolist(), np.einsum("ij,ij->i", a, a))
```

```text
[[ 3560  4300  5040  5780]
 [12440 13180 13920 14660]]
[18680 54200]
5 [[1, 3], [2, 4]] [ 5 25]
```

| Expression | Meaning |
|---|---|
| `"ij,jk->ik"` | matrix multiplication |
| `"ij->i"` | the sum by rows |
| `"ij,ij->i"` | a row-wise dot product |
| `"ii"` | the trace: the sum of the diagonal |
| `"i,j->ij"` | each with each |

For three and more operands `optimize=True` chooses the order. For an ordinary product `@` is easier to read.

## Similarity of customers

```python
import numpy as np

names = ["Ann", "Bob", "Cat"]
bought = np.array([[5.0, 0.0, 1.0], [4.0, 1.0, 1.0], [0.0, 6.0, 0.0]])   # client x product
unit = bought / np.linalg.norm(bought, axis=1, keepdims=True)
similarity = unit @ unit.T
print(similarity.round(2))
np.fill_diagonal(similarity, -1)
print([f"{name}: {names[i]}" for name, i in zip(names, similarity.argmax(axis=1))])
```

```text
[[1.   0.97 0.  ]
 [0.97 1.   0.24]
 [0.   0.24 1.  ]]
['Ann: Bob', 'Bob: Ann', 'Cat: Bob']
```

The rows are divided by their length, so their product is the cosine of the angle: 1 means the same tastes, 0 nothing in common. This is how similar users are found, and texts close in meaning by their embeddings.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `inv(a) @ b` | slower and less accurate | `solve(a, b)` |
| `np.dot` for three axes | an unexpected shape | `@` |
| a cosine with a zero row | division by zero, `nan` | exclude empty rows |
| `lstsq` without checking the rank | ambiguous coefficients | look at `rank` |

## Related materials

- [04 · Broadcasting](../04-broadcasting/overview.en.md)
- [Linear models](../../../machine-learning/modules/04-linear-models/overview.en.md)
- [The minimum of math for machine learning](../../../machine-learning/modules/02-math-minimum/overview.en.md)

## Sources

- [numpy.linalg.lstsq](https://numpy.org/doc/stable/reference/generated/numpy.linalg.lstsq.html)
- [numpy.einsum](https://numpy.org/doc/stable/reference/generated/numpy.einsum.html)
- [numpy.matvec](https://numpy.org/doc/stable/reference/generated/numpy.matvec.html)
