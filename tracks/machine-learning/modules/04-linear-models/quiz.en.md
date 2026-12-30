---
title: "Quiz: Linear models"
lang: en
track: machine-learning
kind: module
doc: quiz
slug: 04-linear-models
part: 1
tags: [machine-learning, linear-regression, logistic-regression, regularization, gradient-descent]
versions: "Python 3.13; scikit-learn 1.10; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Quiz: Linear models

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does linear regression predict?

- A) a class
- B) a number
- C) a group without answers
- D) an order

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the sigmoid do in logistic regression?

<details><summary>Answer</summary>

Turns the sum into a probability.

</details>

## 3. 🟢 What does a weight of −0.05 on "silent days" mean?

<details><summary>Answer</summary>

The longer the silence, the lower the score.

</details>

## 4. 🟢 Why regularization?

<details><summary>Answer</summary>

To restrain weights and overfitting.

</details>

## 5. 🟡 Which regularization zeroes weights?

<details><summary>Answer</summary>

L1 (lasso).

</details>

## 6. 🟡 Why did MSE not drop below ~7?

<details><summary>Answer</summary>

There is noise in the data.

</details>

## 7. 🟡 `alpha` was increased. What happens to weights?

<details><summary>Answer</summary>

They get smaller.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: weights of unscaled "age" and "income" are compared by size

<details><summary>Answer</summary>

Units differ, the comparison is meaningless.

</details>

## 9. 🔴 What happens with perfectly separable classes without regularization?

<details><summary>Answer</summary>

Weights grow without limit.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Two almost identical features. What happens to the model?

<details><summary>Key points of a good answer</summary>

- predictions nearly the same;
- weights unstable, explanations unreliable;
- remove one or regularize.

</details>
