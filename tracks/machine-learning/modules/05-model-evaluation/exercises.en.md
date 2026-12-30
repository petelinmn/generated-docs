---
title: "Exercises: Model evaluation"
lang: en
track: machine-learning
kind: module
doc: exercises
slug: 05-model-evaluation
part: 1
tags: [machine-learning, model-evaluation, precision-recall, cross-validation, overfitting]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Exercises: Model evaluation

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Metrics by hand

**Task:** for `y = [1,1,1,0,0,0,0,0]` and `pred = [1,0,0,1,0,0,0,0]` compute precision and recall.

**Expected result:** 0.5 and 0.33.

<details><summary>Hint</summary>

TP, FP, FN first.

</details>

<details><summary>Solution</summary>

```python
y, pred = [1,1,1,0,0,0,0,0], [1,0,0,1,0,0,0,0]
tp = sum(a and b for a, b in zip(y, pred))
print(tp / sum(pred), round(tp / sum(y), 2))
```

</details>

## 2. 🟡 The best threshold

**Task:** go through thresholds from 0.01 to 0.5 and find the cheapest.

**Expected result:** a threshold below 0.5.

<details><summary>Hint</summary>

`np.arange`.

</details>

<details><summary>Solution</summary>

```python
import numpy as np
costs = {t: 20 * ((proba < t) & (y_te == 1)).sum() + ((proba >= t) & (y_te == 0)).sum()
         for t in np.arange(0.01, 0.51, 0.01).round(2)}
print(min(costs, key=costs.get), min(costs.values()))
```

Here the threshold is picked on `X_te` for the sake of the exercise; in real work a separate validation part is needed.

</details>

## 3. 🔴 An interval for a metric

**Task:** estimate a 95% interval of ROC AUC by bootstrap.

**Expected result:** two numbers around 0.825.

<details><summary>Hint</summary>

Sample indices with replacement.

</details>

<details><summary>Solution</summary>

```python
import numpy as np
from sklearn.metrics import roc_auc_score
rng = np.random.default_rng(0)
values = []
for _ in range(500):
    i = rng.integers(0, len(y_te), len(y_te))
    values.append(roc_auc_score(y_te[i], proba[i]))
print(np.percentile(values, [2.5, 97.5]).round(3))
```

</details>
