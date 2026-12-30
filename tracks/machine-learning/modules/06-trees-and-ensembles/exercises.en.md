---
title: "Exercises: Trees and ensembles"
lang: en
track: machine-learning
kind: module
doc: exercises
slug: 06-trees-and-ensembles
part: 2
tags: [machine-learning, decision-tree, random-forest, gradient-boosting, feature-importance]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Exercises: Trees and ensembles

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A readable tree

**Task:** train a depth-2 tree on the example data and print the rules.

**Expected result:** questions about subscription and days.

<details><summary>Hint</summary>

`export_text`.

</details>

<details><summary>Solution</summary>

```python
tree = DecisionTreeClassifier(max_depth=2, random_state=0).fit(X_tr, y_tr)
print(export_text(tree, feature_names=names))
print(round(tree.score(X_te, y_te), 3))
```

</details>

## 2. 🟡 A curve over depth

**Task:** print quality on training and test for depth 1–12.

**Expected result:** test rises then falls; training only rises.

<details><summary>Hint</summary>

A loop over `max_depth`.

</details>

<details><summary>Solution</summary>

```python
for depth in range(1, 13):
    t = DecisionTreeClassifier(max_depth=depth, random_state=0).fit(X_tr, y_tr)
    print(depth, round(t.score(X_tr, y_tr), 3), round(t.score(X_te, y_te), 3))
```

</details>

## 3. 🔴 Boosting by hand

**Task:** for regression build shallow trees on residuals.

**Expected result:** the error falls with every ten trees.

<details><summary>Hint</summary>

`residual = y - prediction`.

</details>

<details><summary>Solution</summary>

```python
import numpy as np
from sklearn.tree import DecisionTreeRegressor
rng = np.random.default_rng(0)
x = rng.uniform(-3, 3, (200, 1))
y = np.sin(x[:, 0]) + rng.normal(0, 0.1, 200)
prediction = np.full(200, y.mean())
for i in range(1, 51):
    tree = DecisionTreeRegressor(max_depth=2).fit(x, y - prediction)
    prediction += 0.1 * tree.predict(x)
    if i % 10 == 0:
        print(i, round(float(np.mean((y - prediction) ** 2)), 4))
```

</details>
