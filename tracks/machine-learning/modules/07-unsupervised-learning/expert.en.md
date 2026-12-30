---
title: "Unsupervised learning: expert"
lang: en
track: machine-learning
kind: module
doc: expert
slug: 07-unsupervised-learning
part: 2
tags: [machine-learning, clustering, k-means, pca, anomaly-detection]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Unsupervised learning: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## k-means inside

Lloyd's algorithm alternates assignment and recomputing centres; no step increases inertia, but it converges to a local minimum. `k-means++` chooses spread-out initial centres, `n_init` repeats the run.

## PCA and SVD

PCA is the singular value decomposition of the centred matrix. Components are orthogonal, the share of spread is given by squared singular values.

## The curse of dimensionality

In high-dimensional spaces the distances to the nearest and farthest neighbour converge, and distance-based clustering loses meaning without reducing dimensions.

## Evaluation without answers

Silhouette, Davies–Bouldin, Calinski–Harabasz favour convex groups. If reference labels exist for part of the data — the adjusted Rand index.

## Gotchas

- Cluster numbers are arbitrary.
- PCA subtracts the mean but does not scale.
- The sign of a component is arbitrary.
- Categories combine poorly with Euclidean distance.
- DBSCAN is sensitive to `eps`.

## Trade-offs

k-means is fast and simple but assumes balls; density methods are more flexible but harder to tune.

## Code review

Bad:

```python
df["segment"] = KMeans(n_clusters=4).fit_predict(df)
send_offer(df[df.segment == 2])
```

Comments: raw features and possibly identifiers; number 2 changes after retraining; no `random_state`.

Better: choose and scale features, save the trained pipeline, name a segment by its means.

## Code review checklist

- Are features scaled?
- How was `k` chosen?
- Are cluster numbers not hard-coded?
- Is the result reproducible?

## Interview questions

**1. How does k-means work?**

<details><summary>Answer</summary>

Assigning to centres and recomputing centres in turn.

</details>

**2. How to choose `k`?**

<details><summary>Answer</summary>

Elbow, silhouette and meaning.

</details>

**3. Why scale?**

<details><summary>Answer</summary>

Distances depend on units.

</details>

**4. What does PCA do?**

<details><summary>Answer</summary>

Finds axes of greatest spread.

</details>

**5. How does DBSCAN differ?**

<details><summary>Answer</summary>

Density, no `k`, there is noise.

</details>

**6. How to evaluate clusters without answers?**

<details><summary>Answer</summary>

Silhouette and checking usefulness.

</details>

**7. The idea of IsolationForest?**

<details><summary>Answer</summary>

Anomalies are isolated in fewer cuts.

</details>

**8. Does k-means guarantee an optimum?**

<details><summary>Answer</summary>

No, a local one.

</details>

**9. Why PCA before clustering?**

<details><summary>Answer</summary>

To remove noise and redundancy.

</details>

**10. Outliers versus novelty?**

<details><summary>Answer</summary>

Training on contaminated or clean data.

</details>

**11. Can labels of two runs be compared?**

<details><summary>Answer</summary>

Only with invariant metrics.

</details>

## Cheat sheet

- Scale → k-means → silhouette and means; PCA to compress.

## Related materials

- [Recommendations](../11-recommendations-and-time-series/overview.en.md)

## Sources

- [scikit-learn: KMeans](https://scikit-learn.org/stable/modules/generated/sklearn.cluster.KMeans.html)
- [scikit-learn: IsolationForest](https://scikit-learn.org/stable/modules/generated/sklearn.ensemble.IsolationForest.html)
