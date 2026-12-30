---
title: "Linear models: basics"
lang: en
track: machine-learning
kind: module
doc: basics
slug: 04-linear-models
part: 1
tags: [machine-learning, linear-regression, logistic-regression, regularization, gradient-descent]
versions: "Python 3.13; scikit-learn 1.10; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Linear models: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-math-minimum/overview.en.md), [module 03](../03-data-preparation/overview.en.md) · **Time:** ~3 h

## What this module is about

The Tea Shop needs two answers: what sum an order of five items with a gift box will come to and with what probability a buyer returns after 45 silent days. Both are solved by a model that adds up features with weights.

By the end you can train linear and logistic regression, read their weights and explain why regularization is needed.

## The model

A café bill: the price of an item is multiplied by the quantity, the cost of packaging and a fixed fee are added. Linear regression solves the reverse problem: it sees many bills and recovers the prices.

```mermaid
flowchart LR
  F["features"] --> S["sum: w1*x1 + w2*x2 + b"]
  S -->|as is| R["regression: a number"]
  S -->|sigmoid| C["classification: probability"]
```

## Key concepts

**Linear regression** predicts a number as `w·x + b`.

**The intercept** (`b`) is the answer when all features are zero.

**A residual** is the difference between the real value and the prediction. **MSE** is the mean squared residual: it punishes large misses more than small ones. This is what ordinary linear regression minimises.

**R²** is the share of the target's spread the model explains: 1 is everything, 0 no better than always naming the mean. On new data it can be negative.

**Logistic regression**, despite the name, is a classifier: the weighted sum passes through a [sigmoid](../02-math-minimum/basics.en.md) and becomes a probability.

**A threshold** is the probability from which an object is assigned to the positive class. 0.5 by default.

**Odds** are the ratio of the probability of an event to the probability of its absence: at `p = 0.8` the odds are 4 to 1.

**Regularization** is an addition to the loss that punishes large weights. The model becomes more cautious.

## Linear regression from the inside and from a library

The data is made by the formula "4 + 6 per item + 5 for the box + noise".

```python
import numpy as np
from sklearn.linear_model import LinearRegression

# Synthetic data: basket sum grows with the number of items and with a gift box
rng = np.random.default_rng(1)
items = rng.integers(1, 8, 200)
gift = rng.integers(0, 2, 200)
total = 4 + 6 * items + 5 * gift + rng.normal(0, 3, 200)
X = np.column_stack([items, gift])

# Gradient descent by hand
w, b = np.zeros(2), 0.0
for step in range(3001):
    error = X @ w + b - total
    if step in (0, 10, 100, 3000):
        print(f"step {step:4}: mse = {np.mean(error ** 2):8.2f}")
    w -= 0.02 * 2 * X.T @ error / len(total)
    b -= 0.02 * 2 * error.mean()
print("by hand :", np.round(w, 2), round(float(b), 2))

model = LinearRegression().fit(X, total)
print("sklearn :", np.round(model.coef_, 2), round(float(model.intercept_), 2))
print(f"R^2 = {model.score(X, total):.3f}")
```

```text
step    0: mse =  1120.00
step   10: mse =    14.55
step  100: mse =     7.81
step 3000: mse =     7.26
by hand : [5.95 5.18] 3.83
sklearn : [5.95 5.18] 3.83
R^2 = 0.952
```

Reading it:

- The loss falls fast at first and hardly changes at the end: descent is approaching the minimum.
- The minimum is 7.26, not zero: noise with a spread of 3 was added to the data, its square is about 9. You cannot go lower without memorising the noise.
- Hand-made descent and `LinearRegression` gave the same weights: item ≈ 6, box ≈ 5, intercept ≈ 4. The formula is recovered.
- R² 0.952: the model explains 95% of the differences between sums.

## Logistic regression and regularization

```python
import numpy as np
from sklearn.linear_model import LogisticRegression, Ridge, Lasso

# Logistic regression: the probability of return by days of silence
rng = np.random.default_rng(2)
days = rng.integers(1, 120, 1000)
returned = (rng.random(1000) < 1 / (1 + np.exp(0.05 * (days - 45)))).astype(int)
model = LogisticRegression().fit(days.reshape(-1, 1), returned)
w, b = model.coef_[0, 0], model.intercept_[0]
print(f"w = {w:.3f}, b = {b:.2f}, odds multiply per day = {np.exp(w):.3f}")
for d in (10, 45, 100):
    print(f"day {d:3}: p = {model.predict_proba([[d]])[0, 1]:.2f}")
print(f"probability is 0.5 at day {-b / w:.0f}")

# Regularization: 10 features, only two matter
X = rng.normal(size=(60, 10))
y = 3 * X[:, 0] - 2 * X[:, 1] + rng.normal(0, 1, 60)
print("ridge:", np.round(Ridge(alpha=10).fit(X, y).coef_, 2))
print("lasso:", np.round(Lasso(alpha=0.3).fit(X, y).coef_, 2))
```

```text
w = -0.049, b = 2.08, odds multiply per day = 0.952
day  10: p = 0.83
day  45: p = 0.47
day 100: p = 0.06
probability is 0.5 at day 42
ridge: [ 2.33 -1.5   0.03  0.26  0.17  0.02  0.07  0.13 -0.2  -0.13]
lasso: [ 2.54 -1.55 -0.    0.    0.    0.    0.    0.   -0.   -0.  ]
```

Reading it:

- The weight of `days` is negative: every silent day multiplies the odds by 0.952, that is lowers them by about 5%.
- The probability crosses 0.5 on day 42 — this is the decision boundary: `w·x + b = 0`.
- In the second part only two features of ten matter. **Ridge** (a penalty on squared weights) shrank all weights but left the "noise" ones small. **Lasso** (a penalty on absolute values) zeroed them completely, thereby selecting features.
- Both underestimated the true weights 3 and −2: the price of caution. `alpha` sets the strength of the penalty.

## How to read weights

A weight says: "all else equal, raising the feature by one changes the answer by this much". Hence the limits:

- weights of different features are comparable only after scaling;
- if two features nearly repeat each other, weights are split between them arbitrarily and may even change sign;
- association does not mean cause.

## When to use it

| Fits | Does not fit, better take |
|---|---|
| the dependence is close to a straight line | [trees and ensembles](../06-trees-and-ensembles/overview.en.md) for thresholds and interactions |
| the decision must be explained | — |
| many features, few rows (with regularization) | — |
| text as word frequencies | [neural networks](../09-neural-networks/overview.en.md) for complex meaning |

| Criterion | Linear | Tree ensemble | Neural network |
|---|---|---|---|
| explainability | high | medium | low |
| feature preparation | important | hardly needed | important |
| speed | very high | high | low |

## Try it yourself

<details>
<summary>Raise the descent rate from 0.02 to 0.06.</summary>

Descent diverges: the number of items reaches 7, and at that scale the step is too large. Scaling the features would allow a larger step.

</details>

<details>
<summary>Set <code>Lasso(alpha=5)</code>.</summary>

All weights become zero: the penalty outweighs the use of the features.

</details>

<details>
<summary>Add a column equal to <code>items</code> in the first example.</summary>

Predictions do not change, but the weight of 6 splits between the two identical columns.

</details>

## Beginner mistakes

- ❌ Calling a feature important by the size of its weight without scaling.
- ❌ Using linear regression for a yes/no answer.
- ❌ Extrapolating far beyond the data.
- ❌ Forgetting that in scikit-learn logistic regression is regularized by default.

## Summary

- A weighted sum is the basis of both models.
- Descent and a ready library arrive at the same answer.
- The sigmoid turns a sum into a probability.
- Ridge shrinks weights, lasso zeroes the extra ones.

**Next:** how to tell whether a model is good, especially when the class of interest is rare — [module 05](../05-model-evaluation/overview.en.md). Feature interactions are in [advanced theory](advanced.en.md).

## Related materials

- [Data preparation](../03-data-preparation/overview.en.md)

## Sources

- [scikit-learn: Linear Models](https://scikit-learn.org/stable/modules/linear_model.html)
- [Google ML Crash Course: Logistic regression](https://developers.google.com/machine-learning/crash-course/logistic-regression)
- [scikit-learn: Lasso](https://scikit-learn.org/stable/modules/generated/sklearn.linear_model.Lasso.html)
