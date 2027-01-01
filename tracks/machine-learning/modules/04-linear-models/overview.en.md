---
title: "Linear models"
lang: en
track: machine-learning
kind: module
doc: overview
slug: 04-linear-models
part: 1
levels: [1, 2, 3, 4]
tags: [machine-learning, linear-regression, logistic-regression, regularization, gradient-descent]
versions: "Python 3.13; scikit-learn 1.10; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Linear models

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A linear model adds up features with weights. For a number it is linear regression, for a class probability logistic regression. These models are simple, fast, explainable and serve as the first point of comparison.

## Key ideas

- A prediction is a weighted sum plus an intercept.
- A weight shows how the answer changes when a feature grows by one.
- Logistic regression passes the sum through a sigmoid.
- Regularization restrains large weights.

## Minimal example

```python
from sklearn.linear_model import LinearRegression, LogisticRegression
```

## When you need it

- ✅ A first model, explainability, little data.
- ❌ Complex interactions without building features.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | linear and logistic regression, training by descent, reading weights |
| [2. Advanced](advanced.en.md) | regularization, feature interactions, the multiclass case |
| [3. Expert](expert.en.md) | solvers, assumptions, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn machine-learning 04-linear-models level 5` |
| 6. Tests | not generated yet — `/learn machine-learning 04-linear-models level 6` |

## Related materials

- Before: [02 · The math minimum](../02-math-minimum/overview.en.md), [03 · Data preparation](../03-data-preparation/overview.en.md)
- Next: [05 · Model evaluation](../05-model-evaluation/overview.en.md)
- [08 · Linear algebra (NumPy)](../../../numpy/modules/08-linear-algebra/overview.en.md)
