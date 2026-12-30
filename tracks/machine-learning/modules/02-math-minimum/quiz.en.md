---
title: "Quiz: The math minimum"
lang: en
track: machine-learning
kind: module
doc: quiz
slug: 02-math-minimum
part: 1
tags: [machine-learning, statistics, linear-algebra, gradient-descent, probability]
versions: "Python 3.13; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Quiz: The math minimum

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `w @ x` compute for two vectors?

- A) elementwise products
- B) the sum of products
- C) the length of a vector
- D) the mean

<details><summary>Answer</summary>

**B.** Elementwise is `w * x`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 The derivative of the loss is positive. What to do with the parameter?

<details><summary>Answer</summary>

Decrease it.

</details>

## 3. 🟢 What is more robust to an outlier?

<details><summary>Answer</summary>

The median.

</details>

## 4. 🟢 What does the sigmoid map 0 to?

<details><summary>Answer</summary>

0.5.

</details>

## 5. 🟡 What is printed?

```python
print(sum(2 * (0 - d) for d in [1, 3]) / 2)
```

<details><summary>Answer</summary>

`-4.0`.

</details>

## 6. 🟡 The loss grows with every step. Why?

<details><summary>Answer</summary>

The step is too large.

</details>

## 7. 🟡 Why is an order flagged by the filter more often honest?

<details><summary>Answer</summary>

There are far more honest orders, false alarms dominate.

</details>

## 8. 🟡 How much more precise is a mean from a 100 times larger sample?

<details><summary>Answer</summary>

About 10 times.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What comes out of subtracting arrays `(n,)` and `(n, 1)`?

<details><summary>Answer</summary>

An `(n, n)` matrix.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why does log loss punish confident mistakes more?

<details><summary>Key points of a good answer</summary>

- the logarithm of the probability of the right answer goes to minus infinity as the probability goes to zero.

</details>
