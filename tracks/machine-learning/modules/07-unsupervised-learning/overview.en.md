---
title: "Unsupervised learning"
lang: en
track: machine-learning
kind: module
doc: overview
slug: 07-unsupervised-learning
part: 2
levels: [1, 2, 3, 4]
tags: [machine-learning, clustering, k-means, pca, anomaly-detection]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Unsupervised learning

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

When there are no right answers, structure can still be looked for: groups of similar objects, a few main directions instead of many columns and objects unlike the rest.

## Key ideas

- Clustering splits objects by distance, so scale decides everything.
- A person chooses the number of groups, metrics only hint.
- PCA replaces correlated columns with fewer.
- An anomaly is what is easy to separate from the rest.

## Minimal example

```python
labels = KMeans(n_clusters=3, n_init=10).fit_predict(Z)
```

## When you need it

- ✅ Data exploration, segments, compression, suspicious records.
- ❌ There are answers to predict — take supervised learning.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | k-means clustering, choosing the number of groups, PCA, anomaly detection |
| [2. Advanced](advanced.en.md) | DBSCAN, hierarchical clustering, mixtures |
| [3. Expert](expert.en.md) | properties of the algorithms, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn machine-learning 07-unsupervised-learning level 5` |
| 6. Tests | not generated yet — `/learn machine-learning 07-unsupervised-learning level 6` |

## Related materials

- Before: [02 · The math minimum](../02-math-minimum/overview.en.md), [03 · Data preparation](../03-data-preparation/overview.en.md)
- Next: [08 · Features and pipelines](../08-feature-engineering-and-pipelines/overview.en.md)
