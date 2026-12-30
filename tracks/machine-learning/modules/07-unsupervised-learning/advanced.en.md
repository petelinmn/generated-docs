---
title: "Unsupervised learning: advanced"
lang: en
track: machine-learning
kind: module
doc: advanced
slug: 07-unsupervised-learning
part: 2
tags: [machine-learning, clustering, k-means, pca, anomaly-detection]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Unsupervised learning: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Other algorithms

| Algorithm | Idea | Feature |
|---|---|---|
| DBSCAN / HDBSCAN | dense regions | no `k`, noise is marked |
| hierarchical | merge the nearest | a dendrogram |
| Gaussian mixture | probabilistic groups | ellipses, soft membership |

## How many components

`PCA(n_components=0.95)` takes as many as needed for 95% of the spread. PCA is sensitive to scale and looks only for linear directions.

## Anomalies

`IsolationForest` uses random cuts; `LocalOutlierFactor` compares density with neighbours; `OneClassSVM` builds a boundary of normal. **Outlier** detection learns on contaminated data, **novelty** detection on clean.

## Stability

Check whether groups persist on other samples and with another `random_state`.

## Best practices

- Describe each cluster by understandable means.
- Scale or choose a metric deliberately.
- Check usefulness by action.

## Common mistakes

- ❌ Clustering one-hot columns without thinking about distance.
- ❌ Treating cluster labels as constant between retrainings.

## Related materials

- [ML in production](../12-ml-in-production/overview.en.md)

## Sources

- [scikit-learn: HDBSCAN](https://scikit-learn.org/stable/modules/clustering.html#hdbscan)
- [scikit-learn: Gaussian mixtures](https://scikit-learn.org/stable/modules/mixture.html)
