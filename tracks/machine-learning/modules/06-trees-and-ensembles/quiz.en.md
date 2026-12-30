---
title: "Quiz: Trees and ensembles"
lang: en
track: machine-learning
kind: module
doc: quiz
slug: 06-trees-and-ensembles
part: 2
tags: [machine-learning, decision-tree, random-forest, gradient-boosting, feature-importance]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Quiz: Trees and ensembles

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is in a leaf of a tree?

- A) a question
- B) an answer
- C) a feature weight
- D) a threshold

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How are the trees of a forest combined?

<details><summary>Answer</summary>

By averaging or voting.

</details>

## 3. 🟢 1.000 on training and 0.83 on test. What is it?

<details><summary>Answer</summary>

Overfitting.

</details>

## 4. 🟢 What does a permutation importance of 0.0 mean?

<details><summary>Answer</summary>

The model does not rely on the feature.

</details>

## 5. 🟡 Why is a linear model worse on a rule with "and"?

<details><summary>Answer</summary>

It adds features separately.

</details>

## 6. 🟡 What does boosting reduce?

<details><summary>Answer</summary>

Primarily bias.

</details>

## 7. 🟡 Is `SimpleImputer` needed before `HistGradientBoosting`?

<details><summary>Answer</summary>

No, it accepts `NaN`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: forecasting a growing shop's revenue with a random forest on the month number

<details><summary>Answer</summary>

A forest will not continue the trend.

</details>

## 9. 🔴 How is boosting like gradient descent?

<details><summary>Answer</summary>

Each tree is a step along the negative gradient in the space of predictions.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How to explain to a client a refusal made by an ensemble?

<details><summary>Key points of a good answer</summary>

- decomposition of the prediction (SHAP) or a simpler model;
- an explanation of the model is not a cause in real life.

</details>
