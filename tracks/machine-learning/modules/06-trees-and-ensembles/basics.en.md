---
title: "Trees and ensembles: basics"
lang: en
track: machine-learning
kind: module
doc: basics
slug: 06-trees-and-ensembles
part: 2
tags: [machine-learning, decision-tree, random-forest, gradient-boosting, feature-importance]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Trees and ensembles: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-linear-models/overview.en.md), [module 05](../05-model-evaluation/overview.en.md) · **Time:** ~3 h

## What this module is about

In the Tea Shop those who ordered often **and** recently return, and subscribers almost always. A linear model adds up features separately and cannot express such "and/or" without hints.

By the end you can read a decision tree, explain the difference between a forest and boosting and check which features really matter.

## The model

A tree is a game of "twenty questions": each question splits buyers into two groups so that answers in each are as uniform as possible. An ensemble is a panel: many different trees vote or take turns correcting one another.

```mermaid
flowchart TB
  A{"subscriber?"} -->|yes| R1["will return"]
  A -->|no| B{"days <= 59.5?"}
  B -->|no| R0["will not"]
  B -->|yes| C{"orders > 4.5?"}
  C -->|yes| R2["will return"]
  C -->|no| R3["will not"]
```

## Key concepts

**A decision tree** is nested conditions of the form "feature ≤ threshold". The end nodes — **leaves** — hold the answer.

**Depth** is the number of questions on the longest path.

**An ensemble** is several models whose answers are combined.

**A random forest**: each tree learns on a random sample of rows and sees a random part of features at each question; answers are averaged. Trees err differently and errors cancel out.

**Gradient boosting**: trees are built one after another, each small and predicting what the previous ones have not yet explained. The **learning rate** sets what share of the correction to accept.

**Permutation importance**: the values of one feature are shuffled and the drop in quality observed. If there is none, the model does not rely on the feature.

## Comparing models

The data holds the rule "(more than 4 orders and silent less than 60 days) or a subscription", after which 10% of answers are flipped at random. There is also a meaningless feature `noise`.

```python
import numpy as np
from sklearn.ensemble import RandomForestClassifier, HistGradientBoostingClassifier
from sklearn.inspection import permutation_importance
from sklearn.linear_model import LogisticRegression
from sklearn.model_selection import train_test_split
from sklearn.tree import DecisionTreeClassifier, export_text

# Return depends on a combination: frequent AND recent, or a subscriber
rng = np.random.default_rng(5)
n = 4000
orders = rng.integers(1, 15, n)
days = rng.integers(1, 180, n)
subscriber = (rng.random(n) < 0.15).astype(int)
noise = rng.random(n)
returned = (((orders > 4) & (days < 60)) | (subscriber == 1)).astype(int)
flip = rng.random(n) < 0.1
returned[flip] = 1 - returned[flip]
X = np.column_stack([orders, days, subscriber, noise])
names = ["orders", "days", "subscriber", "noise"]
X_tr, X_te, y_tr, y_te = train_test_split(X, returned, random_state=0)

small = DecisionTreeClassifier(max_depth=3, random_state=0).fit(X_tr, y_tr)
print(export_text(small, feature_names=names))
models = {
    "logistic regression": LogisticRegression(max_iter=1000),
    "tree, no limit": DecisionTreeClassifier(random_state=0),
    "tree, depth 3": small,
    "random forest": RandomForestClassifier(min_samples_leaf=5, random_state=0),
    "gradient boosting": HistGradientBoostingClassifier(max_depth=3, learning_rate=0.1, random_state=0),
}
for name, model in models.items():
    model.fit(X_tr, y_tr)
    print(f"{name:20} train {model.score(X_tr, y_tr):.3f}  test {model.score(X_te, y_te):.3f}")

forest = models["random forest"]
result = permutation_importance(forest, X_te, y_te, n_repeats=10, random_state=0)
print("permutation importance:", {k: round(float(v), 3) for k, v in zip(names, result.importances_mean)})
```

```text
|--- subscriber <= 0.50
|   |--- days <= 59.50
|   |   |--- orders <= 4.50
|   |   |   |--- class: 0
|   |   |--- orders >  4.50
|   |   |   |--- class: 1
|   |--- days >  59.50
|   |   |--- noise <= 0.99
|   |   |   |--- class: 0
|   |   |--- noise >  0.99
|   |   |   |--- class: 0
|--- subscriber >  0.50
|   |--- days <= 146.50
|   |   |--- orders <= 6.50
|   |   |   |--- class: 1
|   |   |--- orders >  6.50
|   |   |   |--- class: 1
|   |--- days >  146.50
|   |   |--- orders <= 3.50
|   |   |   |--- class: 1
|   |   |--- orders >  3.50
|   |   |   |--- class: 1

logistic regression  train 0.847  test 0.841
tree, no limit       train 1.000  test 0.828
tree, depth 3        train 0.899  test 0.908
random forest        train 0.899  test 0.908
gradient boosting    train 0.899  test 0.908
permutation importance: {'orders': 0.096, 'days': 0.247, 'subscriber': 0.152, 'noise': 0.0}
```

Reading it:

- The depth-3 tree recovered the built-in rule: thresholds of 59.5 days and 4.5 orders. The subscriber branch always answers 1.
- In the "long silent" branch the tree asked about `noise`, but both leaves give the same answer: the question changed nothing.
- The linear model scores 0.841: a rule with "and" is beyond it.
- The unlimited tree: 1.000 on training and 0.828 on test — it learned the flipped answers.
- The small tree, forest and boosting give 0.908. One cannot do better: 10% of answers are random, the ceiling is about 0.9.
- Shuffling `noise` did not change quality (0.0): the model does not rely on it. The most important feature is `days`.

The rule here is simple and one tree matches the ensembles. On real data with hundreds of weak dependencies ensembles are usually noticeably better.

## Forest or boosting

| Property | Random forest | Gradient boosting |
|---|---|---|
| trees | independent, deep | sequential, shallow |
| reduces | variance | bias |
| tuning | hardly needed | rate, number of trees, depth matter |
| overfitting as trees are added | does not grow | grows |
| quality after tuning | good | usually better |

## When to use it

They suit tables: no scaling needed, outliers in features hardly matter, thresholds are found automatically. They do not suit continuing a trend beyond the data: a tree answers with values seen in training. For pictures and text — [neural networks](../09-neural-networks/overview.en.md). When a decision must be explained by one formula — a [linear model](../04-linear-models/overview.en.md) or a small tree.

## Try it yourself

<details>
<summary>Remove the flipping of 10% of answers.</summary>

The tree and ensembles give almost 1.0: the rule is expressed by a tree exactly.

</details>

<details>
<summary>Set <code>max_depth=1</code>.</summary>

One question remains — about the subscription or days; quality drops noticeably.

</details>

<details>
<summary>Add a copy of <code>days</code> as a feature and compute importance.</summary>

Importance splits between the copies and each looks less important.

</details>

## Beginner mistakes

- ❌ A tree without a depth limit as the final model.
- ❌ Taking a forest's `feature_importances_` as truth: it favours features with many values.
- ❌ Scaling features and expecting improvement.
- ❌ Expecting a tree to extrapolate.

## Summary

- A tree is readable thresholds and "and/or".
- One big tree overfits, ensembles are steadier.
- A forest averages, boosting corrects.
- Importance is checked by permutation on the test.

**Next:** often there are no answers at all, yet the buyers' structure has to be understood — [module 07](../07-unsupervised-learning/overview.en.md). Boosting settings are in [advanced theory](advanced.en.md).

## Related materials

- [Algorithms: trees](../../../algorithms/overview.en.md)

## Sources

- [scikit-learn: Decision Trees](https://scikit-learn.org/stable/modules/tree.html)
- [scikit-learn: Ensembles](https://scikit-learn.org/stable/modules/ensemble.html)
- [scikit-learn: Permutation importance](https://scikit-learn.org/stable/modules/permutation_importance.html)
