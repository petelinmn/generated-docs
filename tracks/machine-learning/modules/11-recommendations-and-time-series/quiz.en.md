---
title: "Quiz: Recommendations and time series"
lang: en
track: machine-learning
kind: module
doc: quiz
slug: 11-recommendations-and-time-series
part: 3
tags: [machine-learning, recommender-systems, collaborative-filtering, time-series, forecasting]
versions: "Python 3.13; NumPy 2.6; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Quiz: Recommendations and time series

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is collaborative filtering based on?

- A) item descriptions
- B) the behaviour of many people
- C) prices
- D) chance

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is a lag?

<details><summary>Answer</summary>

A past value of the series as a feature.

</details>

## 3. 🟢 What to recommend to a newcomer?

<details><summary>Answer</summary>

Popular items or by features.

</details>

## 4. 🟢 How to split a series?

<details><summary>Answer</summary>

By time: the test is the end.

</details>

## 5. 🟡 Similarity 0 between sencha and assam. What does it mean?

<details><summary>Answer</summary>

No common buyers.

</details>

## 6. 🟡 The model 3.82, "as a week ago" 3.83. Conclusion?

<details><summary>Answer</summary>

The model adds almost nothing; the simple solution is enough.

</details>

## 7. 🟡 Find the mistake: `rolling(7).mean()` without `shift`

<details><summary>Answer</summary>

The current value leaks.
→ [Expert](expert.en.md)

</details>

## 8. 🟡 Which metric accounts for order in a list?

<details><summary>Answer</summary>

NDCG.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What is position bias?

<details><summary>Answer</summary>

Top elements are clicked more regardless of quality.

</details>

## 10. 🔴 How to launch recommendations in a new shop?

<details><summary>Key points of a good answer</summary>

- rules and popular items;
- collecting events;
- item-item as data accumulates;
- an A/B check.

</details>
