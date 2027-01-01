---
title: "08 · Linear algebra: expert"
lang: en
track: numpy
kind: module
doc: expert
slug: 08-linear-algebra
part: 2
tags: [numpy, linear-algebra, matrix-multiplication, einsum]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 08 · Linear algebra: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## Decompositions

```python
import numpy as np

a = np.array([[4.0, 1.0], [1.0, 3.0]])
values, vectors = np.linalg.eigh(a)
print(values.round(3), np.allclose(vectors @ np.diag(values) @ vectors.T, a))
print(np.linalg.cholesky(a).round(3).tolist())
q, r = np.linalg.qr(a)
print(np.allclose(q @ r, a), np.allclose(q.T @ q, np.eye(2)))

table = np.outer([1.0, 2.0, 3.0], [250.0, 90.0]) + 1
u, s, vt = np.linalg.svd(table, full_matrices=False)
print(s.round(2))
best = s[0] * np.outer(u[:, 0], vt[0])             # the best table of rank 1
print(np.abs(table - best).max().round(2))
```

```text
[2.382 4.618] True
[[2.0, 0.0], [0.5, 1.658]]
True True
[9.9624e+02 3.9000e-01]
0.32
```

| Function | Decomposition | Use |
|---|---|---|
| `cholesky` | `L @ L.T` for positive definite ones | generating related quantities, fast systems |
| `qr` | orthogonal × triangular | least squares |
| `eigh` / `eig` | eigenvalues: symmetric / any | principal components, oscillations |
| `svd` | `U · S · Vᵀ` for any matrix | compression, denoising, the pseudoinverse |
| `pinv`, `matrix_rank`, `cond` | built on SVD | singular systems, diagnostics |

The last two lines of the output: the table has almost rank one, and one SVD component restores it with a small error. For symmetric matrices take `eigh`: it is faster and leaves no imaginary remainders.

## Reference

| Group | Functions |
|---|---|
| products | `@`, `matmul`, `dot`, `vdot`, `vecdot`, `matvec`, `vecmat`, `inner`, `outer`, `tensordot`, `einsum`, `kron`, `cross`, `multi_dot`, `matrix_power` |
| equations | `solve`, `lstsq`, `inv`, `pinv`, `tensorsolve` |
| numbers of a matrix | `det`, `slogdet`, `trace`, `norm`, `cond`, `matrix_rank` |
| spectrum | `eig`, `eigh`, `eigvals`, `eigvalsh`, `svd`, `svdvals` |

## Conditioning

```python
import numpy as np

good = np.array([[2.0, 1.0], [1.0, 3.0]])
bad = np.array([[1.0, 1.0], [1.0, 1.0 + 1e-10]])
print(f"{np.linalg.cond(good):.1f} {np.linalg.cond(bad):.1e}")

print("right side for (1, 1):", np.linalg.solve(bad, np.array([2.0, 2.0 + 1e-10])).round(1))
print("shifted right side:", np.linalg.solve(bad, np.array([2.0, 2.0 + 2e-10])).round(1))
try:
    np.linalg.solve(np.array([[1.0, 2.0], [2.0, 4.0]]), np.ones(2))
except np.linalg.LinAlgError as error:
    print(error)
```

```text
2.6 4.0e+10
right side for (1, 1): [1. 1.]
shifted right side: [0. 2.]
Singular matrix
```

The **condition number** shows how many times an error of the data is amplified in the solution. With 10¹⁰, about five of fifteen correct digits remain. A negligible shift of the right side changed the solution from (1, 1) to (0, 2). A singular matrix gives `LinAlgError`, and an almost singular one gives a confident wrong answer without an error.

The determinant is no good for the check: it depends on the scale. `det` of the matrix `0.1 * np.eye(20)` is 10⁻²⁰, although the matrix is perfect.

## The order of multiplication

```python
import numpy as np

a, b, v = np.ones((1000, 1000)), np.ones((1000, 1000)), np.ones(1000)
left = 1000**3 + 1000**2               # (a @ b) @ v
right = 2 * 1000**2                    # a @ (b @ v)
print(left // right, "times fewer multiplications")
print(np.allclose((a @ b) @ v, a @ (b @ v)))
print(np.linalg.multi_dot([a, b, v]).shape)
```

```text
500 times fewer multiplications
True
(1000,)
```

The result is the same, and there is hundreds of times less work if the vector is multiplied first. `multi_dot` chooses the order itself.

Products of fractional matrices are computed by the BLAS library (OpenBLAS in the PyPI builds) in several threads. BLAS is not used for integer types, so multiplying large integer matrices is much slower. The number of threads is limited by `OPENBLAS_NUM_THREADS` or `threadpoolctl`.

## Gotchas of shapes and types

```python
import numpy as np

v = np.array([1, 2, 3])
print(v @ v, np.outer(v, v).shape, (v[:, None] @ v[None, :]).shape)
m = np.arange(6).reshape(2, 3)
print((m @ v).shape, (m.T @ np.array([1, 1])).shape)
print(np.dot(np.ones((2, 3, 4)), np.ones((5, 4, 6))).shape)
print(np.array([True, True]) @ np.array([True, True]))
big = np.array([2**62, 2**62])
print(big @ np.array([1, 1]))
```

```text
14 (3, 3) (3, 3)
(2,) (3,)
(2, 3, 5, 6)
True
-9223372036854775808
```

- A one-dimensional array is neither a row nor a column: `v @ v` is a number. A matrix is given by `outer` or explicit axes.
- For multidimensional arrays `np.dot` combines all the axes in a row, the shape `(2, 3, 5, 6)`; `@` would combine them as a stack.
- For `bool` addition is "or": the result is `True` instead of 2.
- Integers overflow here too.

## Interview questions

<details>
<summary>How does `*` differ from `@`?</summary>


`*` is element-wise, `@` is the matrix product: a sum along the common axis.


</details>

<details>
<summary>Why should the inverse matrix not be computed?</summary>


Solving a system through the LU decomposition needs fewer operations and loses less accuracy. The inverse is needed rarely, when its elements themselves matter.


</details>

<details>
<summary>What is the complexity of multiplying n×n matrices?</summary>


O(n³) for the ordinary algorithm; BLAS reduces the constant, not the power.


</details>

<details>
<summary>What is the least squares method?</summary>


A search for the coefficients with the smallest sum of squared deviations when there are more equations than unknowns.


</details>

<details>
<summary>What does a large condition number tell?</summary>


The solution is unstable: a small error of the input changes the result greatly. The cause is often similar features or a different scale.


</details>

<details>
<summary>When `eigh` and when `eig`?</summary>


`eigh` is for symmetric (Hermitian) matrices: real values in ascending order. `eig` is for arbitrary ones, and the result may be complex.


</details>

<details>
<summary>What is SVD for?</summary>


Approximating a matrix with a lower rank, the pseudoinverse, the rank, principal component analysis.


</details>

<details>
<summary>What does `einsum("bij,bjk->bik", a, b)` do?</summary>


It multiplies matrices in pairs inside a stack, the same as `a @ b`.


</details>

<details>
<summary>How does `np.dot` differ from `@`?</summary>


For one and two axes the result is the same. For more, `dot` goes over all combinations and `@` combines stacks. `@` does not accept scalars.


</details>

<details>
<summary>Why did the process take all the cores on `a @ b`?</summary>


BLAS is multithreaded. With parallel processes the number of threads is limited, otherwise they disturb each other.


</details>

## Code review checklist

- There is `solve` or `lstsq` instead of `inv(a) @ b`.
- The axes are labeled, `.T` is not inserted at random.
- `eigh` is called for symmetric matrices.
- The rank and the conditioning are checked where the data comes from outside.
- Large integer matrices are converted to `float64` or marked as slow.
- Chains of products start from the vector.

## Related materials

- [04 · Broadcasting](../04-broadcasting/overview.en.md)
- [Linear models](../../../machine-learning/modules/04-linear-models/overview.en.md)
- [The minimum of math for machine learning](../../../machine-learning/modules/02-math-minimum/overview.en.md)

## Sources

- [Linear algebra](https://numpy.org/doc/stable/reference/routines.linalg.html)
- [numpy.linalg.svd](https://numpy.org/doc/stable/reference/generated/numpy.linalg.svd.html)
- [numpy.linalg.cond](https://numpy.org/doc/stable/reference/generated/numpy.linalg.cond.html)
- [numpy.dot](https://numpy.org/doc/stable/reference/generated/numpy.dot.html)
