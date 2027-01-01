---
title: "Quiz: 07 · Random numbers and statistics"
lang: en
track: numpy
kind: module
doc: quiz
slug: 07-random-and-statistics
part: 2
tags: [numpy, random, generator, sorting, quantiles]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Quiz: 07 · Random numbers and statistics

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does the same `seed` of two generators guarantee?

- A) the same sequences for the same calls
- B) different sequences
- C) more random numbers
- D) cryptographic strength

<details>
<summary>Answer</summary>


**A.** → [Basics](basics.en.md)


</details>

## 2. 🟢 How to simulate a throw of a six-sided die?

- A) `rng.integers(6)`
- B) `rng.integers(1, 6)`
- C) `rng.integers(1, 7)`
- D) `rng.random(6)`

<details>
<summary>Answer</summary>


**C.** The right boundary is excluded. A gives 0…5, B gives 1…5. → [Basics](basics.en.md)


</details>

## 3. 🟢 Receipts: 100, 110, 120, 9000. What describes an ordinary receipt better?

- A) the mean
- B) the median
- C) the maximum
- D) the standard deviation

<details>
<summary>Answer</summary>


**B.** The outlier pulled the mean away. → [Basics](basics.en.md)


</details>

## 4. 🟢 Product names have to be ordered by sales:

- A) `np.sort(names)`
- B) `names[np.argsort(sold)]`
- C) `names[np.sort(sold)]`
- D) `np.argsort(names)`

<details>
<summary>Answer</summary>


**B.** `argsort` gives positions that rearrange another array. C uses the sales as positions. → [Basics](basics.en.md)


</details>

## 5. 🟢 The quantile 0.95 of the response time is 300 ms. What does it mean?

<details>
<summary>Answer</summary>


95% of the responses are not slower than 300 ms, 5% are slower. → [Basics](basics.en.md)


</details>

## 6. 🟡 How to make a simulation ten times more accurate?

- A) twice as many runs
- B) 10 times as many
- C) 100 times as many
- D) change the `seed`

<details>
<summary>Answer</summary>


**C.** The error decreases as the square root of the number of runs. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 In `np.lexsort((a, b))` the main key is:

- A) `a`
- B) `b`
- C) both are equal
- D) the larger one

<details>
<summary>Answer</summary>


**B.** The last one in the list. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 How does the bootstrap differ from simple sampling?

<details>
<summary>Answer</summary>


Samples are taken from the available data **with replacement** and of the same size; the spread of the statistic estimates its uncertainty. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 The correlation of the discount and the sales is 0.97. Which conclusion is right?

- A) the discount causes the growth of sales
- B) the quantities grow together almost linearly
- C) the sales cause the discount
- D) there is enough data

<details>
<summary>Answer</summary>


**B.** A correlation says nothing about the cause. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 Eight processes create `default_rng(42)`. What is wrong?

<details>
<summary>Answer</summary>


All of them get the same numbers. Independent streams are needed: `SeedSequence(42).spawn(8)`. → [Expert](expert.en.md)


</details>

## 11. 🔴 Why is `argpartition` better than `argsort` for finding the three best?

- A) it returns the three sorted
- B) it works in linear time
- C) it needs no memory
- D) it is stable

<details>
<summary>Answer</summary>


**B.** The order inside the parts is not guaranteed, so A is wrong. → [Expert](expert.en.md)


</details>

## 12. 🔴 `np.argsort(-a)` sorts `uint8` wrongly. Why?

<details>
<summary>Answer</summary>


The minus of an unsigned type wraps around: 0 stays 0, and 1 becomes 255. Take `np.argsort(a)[::-1]`. → [Expert](expert.en.md)


</details>
