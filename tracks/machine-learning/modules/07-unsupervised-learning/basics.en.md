---
title: "Unsupervised learning: basics"
lang: en
track: machine-learning
kind: module
doc: basics
slug: 07-unsupervised-learning
part: 2
tags: [machine-learning, clustering, k-means, pca, anomaly-detection]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Unsupervised learning: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-data-preparation/overview.en.md) · **Time:** ~3 h

## What this module is about

The Tea Shop wants to write different letters to different buyers, but nobody labelled who belongs to which type. In the [previous modules](../06-trees-and-ensembles/basics.en.md) there were always right answers; here there are none.

By the end you can split objects into groups and check whether they make sense, reduce the number of columns and find unusual records.

## The model

Buttons scattered on a table are sorted into heaps without instructions: by what is "near" in colour and size. What counts as near is decided by the sorter — and the heaps depend on it.

```mermaid
flowchart TB
  D["data without answers"] --> K["clustering: groups"]
  D --> P["PCA: fewer columns"]
  D --> A["anomaly detection: odd rows"]
```

## Key concepts

**Unsupervised learning** is looking for structure when there is no target.

**A cluster** is a group of objects more similar to one another than to the rest.

**k-means** is an algorithm: choose `k` centres, assign each object to the nearest, move the centres to the middle of their objects, repeat until nothing changes.

**Inertia** is the sum of squared distances to one's own centre. It always falls as `k` grows.

**Silhouette** is how much closer an object is to its own group than to the neighbouring one: from −1 to 1, higher is better.

**PCA** (principal component analysis) finds new axes along which the data differ most. The first few often keep nearly all the information.

**An anomaly** is an object unlike the majority.

## Buyer segments

```python
import numpy as np
from sklearn.cluster import KMeans
from sklearn.metrics import silhouette_score
from sklearn.preprocessing import StandardScaler

# Three kinds of buyers: (orders per year, average basket)
rng = np.random.default_rng(6)
rare = rng.normal([2, 15], [1, 3], (200, 2))
regular = rng.normal([20, 18], [3, 3], (150, 2))
wholesale = rng.normal([6, 120], [2, 15], (30, 2))
X = np.vstack([rare, regular, wholesale])
Z = StandardScaler().fit_transform(X)

for k in (2, 3, 4, 5):
    km = KMeans(n_clusters=k, n_init=10, random_state=0).fit(Z)
    print(f"k={k}: inertia {km.inertia_:6.1f}, silhouette {silhouette_score(Z, km.labels_):.2f}")

km = KMeans(n_clusters=3, n_init=10, random_state=0).fit(Z)
for c in range(3):
    group = X[km.labels_ == c]
    print(f"cluster {c}: {len(group):3} buyers, orders {group[:, 0].mean():4.1f}, basket {group[:, 1].mean():5.1f}")
```

```text
k=2: inertia  389.5, silhouette 0.70
k=3: inertia   30.8, silhouette 0.86
k=4: inertia   22.2, silhouette 0.71
k=5: inertia   15.6, silhouette 0.69
cluster 0: 150 buyers, orders 20.1, basket  17.6
cluster 1: 200 buyers, orders  2.0, basket  15.2
cluster 2:  30 buyers, orders  6.2, basket 118.1
```

Reading it:

- Inertia falls sharply up to `k=3` and hardly changes afterwards — the "elbow".
- Silhouette is also highest at 3.
- Three groups are found: rare with a small basket, regular and wholesale. A person names them after looking at the means.
- The features were standardized first so that the result does not depend on units (euros or cents).

The groups here were made on purpose and are well separated. In real data boundaries are blurred and there may be no "right" number of groups.

## Fewer columns and odd records

```python
import numpy as np
from sklearn.decomposition import PCA
from sklearn.ensemble import IsolationForest

# Five measurements that are driven by two hidden factors
rng = np.random.default_rng(7)
factors = rng.normal(size=(500, 2))
mixing = np.array([[1.0, 0.0], [0.9, 0.1], [0.0, 1.0], [0.1, 0.9], [0.5, 0.5]])
X = factors @ mixing.T + rng.normal(0, 0.1, (500, 5))

pca = PCA().fit(X)
print("explained variance:", np.round(pca.explained_variance_ratio_, 3))
print("shape after PCA(2):", PCA(n_components=2).fit_transform(X).shape)

# Anomalies: three strange orders added to ordinary ones (items, sum)
orders = np.vstack([rng.normal([3, 40], [1, 10], (300, 2)), [[40, 45], [3, 900], [30, 800]]])
forest = IsolationForest(contamination=0.01, random_state=0).fit(orders)
flagged = np.where(forest.predict(orders) == -1)[0]
print("flagged rows:", flagged.tolist())
```

```text
explained variance: [0.622 0.37  0.003 0.003 0.002]
shape after PCA(2): (500, 2)
flagged rows: [200, 300, 301, 302]
```

Reading it:

- Five columns are produced by two hidden factors. The first two components explain 99% of the spread — the rest is noise.
- `IsolationForest` splits data by random cuts: an unusual object is separated in few steps.
- Rows 300–302 are the planted strange orders. Row 200 is ordinary: `contamination=0.01` requires marking about 1% of rows, and the algorithm added a fourth. A person sets the share of anomalies.

## When to use what

| Task | Method | Alternative |
|---|---|---|
| round groups of similar size | k-means | — |
| groups of complex shape, with noise | DBSCAN, HDBSCAN | — |
| compress correlated numbers | PCA | selecting columns |
| a picture of high-dimensional data | PCA, t-SNE, UMAP | — |
| rare unusual records without examples | IsolationForest | threshold rules |
| there are examples of fraud | [classification](../05-model-evaluation/overview.en.md) | — |

The value of clusters is checked by use: does the behaviour of groups differ and can one act differently.

## Try it yourself

<details>
<summary>Give the basket in cents (<code>X * [1, 100]</code>) and do not scale.</summary>

Differences in the basket become hundreds of times larger than differences in the number of orders: rare and regular buyers merge into one cluster of 350 and wholesale splits in two.

</details>

<details>
<summary>Set <code>n_clusters=6</code>.</summary>

The algorithm obediently gives six groups, splitting the real ones: it does not report that there are not that many.

</details>

<details>
<summary>Set <code>contamination=0.05</code>.</summary>

About 15 rows are marked, many of them ordinary.

</details>

## Beginner mistakes

- ❌ Clustering unscaled features.
- ❌ Choosing `k` by inertia, "the smaller the better".
- ❌ Treating clusters as objectively existing.
- ❌ Reading distances on t-SNE as real.

## Summary

- k-means groups by closeness; `k` is given in advance.
- Silhouette and the "elbow" help but do not decide.
- PCA compresses correlated data.
- Anomaly detection needs a given share and a human check.

**Next:** raw columns are rarely convenient for a model — [module 08](../08-feature-engineering-and-pipelines/overview.en.md). DBSCAN and mixtures are in [advanced theory](advanced.en.md).

## Related materials

- [Algorithms](../../../algorithms/overview.en.md)

## Sources

- [scikit-learn: Clustering](https://scikit-learn.org/stable/modules/clustering.html)
- [scikit-learn: PCA](https://scikit-learn.org/stable/modules/decomposition.html#pca)
- [scikit-learn: Novelty and Outlier Detection](https://scikit-learn.org/stable/modules/outlier_detection.html)
