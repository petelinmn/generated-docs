---
title: "Exercises: Unsupervised learning"
lang: en
track: machine-learning
kind: module
doc: exercises
slug: 07-unsupervised-learning
part: 2
tags: [machine-learning, clustering, k-means, pca, anomaly-detection]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Exercises: Unsupervised learning

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Centres in original units

**Task:** print the centres of the three clusters in orders and euros.

**Expected result:** three pairs of numbers.

<details><summary>Hint</summary>

The scaler's `inverse_transform`.

</details>

<details><summary>Solution</summary>

```python
scaler = StandardScaler().fit(X)
print(scaler.inverse_transform(km.cluster_centers_).round(1))
```

</details>

## 2. 🟡 Units

**Task:** convert the basket to cents and compare cluster sizes with and without scaling.

**Expected result:** with scaling 30, 150, 200; without it 14, 16, 350.

<details><summary>Hint</summary>

`np.bincount`.

</details>

<details><summary>Solution</summary>

```python
cents = X * [1, 100]
for data in (StandardScaler().fit_transform(cents), cents):
    labels = KMeans(n_clusters=3, n_init=10, random_state=0).fit_predict(data)
    print(sorted(np.bincount(labels).tolist()))
```

</details>

## 3. 🔴 A new buyer

**Task:** assign a new buyer (18 orders, basket 20) to a segment.

**Expected result:** the regular segment.

<details><summary>Hint</summary>

One pipeline for scaling and k-means.

</details>

<details><summary>Solution</summary>

```python
from sklearn.pipeline import make_pipeline
pipe = make_pipeline(StandardScaler(), KMeans(n_clusters=3, n_init=10, random_state=0)).fit(X)
label = pipe.predict([[18, 20]])[0]
print(label, X[pipe[-1].labels_ == label].mean(axis=0).round(1))
```

</details>
