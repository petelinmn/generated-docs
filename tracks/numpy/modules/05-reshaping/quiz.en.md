---
title: "Quiz: 05 · Shapes and joining"
lang: en
track: numpy
kind: module
doc: quiz
slug: 05-reshaping
part: 2
tags: [numpy, reshape, transpose, concatenate, split]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Quiz: 05 · Shapes and joining

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 A row of 28 days has to be laid out by weeks. What fits? (several are correct)

- A) `a.reshape(4, 7)`
- B) `a.reshape(-1, 7)`
- C) `a.reshape(7, 4)`
- D) `np.split(a, 7)`

<details>
<summary>Answer</summary>


**A and B.** C puts 4 days in a row, D divides into 7 parts of 4 days. → [Basics](basics.en.md)


</details>

## 2. 🟢 `a.shape == (3, 4)`. How does `a.reshape(4, 3)` differ from `a.T`?

- A) in nothing
- B) the shape is the same, the order of numbers differs
- C) `a.T` copies the data
- D) `reshape` raises an error

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Find the error: `np.concatenate(week1, week2)`.

<details>
<summary>Answer</summary>


The arrays are passed as one list: `np.concatenate([week1, week2])`. Otherwise the second array is taken as `axis`. → [Basics](basics.en.md)


</details>

## 4. 🟢 The shape of `np.stack([a, b])` for two arrays `(3, 7)`:

- A) `(6, 7)`
- B) `(3, 14)`
- C) `(2, 3, 7)`
- D) `(3, 7, 2)`

<details>
<summary>Answer</summary>


**C.** The new axis is the first one by default. D appears with `axis=-1`. → [Basics](basics.en.md)


</details>

## 5. 🟢 10 elements have to be divided into 3 parts:

- A) `np.split(a, 3)`
- B) `np.array_split(a, 3)`
- C) `a.reshape(3, -1)`
- D) `a / 3`

<details>
<summary>Answer</summary>


**B.** A and C require even division. → [Basics](basics.en.md)


</details>

## 6. 🟡 `cube` is product × week × weekday. How to get the average weekday over all products?

- A) `cube.mean(axis=2)`
- B) `cube.mean(axis=(0, 1))`
- C) `cube.mean(axis=0)`
- D) `cube.T.mean()`

<details>
<summary>Answer</summary>


**B.** Products and weeks disappear. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A stack of matrices `(100, 3, 5)` must become `(100, 5, 3)`:

- A) `a.T`
- B) `a.reshape(100, 5, 3)`
- C) `a.mT`
- D) `a.transpose(0, 2, 1)`

<details>
<summary>Answer</summary>


**C and D.** `a.T` gives `(5, 3, 100)`, B mixes the data. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why is `np.roll(sales, 1)` dangerous for "the sales of the previous day"?

<details>
<summary>Answer</summary>


The shift is circular: the last day becomes the first. A slice or `pad` with a "no data" value is needed. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 How do `ravel` and `flatten` differ?

- A) in the order of elements
- B) `flatten` always copies, `ravel` only if needed
- C) `ravel` is for two axes only
- D) in nothing

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 10. 🔴 Why does `b.T.reshape(-1)` copy while `b.reshape(-1)` does not?

<details>
<summary>Answer</summary>


After transposition the elements in reading order do not lie in a row in memory, and one stride cannot traverse them. → [Expert](expert.en.md)


</details>

## 11. 🔴 An image `(H, W, 3)` was brought to `(3, H, W)` with `reshape`. What is the result?

<details>
<summary>Answer</summary>


The shape is right, the data is mixed: every "channel" is made of values of different channels. `transpose(2, 0, 1)` or `moveaxis(-1, 0)` is needed. → [Expert](expert.en.md)


</details>
