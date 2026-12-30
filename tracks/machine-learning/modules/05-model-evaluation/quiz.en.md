---
title: "Quiz: Model evaluation"
lang: en
track: machine-learning
kind: module
doc: quiz
slug: 05-model-evaluation
part: 1
tags: [machine-learning, model-evaluation, precision-recall, cross-validation, overfitting]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Quiz: Model evaluation

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is recall?

- A) the share of right ones among the flagged
- B) the share caught among all positives
- C) the share of right answers
- D) the area under a curve

<details><summary>Answer</summary>

**B.** Option A is precision.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 The threshold was lowered. What usually happens to recall?

<details><summary>Answer</summary>

It rises.

</details>

## 3. 🟢 2% positives, accuracy 98%. An achievement?

<details><summary>Answer</summary>

No: answering "no" gives that.

</details>

## 4. 🟢 How many times is a model trained in 5-fold cross-validation?

<details><summary>Answer</summary>

Five.

</details>

## 5. 🟡 TP=60, FP=40, FN=20. Precision and recall?

<details><summary>Answer</summary>

0.60 and 0.75.

</details>

## 6. 🟡 Training 0.046, check 2684. What is it?

<details><summary>Answer</summary>

Severe overfitting.

</details>

## 7. 🟡 Which split for several orders of one buyer?

<details><summary>Answer</summary>

A group split.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: the threshold is chosen on the test and quality measured there

<details><summary>Answer</summary>

The estimate is inflated.

</details>

## 9. 🔴 Does ROC AUC change if all scores are squared?

<details><summary>Answer</summary>

No (for non-negative ones): the order is kept.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Model A: 0.91, model B: 0.92 on 100 examples. What to say?

<details><summary>Key points of a good answer</summary>

- the difference is smaller than the uncertainty;
- compare on the same splits, collect more data.

</details>
