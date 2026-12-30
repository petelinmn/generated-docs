---
title: "Exercises: Linear models"
lang: en
track: machine-learning
kind: module
doc: exercises
slug: 04-linear-models
part: 1
tags: [machine-learning, linear-regression, logistic-regression, regularization, gradient-descent]
versions: "Python 3.13; scikit-learn 1.10; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Exercises: Linear models

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A line through points

**Task:** find `w` and `b` for points (1, 7), (2, 9), (3, 11).

**Expected result:** 2 and 5.

<details><summary>Hint</summary>

`LinearRegression`.

</details>

<details><summary>Solution</summary>

```python
from sklearn.linear_model import LinearRegression
m = LinearRegression().fit([[1], [2], [3]], [7, 9, 11])
print(m.coef_.round(2), round(float(m.intercept_), 2))
```

</details>

## 2. 🟡 A threshold in days

**Task:** from the weights of the example find the day after which the return probability is below 0.2.

**Expected result:** about 70.

<details><summary>Hint</summary>

`w·d + b = ln(p / (1 − p))`.

</details>

<details><summary>Solution</summary>

```python
import numpy as np
print(round(float((np.log(0.2 / 0.8) - b) / w)))
```

</details>

## 3. 🔴 Tuning the penalty

**Task:** choose `alpha` for lasso by cross-validation on the example data and print non-zero weights.

**Expected result:** the two main features with large weights.

<details><summary>Hint</summary>

`LassoCV`.

</details>

<details><summary>Solution</summary>

```python
import numpy as np
from sklearn.linear_model import LassoCV
m = LassoCV(cv=5, random_state=0).fit(X, y)
print(round(float(m.alpha_), 3), {i: round(float(w), 2) for i, w in enumerate(m.coef_) if abs(w) > 1e-8})
```

</details>
