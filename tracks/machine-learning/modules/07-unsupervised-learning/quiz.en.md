---
title: "Quiz: Unsupervised learning"
lang: en
track: machine-learning
kind: module
doc: quiz
slug: 07-unsupervised-learning
part: 2
tags: [machine-learning, clustering, k-means, pca, anomaly-detection]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Quiz: Unsupervised learning

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How does unsupervised learning differ?

- A) less data
- B) there are no right answers
- C) no features are needed
- D) always neural networks

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What happens to inertia as `k` grows?

<details><summary>Answer</summary>

It always falls.

</details>

## 3. 🟢 Why PCA?

<details><summary>Answer</summary>

Fewer columns while keeping the spread.

</details>

## 4. 🟢 Who names clusters?

<details><summary>Answer</summary>

A person.

</details>

## 5. 🟡 Silhouette 0.70; 0.86; 0.71 for `k` = 2, 3, 4. What to choose?

<details><summary>Answer</summary>

3.

</details>

## 6. 🟡 What does `contamination` set?

<details><summary>Answer</summary>

The share of objects marked anomalous.

</details>

## 7. 🟡 Groups of any shape and noise are needed. Which algorithm?

<details><summary>Answer</summary>

DBSCAN/HDBSCAN.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: k-means over `[id, orders, basket]`

<details><summary>Answer</summary>

The identifier takes part in distance; no scaling.

</details>

## 9. 🔴 Does PCA scale features itself?

<details><summary>Answer</summary>

No, it only centres.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How to make sure segments are useful?

<details><summary>Key points of a good answer</summary>

- stability across samples;
- distinct behaviour;
- an experiment with different actions.

</details>
