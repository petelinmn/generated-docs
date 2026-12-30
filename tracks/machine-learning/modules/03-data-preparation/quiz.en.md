---
title: "Quiz: Data preparation"
lang: en
track: machine-learning
kind: module
doc: quiz
slug: 03-data-preparation
part: 1
tags: [machine-learning, data-preparation, missing-values, encoding, scaling, data-leakage]
versions: "Python 3.13; pandas 3.1; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Quiz: Data preparation

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is one-hot encoding?

- A) a category number
- B) a separate 0/1 column per value
- C) removing rare values
- D) scaling

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What to fill age with when there are outliers?

<details><summary>Answer</summary>

The median.

</details>

## 3. 🟢 Why an `age_missing` column?

<details><summary>Answer</summary>

To keep the fact of the gap.

</details>

## 4. 🟢 Does a random forest need scaling?

<details><summary>Answer</summary>

No.

</details>

## 5. 🟡 A score of 0.85 on random answers. Why?

<details><summary>Answer</summary>

Features were selected over all data.

</details>

## 6. 🟡 What does `handle_unknown="ignore"` give for a new city?

<details><summary>Answer</summary>

A row of zeros.

</details>

## 7. 🟡 Find the mistake: `scaler.fit_transform(X_test)`

<details><summary>Answer</summary>

Only `transform` on the test.

</details>

## 8. 🟡 How to treat numeric and categorical columns differently?

<details><summary>Answer</summary>

`ColumnTransformer`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What is `np.nan == np.nan`?

<details><summary>Answer</summary>

`False`; use `isna`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 A model gives 99.8%. What to check?

<details><summary>Key points of a good answer</summary>

- features from the future and consequences of the target;
- duplicates between parts;
- where `fit` was run.

</details>
