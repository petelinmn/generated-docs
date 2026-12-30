---
title: "The math minimum: expert"
lang: en
track: machine-learning
kind: module
doc: expert
slug: 02-math-minimum
part: 1
tags: [machine-learning, statistics, linear-algebra, gradient-descent, probability]
versions: "Python 3.13; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# The math minimum: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Gradients in matrix form

| Loss | Gradient by `w` |
|---|---|
| MSE `‖Xw − y‖² / n` | `2 Xᵀ(Xw − y) / n` |
| log loss | `Xᵀ(σ(Xw) − y) / n` |

## Convexity and conditioning

For a convex loss (MSE and log loss of a linear model) any local minimum is global. Convergence of descent depends on the spread of eigenvalues of the matrix of second derivatives: elongated "ravines" force a zigzag. Scaling and momentum methods help.

## The exact solution

For linear regression the minimum satisfies `XᵀX w = Xᵀy`. In practice it is solved by a decomposition (`np.linalg.lstsq`), not by inverting the matrix.

## Floating point

`exp(1000)` overflows; the sigmoid and logarithms are computed by stable formulas (`np.logaddexp`, `np.log1p`).

## Gotchas

- `a * b` is elementwise, `a @ b` is matrix multiplication.
- Broadcasting silently stretches `(n,)` and `(n, 1)` into an `(n, n)` matrix.
- Correlation does not capture a non-linear link.
- Simpson's paradox: the overall trend is opposite to the trend within groups.
- Multiple comparisons produce "findings" by chance.

## Trade-offs

Descent is universal, exact methods are faster on small tasks, second-order methods are expensive in memory.

## Code review

Bad:

```python
loss = ((pred - y.reshape(-1, 1)) ** 2).mean()   # pred has shape (n,)
p = 1 / (1 + np.exp(-z))
loss = -(y * np.log(p) + (1 - y) * np.log(1 - p)).mean()
```

Comments: shapes `(n,)` and `(n, 1)` give an `(n, n)` matrix; `log(0)` at extreme `z`.

Better:

```python
assert pred.shape == y.shape
loss = (np.logaddexp(0, z) - y * z).mean()
```

## Code review checklist

- Are array shapes checked?
- No `log(0)` or overflow?
- Is the gradient checked numerically?
- Is there an estimate of the result's spread?

## Interview questions

**1. What is a gradient?**

<details><summary>Answer</summary>

The vector of partial derivatives, the direction of steepest growth.

</details>

**2. Why does descent diverge?**

<details><summary>Answer</summary>

The step is too large.

</details>

**3. Mean versus median?**

<details><summary>Answer</summary>

The median is robust to outliers.

</details>

**4. Bayes' formula?**

<details><summary>Answer</summary>

`P(A|B) = P(B|A) P(A) / P(B)`.

</details>

**5. What minimises MSE for a constant?**

<details><summary>Answer</summary>

The mean; MAE — the median.

</details>

**6. What does the sigmoid give?**

<details><summary>Answer</summary>

It maps a number into (0, 1).

</details>

**7. What is log loss?**

<details><summary>Answer</summary>

Minus the mean logarithm of the probability of the right answer.

</details>

**8. Why scale features?**

<details><summary>Answer</summary>

For distances and the speed of descent.

</details>

**9. What is broadcasting?**

<details><summary>Answer</summary>

Automatic stretching of shapes in operations.

</details>

**10. How does precision depend on `n`?**

<details><summary>Answer</summary>

The error falls as `1/√n`.

</details>

**11. What is a convex function?**

<details><summary>Answer</summary>

One with no local minima other than the global one.

</details>

## Cheat sheet

- `X @ w` · `w -= rate * grad` · median with outliers · Bayes for rare events.

## Related materials

- [Neural networks](../09-neural-networks/overview.en.md)

## Sources

- [NumPy: Broadcasting](https://numpy.org/doc/stable/user/basics.broadcasting.html)
- [NumPy: linalg.lstsq](https://numpy.org/doc/stable/reference/generated/numpy.linalg.lstsq.html)
