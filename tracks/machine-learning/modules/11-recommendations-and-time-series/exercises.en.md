---
title: "Exercises: Recommendations and time series"
lang: en
track: machine-learning
kind: module
doc: exercises
slug: 11-recommendations-and-time-series
part: 3
tags: [machine-learning, recommender-systems, collaborative-filtering, time-series, forecasting]
versions: "Python 3.13; NumPy 2.6; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Exercises: Recommendations and time series

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Similarity of mint

**Task:** print the two teas most similar to mint.

**Expected result:** sencha among them.

<details><summary>Hint</summary>

Index 4.

</details>

<details><summary>Solution</summary>

```python
print([teas[i] for i in np.argsort(-similarity[4])[1:3]])
```

</details>

## 2. 🟡 A rolling check

**Task:** compute the model's MAE on five consecutive segments.

**Expected result:** values around 4.

<details><summary>Hint</summary>

`TimeSeriesSplit`.

</details>

<details><summary>Solution</summary>

```python
from sklearn.model_selection import TimeSeriesSplit, cross_val_score
scores = -cross_val_score(LinearRegression(), X, target, cv=TimeSeriesSplit(n_splits=5, test_size=30),
                          scoring="neg_mean_absolute_error")
print(scores.round(2))
```

</details>

## 3. 🔴 The day of week

**Task:** add a one-hot day of week to the series model.

**Expected result:** an error no worse than 3.82.

<details><summary>Hint</summary>

`np.eye(7)[rows % 7]`.

</details>

<details><summary>Solution</summary>

```python
X2 = np.column_stack([X, np.eye(7)[rows % 7]])
m = LinearRegression().fit(X2[:split], target[:split])
print(round(float(mae(m.predict(X2[split:]))), 2))
```

</details>
