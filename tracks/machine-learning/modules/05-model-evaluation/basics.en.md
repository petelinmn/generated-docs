---
title: "Model evaluation: basics"
lang: en
track: machine-learning
kind: module
doc: basics
slug: 05-model-evaluation
part: 1
tags: [machine-learning, model-evaluation, precision-recall, cross-validation, overfitting]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Model evaluation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-what-is-machine-learning/overview.en.md), [module 04](../04-linear-models/overview.en.md) · **Time:** ~3 h

## What this module is about

The Tea Shop looks for fraudulent orders. The model reports 98% right answers. The director is pleased, while fraudsters get through: answering "honest" always gives the same 98%.

By the end you can read a confusion matrix, choose a threshold by the cost of mistakes, apply cross-validation and see overfitting.

## The model: a guard at the door

A guard can err in two ways: stop an honest person or let a thief pass. Stopping everyone, the guard catches every thief and drives buyers away. Stopping nobody, offends nobody and catches nobody. Setting the strictness is the threshold.

```mermaid
flowchart LR
  P["model: probability"] --> T{"above threshold?"}
  T -->|yes| F["flagged: TP or FP"]
  T -->|no| H["passed: TN or FN"]
```

## Key concepts

With two classes every answer falls into one of four cells of the **confusion matrix**:

| | Flagged | Not flagged |
|---|---|---|
| **Fraudster** | TP — caught | FN — missed |
| **Honest** | FP — false alarm | TN — passed |

**Accuracy** is the share of right answers, `(TP + TN) / all`.

**Precision** is the share of real fraudsters among the flagged: can the alarm be trusted.

**Recall** is the share of caught among all fraudsters: how much was not missed.

**ROC AUC** is the probability that a random positive object gets a higher score than a random negative one. 0.5 is guessing, 1 a perfect ordering. It does not depend on the threshold.

**Cross-validation**: the data is split into `k` parts and `k` times a model is trained on all but one and checked on it. This gives `k` estimates: both the mean and the spread are visible.

**Overfitting** — good on training, poor on the check. **Underfitting** — poor on both.

## A rare class and a threshold

A missed fraudster costs 20, a false alarm (a call to the buyer) 1.

```python
import numpy as np
from sklearn.dummy import DummyClassifier
from sklearn.linear_model import LogisticRegression
from sklearn.metrics import confusion_matrix, precision_score, recall_score, roc_auc_score
from sklearn.model_selection import train_test_split

# Fraud: about 2% of orders
rng = np.random.default_rng(3)
n = 20000
amount = rng.exponential(30, n)
new_account = (rng.random(n) < 0.2).astype(int)
p = 1 / (1 + np.exp(-(-5.5 + 0.02 * amount + 2.0 * new_account)))
fraud = (rng.random(n) < p).astype(int)
X = np.column_stack([amount, new_account])
X_tr, X_te, y_tr, y_te = train_test_split(X, fraud, test_size=0.5, random_state=0, stratify=fraud)

print(f"share of fraud in test: {y_te.mean():.3f}")
dummy = DummyClassifier().fit(X_tr, y_tr)
print(f"always 'honest': accuracy {dummy.score(X_te, y_te):.3f}, recall {recall_score(y_te, dummy.predict(X_te)):.2f}")

model = LogisticRegression().fit(X_tr, y_tr)
proba = model.predict_proba(X_te)[:, 1]
print(f"ROC AUC: {roc_auc_score(y_te, proba):.3f}")
for threshold in (0.5, 0.1, 0.03):
    pred = proba >= threshold
    tn, fp, fn, tp = confusion_matrix(y_te, pred).ravel()
    print(f"threshold {threshold:<4}: tp={tp:4} fp={fp:5} fn={fn:4} precision={precision_score(y_te, pred):.2f} "
          f"recall={recall_score(y_te, pred):.2f} cost={20 * fn + 1 * fp}")
```

```text
share of fraud in test: 0.021
always 'honest': accuracy 0.980, recall 0.00
ROC AUC: 0.825
threshold 0.5 : tp=   8 fp=    0 fn= 197 precision=1.00 recall=0.04 cost=3940
threshold 0.1 : tp=  61 fp=  198 fn= 144 precision=0.24 recall=0.30 cost=3078
threshold 0.03: tp= 142 fp= 2071 fn=  63 precision=0.06 recall=0.69 cost=3331
```

Reading it:

- Always "honest": 98% right and not one caught.
- ROC AUC 0.825: the model orders orders by suspicion reasonably well, although at a threshold of 0.5 this is invisible — only 8 are flagged.
- Threshold 0.1: 61 caught, 198 false. Threshold 0.03: 142 caught, but already 2071 false.
- Recall rises, precision falls — they move in opposite directions.
- The lowest total cost of the three is at 0.1. A different cost of a call would give a different threshold.

The threshold is a business decision, not a property of the model. It should be chosen on a validation part, not on the final test.

## Overfitting and choosing complexity

The dependence is smooth and there are only 30 points. The models differ by polynomial degree: the higher it is, the more winding the curve.

```python
import numpy as np
from sklearn.linear_model import LinearRegression
from sklearn.model_selection import KFold, cross_val_score
from sklearn.pipeline import make_pipeline
from sklearn.preprocessing import PolynomialFeatures, StandardScaler

# Noisy smooth dependence, few points
rng = np.random.default_rng(4)
x = rng.uniform(-3, 3, 30).reshape(-1, 1)
y = np.sin(x[:, 0]) + rng.normal(0, 0.3, 30)
folds = KFold(n_splits=5, shuffle=True, random_state=0)

print("degree  train MSE  cv MSE")
for degree in (1, 3, 5, 15):
    model = make_pipeline(PolynomialFeatures(degree), StandardScaler(), LinearRegression())
    train = np.mean((model.fit(x, y).predict(x) - y) ** 2)
    cv = -cross_val_score(model, x, y, cv=folds, scoring="neg_mean_squared_error")
    print(f"{degree:6}  {train:9.3f}  {cv.mean():.3f}")
```

```text
degree  train MSE  cv MSE
     1      0.185  0.202
     3      0.054  0.071
     5      0.054  0.084
    15      0.046  2684.781
```

Reading it:

- Degree 1 (a straight line): the error is large on both training and check — underfitting.
- Degree 3: the check error is minimal.
- Degrees 5 and 15: no worse or better on training points, worse on the check, catastrophically so at 15: between the points the curve flies off.
- The training error only falls as complexity grows, so a model cannot be chosen by it.

## Which metric to take

| Task | Metric |
|---|---|
| classes roughly equal, mistakes equally bad | accuracy |
| a rare class | precision and recall, area under the PR curve |
| compare the ability to order | ROC AUC |
| honest probabilities are needed | log loss, Brier score |
| regression, errors in clear units | MAE |
| regression, large misses unacceptable | RMSE |

## When to use what

Plenty of data — one split into training, validation and test. Little — cross-validation. Data over time — check on a later period.

## Try it yourself

<details>
<summary>Make a missed fraudster 200 times as costly as a false alarm.</summary>

The threshold 0.03 becomes the best: better to call a lot than to miss.

</details>

<details>
<summary>Raise the number of points in the second example to 3000.</summary>

The difference between training and check nearly vanishes even for degree 15: with much data it is hard to overfit.

</details>

<details>
<summary>Remove <code>shuffle=True</code> from <code>KFold</code>.</summary>

Here `x` is not sorted and the estimates change a little; on sorted data the parts would come from different regions and the check error would rise sharply.

</details>

## Beginner mistakes

- ❌ Accuracy with a rare class.
- ❌ Choosing the model and threshold on the test.
- ❌ Reporting one number without a spread.
- ❌ Treating 0.5 as the natural threshold.

## Summary

- The four cells of the matrix explain all classification metrics.
- The cost of mistakes sets the threshold.
- Choose a model by the check, not by training.
- The test is used once, at the end.

**Next:** a linear model sees only straight boundaries — [module 06](../06-trees-and-ensembles/overview.en.md). PR curves and calibration are in [advanced theory](advanced.en.md).

## Related materials

- [What machine learning is](../01-what-is-machine-learning/overview.en.md)

## Sources

- [scikit-learn: Metrics and scoring](https://scikit-learn.org/stable/modules/model_evaluation.html)
- [scikit-learn: Cross-validation](https://scikit-learn.org/stable/modules/cross_validation.html)
- [Google ML Crash Course: Classification](https://developers.google.com/machine-learning/crash-course/classification)
