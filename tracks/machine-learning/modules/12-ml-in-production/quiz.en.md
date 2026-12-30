---
title: "Quiz: ML in production"
lang: en
track: machine-learning
kind: module
doc: quiz
slug: 12-ml-in-production
part: 3
tags: [machine-learning, mlops, model-versioning, data-drift, monitoring]
versions: "Python 3.13; scikit-learn 1.10; joblib"
status: draft
updated: 2026-12-30
---

# Quiz: ML in production

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What to save?

- A) only weights
- B) the whole pipeline and a card
- C) only the metric
- D) only code

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is data drift?

<details><summary>Answer</summary>

A change in the distribution of inputs.

</details>

## 3. 🟢 Scoring all buyers once a night is?

<details><summary>Answer</summary>

Batch serving.

</details>

## 4. 🟢 May one load a foreign `pickle`?

<details><summary>Answer</summary>

No.

</details>

## 5. 🟡 PSI 0.357. Actions?

<details><summary>Answer</summary>

Find out what changed, check quality, possibly retrain.

</details>

## 6. 🟡 Does a small PSI mean the model is good?

<details><summary>Answer</summary>

No: the link with the answer may have changed.

</details>

## 7. 🟡 Why a data fingerprint?

<details><summary>Answer</summary>

To know what the model was trained on and reproduce it.

</details>

## 8. 🟡 Find the mistake: features recomputed in the service by different code

<details><summary>Answer</summary>

A risk of divergence.
→ [Expert](expert.en.md)

</details>

## 9. 🔴 What is a shadow run and what does it not show?

<details><summary>Answer</summary>

It does not show the influence of the model's decisions on behaviour.
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 Quality fell by 10 points. The plan?

<details><summary>Key points of a good answer</summary>

- roll back or a fallback rule;
- check data and sources;
- find the segment;
- retrain and check.

</details>
