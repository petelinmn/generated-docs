---
title: "Quiz: Convolutions and sequences"
lang: en
track: machine-learning
kind: module
doc: quiz
slug: 10-convolutions-and-sequences
part: 3
tags: [machine-learning, neural-networks, convolution, attention, transformer]
versions: "Python 3.13; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Quiz: Convolutions and sequences

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a convolution do?

- A) slides a filter over the input
- B) shuffles rows
- C) removes features
- D) computes a metric

<details><summary>Answer</summary>

**A.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How many weights has a 3×3 filter (without bias)?

<details><summary>Answer</summary>

9.

</details>

## 3. 🟢 What do the attention weights of one element sum to?

<details><summary>Answer</summary>

1.

</details>

## 4. 🟢 Does attention tell order without positions?

<details><summary>Answer</summary>

No.

</details>

## 5. 🟡 Output size for input 6, kernel 3, stride 1 without padding?

<details><summary>Answer</summary>

4.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What did the filter give on a flat area?

<details><summary>Answer</summary>

Zero.

</details>

## 7. 🟡 Why a causal mask?

<details><summary>Answer</summary>

So as not to look ahead in generation.

</details>

## 8. 🟡 Find the mistake: zeroing weights with a mask after softmax

<details><summary>Answer</summary>

The sum is no longer 1.
→ [Expert](expert.en.md)

</details>

## 9. 🔴 How does the cost of attention grow when the length doubles?

<details><summary>Answer</summary>

About fourfold.

</details>

## 10. 🔴 Classify tea photos with 300 shots. How?

<details><summary>Key points of a good answer</summary>

- a pretrained model, fine-tuning the last layers;
- augmentation;
- an honest held-out set.

</details>
