---
title: "Quiz: What machine learning is"
lang: en
track: machine-learning
kind: module
doc: quiz
slug: 01-what-is-machine-learning
part: 1
tags: [machine-learning, supervised-learning, baseline, generalization]
versions: "Python 3.13; scikit-learn 1.10; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Quiz: What machine learning is

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a feature?

- A) the answer being predicted
- B) a property of an object at the model's input
- C) a training algorithm
- D) a metric

<details><summary>Answer</summary>

**B.** The answer (A) is the target.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which task is better solved by ordinary code?

- A) recognise spam
- B) give a 10% discount on an order above €50
- C) predict demand
- D) find unusual payments

<details><summary>Answer</summary>

**B.** The rule is known exactly.

</details>

## 3. 🟢 Why split data into training and test?

<details><summary>Answer</summary>

To check quality on objects the model has not seen.

</details>

## 4. 🟢 Predicting an order sum is?

<details><summary>Answer</summary>

Regression.

</details>

## 5. 🟡 1.00 on training, 0.43 on test (two classes). What happened?

<details><summary>Answer</summary>

Overfitting; there may be no pattern in the data at all.

</details>

## 6. 🟡 46% of buyers returned. What is the accuracy of answering "will not return" to all?

<details><summary>Answer</summary>

About 54% over all data; on a particular test set it is the share of non-returners there (57% in the example).

</details>

## 7. 🟡 Find the mistake: predicting a return uses the feature "number of orders next month"

<details><summary>Answer</summary>

Leakage: the value does not exist at prediction time.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why must settings not be tuned on the test set?

<details><summary>Answer</summary>

The test stops being an independent check; a separate validation part or cross-validation is needed.

</details>

## 9. 🔴 What is a feedback loop?

<details><summary>Answer</summary>

Actions on predictions change future training data.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How to frame "reduce churn"?

<details><summary>Key points of a good answer</summary>

- object, moment of prediction, horizon;
- the action on a prediction and the cost of mistakes;
- a baseline and a control group.

</details>
