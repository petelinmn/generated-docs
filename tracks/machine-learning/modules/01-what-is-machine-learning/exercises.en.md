---
title: "Exercises: What machine learning is"
lang: en
track: machine-learning
kind: module
doc: exercises
slug: 01-what-is-machine-learning
part: 1
tags: [machine-learning, supervised-learning, baseline, generalization]
versions: "Python 3.13; scikit-learn 1.10; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Exercises: What machine learning is

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A baseline

**Task:** compute the accuracy of answering with the most frequent class for `y = [0, 0, 1, 0, 1]`.

**Expected result:** 0.6.

<details><summary>Hint</summary>

The share of the majority.

</details>

<details><summary>Solution</summary>

```python
y = [0, 0, 1, 0, 1]
majority = max(set(y), key=y.count)
print(sum(v == majority for v in y) / len(y))
```

</details>

## 2. 🟡 Framing

**Task:** for "which buyers will subscribe" write down the object, the target, three features and the action on a prediction.

**Expected result:** all features are known before the subscription.

<details><summary>Hint</summary>

Start from the moment of prediction.

</details>

<details><summary>Solution</summary>

Object — a buyer without a subscription on the 1st of a month. Target — subscribed within the next 30 days. Features: orders in 90 days, share of repeated varieties, days since the last order. Action — show an offer to those with a high probability.

</details>

## 3. 🔴 Overfitting by hand

**Task:** in the first example of the module replace the model with an unlimited decision tree and compare quality on training and test; then set `max_depth=3`.

**Expected result:** a gap without the limit and a small gap with it.

<details><summary>Hint</summary>

`DecisionTreeClassifier(max_depth=...)`.

</details>

<details><summary>Solution</summary>

```python
from sklearn.tree import DecisionTreeClassifier

for depth in (None, 3):
    tree = DecisionTreeClassifier(max_depth=depth, random_state=0).fit(X_train, y_train)
    print(depth, tree.score(X_train, y_train), tree.score(X_test, y_test))
```

Limiting the depth keeps the tree from memorising individual buyers.

</details>
