---
title: "The math minimum"
lang: en
track: machine-learning
kind: module
doc: overview
slug: 02-math-minimum
part: 1
levels: [1, 2, 3, 4]
tags: [machine-learning, statistics, linear-algebra, gradient-descent, probability]
versions: "Python 3.13; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# The math minimum

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

To start working with models three things are enough: writing data as vectors and matrices, understanding where to move parameters (the derivative and the gradient) and handling uncertainty (means, spread, probability).

## Key ideas

- An object is a vector, a set of objects a matrix.
- The score of a linear model is a dot product.
- The gradient points uphill; we go against it.
- The median is more robust than the mean.
- A probability after an observation is computed by Bayes' formula.

## Minimal example

```python
score = w @ x
w -= learning_rate * gradient
```

## When you need it

- ✅ To understand what `fit` does and why training diverges.
- ❌ Proving theorems before the first model is not required.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | vectors and matrices, the derivative and gradient descent, mean, median, probability |
| [2. Advanced](advanced.en.md) | norms and distances, distributions, likelihood |
| [3. Expert](expert.en.md) | gradients of matrix expressions, numerical gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn machine-learning 02-math-minimum level 5` |
| 6. Tests | not generated yet — `/learn machine-learning 02-math-minimum level 6` |

## Related materials

- Before: [01 · What machine learning is](../01-what-is-machine-learning/overview.en.md)
- Next: [03 · Data preparation](../03-data-preparation/overview.en.md)
- [08 · Linear algebra (NumPy)](../../../numpy/modules/08-linear-algebra/overview.en.md)
