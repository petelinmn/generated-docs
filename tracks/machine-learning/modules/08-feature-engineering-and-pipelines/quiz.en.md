---
title: "Quiz: Features and pipelines"
lang: en
track: machine-learning
kind: module
doc: quiz
slug: 08-feature-engineering-and-pipelines
part: 2
tags: [machine-learning, feature-engineering, pipeline, hyperparameter-tuning]
versions: "Python 3.13; scikit-learn 1.10; pandas 3.1"
status: draft
updated: 2026-12-30
---

# Quiz: Features and pipelines

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is feature engineering?

- A) fitting weights
- B) computing new columns
- C) deleting rows
- D) choosing a metric

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does a pipeline give?

<details><summary>Answer</summary>

Identical preparation in training and use.

</details>

## 3. 🟢 What is a hyperparameter?

<details><summary>Answer</summary>

A setting given before training.

</details>

## 4. 🟢 Which feature was extracted from the date in the example?

<details><summary>Answer</summary>

The day of week.

</details>

## 5. 🟡 Why did the day number not help?

<details><summary>Answer</summary>

The pattern is periodic while the model sees a monotonic influence.

</details>

## 6. 🟡 How to name `alpha` of step `model` in a grid?

<details><summary>Answer</summary>

`model__alpha`.

</details>

## 7. 🟡 How many fits with 5 values and 5 folds with `refit`?

<details><summary>Answer</summary>

26.
→ [Expert](expert.en.md)

</details>

## 8. 🟡 Find the mistake: a per-customer mean computed over the whole table

<details><summary>Answer</summary>

Leakage from the future and the test.

</details>

## 9. 🔴 Why is a lambda in `FunctionTransformer` a problem?

<details><summary>Answer</summary>

The object cannot be serialized.
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 A model is worse in use than on the test. What to check?

<details><summary>Key points of a good answer</summary>

- feature computation in use;
- availability of features in time;
- distribution shift.

</details>
