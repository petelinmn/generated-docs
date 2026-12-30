---
title: "Quiz: Neural networks"
lang: en
track: machine-learning
kind: module
doc: quiz
slug: 09-neural-networks
part: 2
tags: [machine-learning, neural-networks, backpropagation, optimizer, regularization]
versions: "Python 3.13; NumPy 2.6; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Quiz: Neural networks

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does an activation function do?

- A) introduces non-linearity
- B) computes a metric
- C) splits data
- D) stores weights

<details><summary>Answer</summary>

**A.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the backward pass compute?

<details><summary>Answer</summary>

Gradients of the error by the weights.

</details>

## 3. 🟢 What is a hidden layer?

<details><summary>Answer</summary>

A layer between input and output.

</details>

## 4. 🟢 Will a linear model solve XOR?

<details><summary>Answer</summary>

No.

</details>

## 5. 🟡 A network is stuck with answers 0.5. What to try?

<details><summary>Answer</summary>

Another initialization, more neurons, another rate.

</details>

## 6. 🟡 Training 1.000, test 0.973. Should a layer be added?

<details><summary>Answer</summary>

Probably not: in the example it did not help.

</details>

## 7. 🟡 Which output and loss for 10 classes?

<details><summary>Answer</summary>

Softmax and cross-entropy.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: inputs from 0 to 10,000 without scaling

<details><summary>Answer</summary>

Training will be slow or unstable.

</details>

## 9. 🔴 Why do gradients vanish?

<details><summary>Answer</summary>

A product of many derivatives below one.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 A network or boosting for a table of 5000 rows?

<details><summary>Key points of a good answer</summary>

- start with boosting and a linear model;
- a network if it gives a measurable gain on the check.

</details>
